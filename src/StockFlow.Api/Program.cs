using System.Text;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Asp.Versioning;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using StockFlow.Api.Errors;
using StockFlow.Api.Security;
using StockFlow.Application;
using StockFlow.Application.Settings;
using StockFlow.Infrastructure;
using StockFlow.Infrastructure.Persistence;
var builder = WebApplication.CreateBuilder(args);
builder.Services
.AddApplicationServices(builder.Configuration);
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
// ---------- 1. Authentification : valider le JWT de chaque requête ----------
var jwt = builder.Configuration.GetSection(JwtSettings.Section).Get<JwtSettings>()
?? throw new InvalidOperationException("Section « Jwt » absente de la configuration");
if (string.IsNullOrWhiteSpace(jwt.Key) || jwt.Key.Length < 32)
    throw new InvalidOperationException("Jwt:Key absente ou trop courte : voir les User Secrets");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(o =>
{
    o.MapInboundClaims = false; // garder "sub", "role" tels quels
    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = jwt.Issuer,
        ValidateAudience = true,
        ValidAudience = jwt.Audience,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
        ValidateLifetime = true,
        ClockSkew = TimeSpan.FromSeconds(30), // 5 min par défaut : trop
        NameClaimType = "name",
        RoleClaimType = "role"
    };
});
// ---------- 2. Autorisation : la matrice d'accès en politiques nommées ----------
builder.Services.AddAuthorizationBuilder()
.AddPolicy(Policies.CanManageCatalog, p => p.RequireRole(Roles.Admin, Roles.Manager))
.AddPolicy(Policies.CanMoveStock, p => p.RequireRole(Roles.Admin, Roles.Manager, Roles.Storekeeper))
.AddPolicy(Policies.CanViewStats, p => p.RequireRole(Roles.Admin, Roles.Manager));
// ---------- 3. CORS : les fronts autorisés, liste exacte ----------
var origins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? [];
builder.Services.AddCors(o => o.AddPolicy("Frontend", p =>
p.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod()));
// ---------- 4. Rate limiting : 5 tentatives de login par minute et par IP ----------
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
// ---------- 5. Swagger avec le bouton Authorize (Swashbuckle 10) ----------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    o.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Collez l'access token, sans le mot Bearer"
    });
    o.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<DomainExceptionHandler>();
var app = builder.Build();
if (app.Environment.IsDevelopment())
    await DbSeeder.SeedAdminAsync(app.Services, app.Configuration);
// ---------- Le pipeline : l'ordre est important ----------
app.UseExceptionHandler();
app.UseStatusCodePages(); // 401 / 403 / 429 vides → ProblemDetails
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.UseCors("Frontend"); // avant l'authentification : le preflight n'a pas de jeton
app.UseAuthentication(); // qui es-tu ?
app.UseAuthorization(); // as-tu le droit ?
app.UseRateLimiter();
app.MapControllers();
app.Run();