using Microsoft.EntityFrameworkCore;
using DiaryApp.Models;

namespace DiaryApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<DiaryEntry> DiaryEntries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<DiaryEntry>().HasData(
                new DiaryEntry
                {
                    Id = 1,
                    Title = "First Entry",
                    Content = "This is my first diary entry.",
                    DateCreated = new DateTime(2026, 1, 1)
                },
                new DiaryEntry
                {
                    Id = 2,
                    Title = "Second Entry",
                    Content = "This is my second diary entry.",
                    DateCreated = new DateTime(2026, 1, 2)
                },
                new DiaryEntry
                {
                    Id = 3,
                    Title = "Third Entry",
                    Content = "This is my third diary entry.",
                    DateCreated = new DateTime(2026, 1, 3)
                }
            );
        }
    }
}

// Four Steps to create a table in the database
// Step 1 : Create a Model Class (DiaryEntry.cs)
// Step 2 : Create a DbSet Property for the Model Class
// Step 3 : Create a Migration
// Step 4 : Update the Database

