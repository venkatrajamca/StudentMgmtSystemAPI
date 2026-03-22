using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.API.Model;

namespace StudentManagementSystem.API.Database
{
    public class UserDbContext : DbContext
    {
        public UserDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Users> Users { get; set; }
    }
}
