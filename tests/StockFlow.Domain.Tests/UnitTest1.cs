using StockFlow.Domain.Entities;
using StockFlow.Domain.Enums;
using StockFlow.Domain.Exceptions;
namespace StockFlow.Domain.Tests;

public class UserTests
{
    [Fact]
    public void Create_normalise_l_email_et_donne_le_role_Storekeeper()
    {
        var u = User.Create(" Sara@StockFlow.TN ", "Sara Ben Ali");
        Assert.Equal("sara@stockflow.tn", u.Email);
        Assert.Equal(UserRole.Storekeeper, u.Role);
        Assert.True(u.IsActive);
    }
    [Fact]
    public void Un_email_invalide_est_refuse()
    => Assert.Throws<BusinessRuleException>(() => User.Create("pas-un-email", "X"));
    [Fact]
    public void Un_jeton_revoque_n_est_plus_actif()
    {
        var u = User.Create("a@b.tn", "A");
        var t = u.AddRefreshToken("hash", DateTime.UtcNow.AddDays(7));
        Assert.True(t.IsActiveAt(DateTime.UtcNow));
        t.Revoke(DateTime.UtcNow);
        Assert.False(t.IsActiveAt(DateTime.UtcNow));
    }
    [Fact]
    public void Un_jeton_expire_n_est_plus_actif()
    {
        var u = User.Create("a@b.tn", "A");
        var t = u.AddRefreshToken("hash", DateTime.UtcNow.AddMinutes(-1));
        Assert.False(t.IsActiveAt(DateTime.UtcNow));
    }
    [Fact]
    public void Desactiver_un_utilisateur_ferme_toutes_ses_sessions()
    {
        var u = User.Create("a@b.tn", "A");
        u.AddRefreshToken("h1", DateTime.UtcNow.AddDays(7));
        u.AddRefreshToken("h2", DateTime.UtcNow.AddDays(7));
        u.Deactivate();
        Assert.False(u.IsActive);
        Assert.All(u.RefreshTokens, t => Assert.NotNull(t.RevokedAt));
    }
}