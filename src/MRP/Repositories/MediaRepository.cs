using MRP.Data;
using MRP.Models;
using Npgsql;

namespace MRP.Repositories;

public class MediaRepository : IMediaRepository
{
    private const string Columns =
        "id, title, description, media_type, release_year, genres, age_restriction, creator_id, created_at";

    private readonly Database _db;

    public MediaRepository(Database db)
    {
        _db = db;
    }

    public List<MediaEntry> GetAll()
    {
        using var conn = _db.OpenConnection();
        using var cmd = new NpgsqlCommand($"SELECT {Columns} FROM media_entries ORDER BY id", conn);
        using var reader = cmd.ExecuteReader();
        var result = new List<MediaEntry>();
        while (reader.Read()) result.Add(Map(reader));
        return result;
    }

    public MediaEntry? GetById(int id)
    {
        using var conn = _db.OpenConnection();
        using var cmd = new NpgsqlCommand($"SELECT {Columns} FROM media_entries WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("id", id);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public MediaEntry Create(MediaEntry entry)
    {
        using var conn = _db.OpenConnection();
        using var cmd = new NpgsqlCommand(
            "INSERT INTO media_entries (title, description, media_type, release_year, genres, age_restriction, creator_id) " +
            $"VALUES (@title, @description, @mediaType, @releaseYear, @genres, @ageRestriction, @creatorId) RETURNING {Columns}",
            conn);
        AddParameters(cmd, entry);
        cmd.Parameters.AddWithValue("creatorId", entry.CreatorId);
        using var reader = cmd.ExecuteReader();
        reader.Read();
        return Map(reader);
    }

    public MediaEntry? Update(MediaEntry entry)
    {
        using var conn = _db.OpenConnection();
        using var cmd = new NpgsqlCommand(
            "UPDATE media_entries SET title = @title, description = @description, media_type = @mediaType, " +
            "release_year = @releaseYear, genres = @genres, age_restriction = @ageRestriction " +
            $"WHERE id = @id RETURNING {Columns}",
            conn);
        AddParameters(cmd, entry);
        cmd.Parameters.AddWithValue("id", entry.Id);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public bool Delete(int id)
    {
        using var conn = _db.OpenConnection();
        using var cmd = new NpgsqlCommand("DELETE FROM media_entries WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("id", id);
        return cmd.ExecuteNonQuery() > 0;
    }

    private static void AddParameters(NpgsqlCommand cmd, MediaEntry entry)
    {
        cmd.Parameters.AddWithValue("title", entry.Title);
        cmd.Parameters.AddWithValue("description", (object?)entry.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("mediaType", entry.MediaType.ToString().ToLowerInvariant());
        cmd.Parameters.AddWithValue("releaseYear", (object?)entry.ReleaseYear ?? DBNull.Value);
        cmd.Parameters.AddWithValue("genres", entry.Genres.ToArray());
        cmd.Parameters.AddWithValue("ageRestriction", (object?)entry.AgeRestriction ?? DBNull.Value);
    }

    private static MediaEntry Map(NpgsqlDataReader r) => new()
    {
        Id = r.GetInt32(0),
        Title = r.GetString(1),
        Description = r.IsDBNull(2) ? null : r.GetString(2),
        MediaType = Enum.Parse<MediaType>(r.GetString(3), ignoreCase: true),
        ReleaseYear = r.IsDBNull(4) ? null : r.GetInt32(4),
        Genres = r.GetFieldValue<string[]>(5).ToList(),
        AgeRestriction = r.IsDBNull(6) ? null : r.GetInt32(6),
        CreatorId = r.GetInt32(7),
        CreatedAt = r.GetDateTime(8)
    };
}