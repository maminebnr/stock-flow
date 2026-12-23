using StockFlow.Domain.Entities;

namespace StockFlow.Application.Interfaces;
public interface ITokenService
{
(string Token, DateTime ExpiresAt) CreateAccessToken(User user);
(string Token, string Hash) CreateRefreshToken();
string HashToken(string token);
}