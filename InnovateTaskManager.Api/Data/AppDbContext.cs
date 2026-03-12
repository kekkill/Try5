using Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();

        public DbSet<TaskItem> Tasks => Set<TaskItem>();

        public DbSet<PriorityItem> Priorities => Set<PriorityItem>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasIndex(x => x.UserName)
                .IsUnique();

            modelBuilder.Entity<TaskItem>()
                .Property(x => x.Status)
                .HasConversion<string>();

            modelBuilder.Entity<PriorityItem>()
                .HasIndex(x => x.Name)
                .IsUnique();

            modelBuilder.Entity<PriorityItem>().HasData(
                new PriorityItem
                {
                    Id = 1,
                    Name = "Low",
                    Level = 1
                },
                new PriorityItem
                {
                    Id = 2,
                    Name = "Medium",
                    Level = 2
                },
                new PriorityItem
                {
                    Id = 3,
                    Name = "High",
                    Level = 3
                });

            base.OnModelCreating(modelBuilder);
        }
    }
}