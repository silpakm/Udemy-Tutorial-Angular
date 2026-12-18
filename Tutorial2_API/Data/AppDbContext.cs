
using Microsoft.EntityFrameworkCore;
using Tutorial2_API.Entities;

namespace Tutorial2_API.Data;

    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<AppUser> Users { get; set; }
    }

