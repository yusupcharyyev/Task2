using Microsoft.EntityFrameworkCore;
using Task2.Data;
using Task2.Entities.Users;

namespace Task2.Users
{
    public class UserRepository(AppDbContext context) : IUserRepository
    {
        private readonly AppDbContext _context = context;

        public async Task<User> AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
            return user;
        }

        public async Task<User> GetByUserNameAsync(string userName)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.UserName == userName);
        }

        public Task SaveChangesAsync() => _context.SaveChangesAsync();
    }
}
