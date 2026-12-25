using System.Text;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using StockFlow.Api.Errors;
using StockFlow.Api.Extensions;
using StockFlow.Api.Middlewares;
using StockFlow.Api.Security;
using StockFlow.Application;
using StockFlow.Application.Settings;
using StockFlow.Infrastructure;
using StockFlow.Infrastructure.Persistence;
var builder = WebApplication.CreateBuilder(args);
// ---------- 1. Logs : Serilog remplace le logger par défaut ----------
builder.Host.UseSerilog((ctx, cfg) =>
{
const string template =
"[{Timestamp:HH:mm:ss} {Level:u3}] {CorrelationId} {Message:lj}{NewLine}{Exception}";
cfg.ReadFrom.Configuration(ctx.Configuration) // niveaux : section "Serilog"
.Enrich.FromLogContext() // CorrelationId
.WriteTo.Console(outputTemplate: template);
// Fichier journalier, seulement si "LogFile" est configuré (Development)
var file = ctx.Configuration["LogFile"];
if (!string.IsNullOrWhiteSpace(file))
cfg.WriteTo.File(file, outputTemplate: template,
rollingInterval: RollingInterval.Day, retainedFileCountLimit: 14);
});
// ---------- 2. Les couches ----------
builder.Services.AddApplicationServices(builder.Configuration);
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddControllers()
.AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddApiVersioning(o =>
{
o.DefaultApiVersion = new ApiVersion(1, 0);
o.AssumeDefaultVersionWhenUnspecified = true;
o.ReportApiVersions = true;
o.ApiVersionReader = new UrlSegmentApiVersionReader();
})
.AddMvc()
.AddApiExplorer(o => { o.GroupNameFormat = "'v'VVV"; o.SubstituteApiVersionInUrl = true; });
// ---------- 3. Sécurité (jour 6) ----------
var jwt = builder.Configuration.GetSection(JwtSettings.Section).Get<JwtSettings>()
?? throw new InvalidOperationException("Section « Jwt » absente de la configuration");
if (string.IsNullOrWhiteSpace(jwt.Key) || jwt.Key.Length < 32)
throw new InvalidOperationException("Jwt:Key absente ou trop courte : voir les User Secrets");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(o =>
{
o.MapInboundClaims = false;
o.TokenValidationParameters = new TokenValidationParameters
{
ValidateIssuer = true, ValidIssuer = jwt.Issuer,
ValidateAudience = true, ValidAudience = jwt.Audience,
ValidateIssuerSigningKey = true,
IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
ValidateLifetime = true,
ClockSkew = TimeSpan.FromSeconds(30),
NameClaimType = "name",
RoleClaimType = "role"
};
});
builder.Services.AddAuthorizationBuilder()
.AddPolicy(Policies.CanManageCatalog, p => p.RequireRole(Roles.Admin, Roles.Manager))
.AddPolicy(Policies.CanMoveStock, p => p.RequireRole(Roles.Admin, Roles.Manager, Roles.Storekeeper))
.AddPolicy(Policies.CanViewStats, p => p.RequireRole(Roles.Admin, Roles.Manager));
var origins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? [];
builder.Services.AddCors(o => o.AddPolicy("Frontend", p =>
p.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod()));
builder.Services.AddRateLimiter(o =>
{
o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
o.AddPolicy("login", ctx => RateLimitPartition.GetFixedWindowLimiter(
ctx.Connection.RemoteIpAddress?.ToString() ?? "inconnu",
_ => new FixedWindowRateLimiterOptions
{
PermitLimit = 5,
Window = TimeSpan.FromMinutes(1),
QueueLimit = 0
}));
});
// ---------- 4. Documentation, erreurs, santé ----------
builder.Services.AddSwaggerDocumentation();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<DomainExceptionHandler>(); // d'abord le métier
builder.Services.AddExceptionHandler<GlobalExceptionHandler>(); // puis tout le reste
builder.Services.AddHealthChecks()
.AddDbContextCheck<AppDbContext>("sql", tags: ["ready"]);
// ---------- 5. Performances (jour 8) ----------
builder.Services.AddOutputCache(o => o.AddPolicy("Catalog", p => p
.Expire(TimeSpan.FromSeconds(30))
.SetVaryByQuery("*") // une entrée par page / tri / filtre
.Tag(EvictCatalogAttribute.Tag)));
builder.Services.AddResponseCompression(o =>
{
o.EnableForHttps = true;
o.Providers.Add<BrotliCompressionProvider>();
o.Providers.Add<GzipCompressionProvider>();
});
// ---------- 6. Derrière un proxy : IIS, Nginx, Azure (jour 9) ----------
builder.Services.Configure<ForwardedHeadersOptions>(o =>
o.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto);
var app = builder.Build();
// Commandes d'administration : exécuter, puis quitter sans démarrer le serveur
if (args.Contains("--seed-admin"))
{
await DbSeeder.SeedAdminAsync(app.Services, app.Configuration);
return;
}
if (args.Contains("--seed-perf"))
{
await PerfSeeder.SeedAsync(app.Services);
return;
}
if (app.Environment.IsDevelopment())
await DbSeeder.SeedAdminAsync(app.Services, app.Configuration);
// ---------- Le pipeline : l'ordre est important ----------
app.UseForwardedHeaders(); // en premier : la vraie IP et le vrai schéma
app.UseMiddleware<CorrelationIdMiddleware>(); // un identifiant pour tous les logs qui suivent
app.UseSerilogRequestLogging(); // une ligne par requête, avec le code final
app.UseMiddleware<RequestTimingMiddleware>();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseResponseCompression(); // avant tout ce qui écrit une réponse
if (app.Environment.IsDevelopment())
{
app.UseSwagger();
app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
app.UseOutputCache(); // après CORS et l'authentification
app.MapControllers();
app.MapStockFlowHealthChecks();
if (app.Environment.IsDevelopment())
app.MapGet("/debug/boom", string () => throw new InvalidOperationException("Erreur provoquée"));
app.Run();