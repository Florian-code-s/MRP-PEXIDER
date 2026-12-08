using MRP.Models;

namespace MRP.Repositories;

/// 
/// Data access for media entries. All implementations must use parameterized SQL.
/// The service layer only depends on this interface, so it can be replaced by a mock in unit tests.
/// 
public interface IMediaRepository
{
    /// Returns all media entries ordered by id.
    List<MediaEntry> GetAll();

    /// Returns the entry with the given id, or null if it does not exist.
    MediaEntry? GetById(int id);

    /// Inserts a new entry and returns it with the generated id and timestamp.
    MediaEntry Create(MediaEntry entry);

    /// Updates an existing entry. Returns the updated entry, or null if the id does not exist.
    MediaEntry? Update(MediaEntry entry);

    /// Deletes the entry. Returns false if nothing was deleted.
    bool Delete(int id);
}