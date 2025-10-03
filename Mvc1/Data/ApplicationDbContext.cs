using Microsoft.EntityFrameworkCore;
using Mvc1.Models;

namespace Mvc1.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Category> Categories { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Server=.;Database=MVC1;Trusted_Connection=True;TrustServerCertificate=True;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "hmood", Description = "labbbbabbb" },
                new Category { Id = 2, Name = "hmood2", Description = "labbbbabbb" },
                new Category { Id = 3, Name = "hmood3", Description = "labbbbabbb" }
                );
        }
    }
}
