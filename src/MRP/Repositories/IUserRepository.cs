using MRP.Models;

namespace MRP.Repositories;

public interface IUserRepository
{
    User? GetById(int id);
    User? GetByUsername(string username);
    User Create(string username, string passwordHash);
}