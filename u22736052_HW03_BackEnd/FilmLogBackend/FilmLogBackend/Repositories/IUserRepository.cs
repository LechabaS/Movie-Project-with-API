using FilmLogBackend.Models;

namespace FilmLogBackend.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetUserByIdAsync(int id);
        Task<User?> GetUserByEmailAsync(string email);
        Task<User> CreateUserAsync(User user);
        Task<bool> EmailExistsAsync(string email);
        Task<bool> UpdateUserAsync(User user);
    }
}