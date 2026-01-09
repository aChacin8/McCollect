using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

using McCollect.Domain.Entities.Users;
using McCollect.Infrastructure.Data;
using McCollect.Application.Interfaces.Auth;


namespace McCollect.Infrastructure.Repositories.Auth
{
    public class UserRepository : IUserRepository
    {
        private readonly McCollectDb _context;

        public UserRepository(McCollectDb context)
        {
            _context = context;
        }

        public async Task AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync (User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task<User?> GetByEmailAsync (string email)
        {
            return await _context.Users.SingleOrDefaultAsync(u => u.Email == email); 
        }

        public async Task<User?> GetByIdAsync (Guid Id)
        {
            return await _context.Users.SingleOrDefaultAsync(u => u.Id == Id);
        }

        public async Task DeactivateUserAsync(Guid id)
        {
            var user = await _context.Users.SingleOrDefaultAsync(u => u.Id == id)
                ?? throw new Exception("User not found");

            user.Deactivate();

            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

    }
}