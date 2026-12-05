namespace MRP.Repositories;

public interface ITokenRepository
{
    void Save(string token, int userId);
    int? GetUserIdByToken(string token);
}