using System.Threading.Tasks;

using McCollect.Domain.Entities.Users;


namespace McCollect.Application.Interfaces.Auth
{
    public interface IUserRepository
    {
        Task AddAsync(User user);
        Task UpdateAsync (User user);
        Task <User?> GetByIdAsync (Guid Id);
        Task <User?> GetByEmailAsync (string email);
        Task DeactivateUserAsync (Guid Id);
    }
}   