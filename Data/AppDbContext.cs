// Data/AppDbContext.cs
using Microsoft.EntityFrameworkCore;
using StudentCrudJWT.Models;

namespace StudentCrudJWT.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>()
                .HasOne(s => s.CreatedByUser)
                .WithMany(u => u.Students)
                .HasForeignKey(s => s.CreatedByUserId);
        }
    }
}