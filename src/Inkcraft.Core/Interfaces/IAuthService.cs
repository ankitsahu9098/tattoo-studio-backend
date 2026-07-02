namespace Inkcraft.Core.Interfaces;

public interface IAuthService
{
    Task<string> LoginAsync(string email, string password);
    string GenerateToken(int adminId, string email, string name);
    string HashPassword(string password);
    bool VerifyPassword(string password, string hash);
}
