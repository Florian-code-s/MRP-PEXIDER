using MRP.Data;
using Npgsql;

namespace MRP.Repositories;

public class TokenRepository : ITokenRepository
{
    private readonly Database _db;

    public TokenRepository(Database db)
    {
        _db = db;
    }

    public void Save(string token, int userId)
    {
        using var conn = _db.OpenConnection();
        using var cmd = new NpgsqlCommand("INSERT INTO tokens (token, user_id) VALUES (@token, @userId)", conn);
        cmd.Parameters.AddWithValue("token", token);
        cmd.Parameters.AddWithValue("userId", userId);
        cmd.ExecuteNonQuery();
    }

    public int? GetUserIdByToken(string token)
    {
        using var conn = _db.OpenConnection();
        using var cmd = new NpgsqlCommand("SELECT user_id FROM tokens WHERE token = @token", conn);
        cmd.Parameters.AddWithValue("token", token);
        var result = cmd.ExecuteScalar();
        return result is int userId ? userId : null;
    }
}