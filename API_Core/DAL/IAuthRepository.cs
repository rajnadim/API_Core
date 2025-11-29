using API_Core.Models;

namespace API_Core.DAL
{
    public interface IAuthRepository
    {
        Task<User?> GetByAdmin(string admin);
        Task<User?> GetById(int id);
        Task<User?> GetByRefreshToken(string refreshToken);
        Task<User?> GetByPasswordResetToken(string token);
        Task<User?> AddUser(User user);
        Task UpdateUser(User user);
    }
}
