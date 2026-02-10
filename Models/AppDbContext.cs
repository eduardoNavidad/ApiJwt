using ApiJwt.Handlers;
using ApiJwt.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ApiJwt.Models
{
    public class AppDbContext : DbContext
    {
        
        public AppDbContext(DbContextOptions options) : base(options)
        {
            
        }

        public DbSet<Users> Users{get; set;}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            _= modelBuilder.Entity<Users>().HasData([
                new Users
                {
                    Id = 1,
                    Name = "Eduardo Navidad",
                    UserName = "enavidad",
                    Pass = PasswordHashHandler.HashPassword("admin123")
                }
            ]);
        }

    }
}