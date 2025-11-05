using neflitz.Domain.Entities;

namespace neflitz.Domain.Interfaces;

public interface IUserRepository
{
    Task<User?> GetUserByUsername(string username);
    Task<User?> GetUserByEmail(string email);
    
    Task<User?> CreateUser(User user);
}