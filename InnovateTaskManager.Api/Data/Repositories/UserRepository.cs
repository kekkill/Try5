using Api.Application.Interfaces;
using Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Api.Data.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _db;

        public UserRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<bool> UserNameExists(string userName)
        {
            IQueryable<User> query =
                from u in _db.Users
                where u.UserName == userName
                select u;

            bool exists = await query.AnyAsync();
            return exists;
        }

        public async Task<User?> GetByUserName(string userName)
        {
            IQueryable<User> query =
                from u in _db.Users
                where u.UserName == userName
                select u;

            User? user = await query.SingleOrDefaultAsync();
            return user;
        }

        public async Task Add(User user)
        {
            await _db.Users.AddAsync(user);
            await _db.SaveChangesAsync();
        }
    }
}