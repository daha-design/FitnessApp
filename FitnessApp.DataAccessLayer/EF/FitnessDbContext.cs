using FitnessApp.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessApp.DataAccessLayer.EF
{
    /// <summary>
    /// Контекст базы данных Entity Framework.
    /// </summary>
    public class FitnessDbContext : DbContext
    {
        private readonly string _connectionString;

        /// <summary>
        /// Создаёт контекст и при необходимости создаёт базу данных.
        /// </summary>
        public FitnessDbContext(string connectionString)
        {
            _connectionString = connectionString;
            Database.EnsureCreated();
        }

        /// <summary>
        /// Таблица тренировок.
        /// </summary>
        public DbSet<Training> Trainings { get; set; } = null!;

        /// <summary>
        /// Таблица упражнений.
        /// </summary>
        public DbSet<Exercise> Exercises { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(_connectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Training>().HasKey(t => t.ID);
            modelBuilder.Entity<Exercise>().HasKey(e => e.ID);

            // Список упражнений собирает бизнес-логика, EF его не сохраняет
            modelBuilder.Entity<Training>().Ignore(t => t.Exercises);

            // Внешний ключ Exercises.TrainingID с каскадным удалением
            modelBuilder.Entity<Exercise>()
                .HasOne<Training>()
                .WithMany()
                .HasForeignKey(e => e.TrainingID)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}