using MRP.Models;

namespace MRP.Repositories;

public interface IMediaRepository
{
    List<MediaEntry> GetAll();
    MediaEntry? GetById(int id);
    MediaEntry Create(MediaEntry entry);
    MediaEntry? Update(MediaEntry entry);
    bool Delete(int id);
}