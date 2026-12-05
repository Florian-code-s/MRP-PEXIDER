using MRP.Data;
using MRP.Models;
using Npgsql;

namespace MRP.Repositories;

public class UserRepository : IUserRepository
{
    private const string Columns = "id, username, password_hash, email, favorite_genre, created_at";
    private readonly Database _db;

    public UserRepository(Database db)
    {
        _db = db;
    }

    public User? GetById(int id)
    {
        using var conn = _db.OpenConnection();
        using var cmd = new NpgsqlCommand($"SELECT {Columns} FROM users WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("id", id);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public User? GetByUsername(string username)
    {
        using var conn = _db.OpenConnection();
        using var cmd = new NpgsqlCommand($"SELECT {Columns} FROM users WHERE username = @username", conn);
        cmd.Parameters.AddWithValue("username", username);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public User Create(string username, string passwordHash)
    {
        using var conn = _db.OpenConnection();
        using var cmd = new NpgsqlCommand(
            $"INSERT INTO users (username, password_hash) VALUES (@username, @hash) RETURNING {Columns}", conn);
        cmd.Parameters.AddWithValue("username", username);
        cmd.Parameters.AddWithValue("hash", passwordHash);
        using var reader = cmd.ExecuteReader();
        reader.Read();
        return Map(reader);
    }

    private static User Map(NpgsqlDataReader r) => new()
    {
        Id = r.GetInt32(0),
        Username = r.GetString(1),
        PasswordHash = r.GetString(2),
        Email = r.IsDBNull(3) ? null : r.GetString(3),
        FavoriteGenre = r.IsDBNull(4) ? null : r.GetString(4),
        CreatedAt = r.GetDateTime(5)
    };
}