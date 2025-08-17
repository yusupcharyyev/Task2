namespace Task2.Entities.Users
{
    public interface IUserRepository
    {
        Task<User> AddAsync(User user);
        
        Task<User> GetByUserNameAsync(string userName);
        
        Task SaveChangesAsync();
    }
}
