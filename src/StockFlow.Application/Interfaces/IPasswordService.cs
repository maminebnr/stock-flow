using StockFlow.Domain.Entities;

namespace StockFlow.Application.Interfaces;
public interface IPasswordService
{
string Hash(User user, string password);
bool Verify(User user, string password);
}