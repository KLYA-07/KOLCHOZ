using Model;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer
{
    /// <summary>
    /// Контекст базы данных для работы с фермерами через Entity Framework.
    /// </summary>
    public class EntityDBContext : DbContext
    {
        /// <summary>
        /// Таблица фермеров в базе данных.
        /// </summary>
        public DbSet<Farmer> Farmers { get; set; }

        /// <summary>
        /// Настраивает подключение к базе данных, если оно ещё не задано.
        /// </summary>
        /// <param name="optionsBuilder">Построитель параметров контекста.</param>
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
                optionsBuilder.UseSqlServer(@"Server=DESKTOP-5MBC09Q\MOPSIEZH285;Database=KOLCHOZ;User Id=sa;Password=A17B18!!C19D20;TrustServerCertificate=True;");
        }


        /// <summary>
        /// Настраивает модель базы данных при её создании.
        /// </summary>
        /// <param name="modelBuilder">Построитель модели.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}