using ApiJwt.Models;
using ApiJwt.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ApiJwt.Services
{
    public class UsersServices : IUsersServices
    {
        public readonly AppDbContext _context ;
        public UsersServices(AppDbContext context)=> _context = context;
        
        public async Task<Users> CreateUsersAsync(Users users)
        {
            _context.Add(users);
            await  _context.SaveChangesAsync();
            return users;
        }

        public async Task<IEnumerable<Users>> GetAllAsync() => await _context.Users.AsNoTracking().ToListAsync();

        public async Task<Users?> GetUsersById(int id)=> await _context.Users.FirstOrDefaultAsync(u => u.Id == id);

        public async Task<Users> UpdateUsersAsync(Users users)
        {
            _context.Update(users);
            await _context.SaveChangesAsync();
            return users;
        }

         public async Task<IEnumerable<Users>> DeleteUsersAsyn(int id)
        {
            _context.Entry(id).State = EntityState.Deleted;
            await _context.SaveChangesAsync();
            return await _context.Users.ToListAsync();
        }
    }
}