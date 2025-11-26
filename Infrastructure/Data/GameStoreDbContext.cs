using GameStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Infrastructure.Data
{
    public class GameStoreDbContext : DbContext
    {
        public GameStoreDbContext(DbContextOptions<GameStoreDbContext> options) 
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Game> Games { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Category configuration
            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.IsActive).IsRequired();
                entity.Property(e => e.CreatedAt).IsRequired();
                
                entity.HasMany(e => e.Games)
                    .WithOne(e => e.Category)
                    .HasForeignKey(e => e.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Game configuration
            modelBuilder.Entity<Game>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Description).HasMaxLength(2000);
                entity.Property(e => e.Developer).IsRequired().HasMaxLength(150);
                entity.Property(e => e.Publisher).HasMaxLength(150);
                entity.Property(e => e.Price).IsRequired().HasColumnType("decimal(18,2)");
                entity.Property(e => e.Stock).IsRequired();
                entity.Property(e => e.ImageUrl).HasMaxLength(500);
                entity.Property(e => e.IsActive).IsRequired();
                entity.Property(e => e.CreatedAt).IsRequired();
                entity.Property(e => e.CategoryId).IsRequired();
            });

            // Seed data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            var categoryAction = new Category("Ação", "Jogos de ação e aventura") { };
            var categoryRpg = new Category("RPG", "Jogos de interpretação de papéis") { };
            var categorySports = new Category("Esportes", "Jogos esportivos") { };

            // Use reflection to set the Id for seeding
            var categoryActionId = Guid.Parse("11111111-1111-1111-1111-111111111111");
            var categoryRpgId = Guid.Parse("22222222-2222-2222-2222-222222222222");
            var categorySportsId = Guid.Parse("33333333-3333-3333-3333-333333333333");

            modelBuilder.Entity<Category>().HasData(
                new { Id = categoryActionId, Name = "Ação", Description = "Jogos de ação e aventura", IsActive = true, CreatedAt = DateTime.UtcNow },
                new { Id = categoryRpgId, Name = "RPG", Description = "Jogos de interpretação de papéis", IsActive = true, CreatedAt = DateTime.UtcNow },
                new { Id = categorySportsId, Name = "Esportes", Description = "Jogos esportivos", IsActive = true, CreatedAt = DateTime.UtcNow }
            );

            modelBuilder.Entity<Game>().HasData(
                new
                {
                    Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                    Title = "The Legend of Zelda: Breath of the Wild",
                    Description = "Explore um vasto mundo aberto em uma aventura épica",
                    Developer = "Nintendo",
                    Publisher = "Nintendo",
                    Price = 299.90m,
                    Stock = 50,
                    ReleaseDate = new DateTime(2017, 3, 3),
                    ImageUrl = "https://placeholder.svg?height=300&width=200&query=zelda+breath+of+the+wild",
                    IsActive = true,
                    CategoryId = categoryActionId,
                    CreatedAt = DateTime.UtcNow
                },
                new
                {
                    Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                    Title = "Elden Ring",
                    Description = "Um RPG de ação desafiador em um mundo sombrio",
                    Developer = "FromSoftware",
                    Publisher = "Bandai Namco",
                    Price = 249.90m,
                    Stock = 30,
                    ReleaseDate = new DateTime(2022, 2, 25),
                    ImageUrl = "https://placeholder.svg?height=300&width=200&query=elden+ring",
                    IsActive = true,
                    CategoryId = categoryRpgId,
                    CreatedAt = DateTime.UtcNow
                },
                new
                {
                    Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                    Title = "FIFA 24",
                    Description = "O melhor jogo de futebol do ano",
                    Developer = "EA Sports",
                    Publisher = "Electronic Arts",
                    Price = 299.90m,
                    Stock = 100,
                    ReleaseDate = new DateTime(2023, 9, 29),
                    ImageUrl = "https://placeholder.svg?height=300&width=200&query=fifa+24",
                    IsActive = true,
                    CategoryId = categorySportsId,
                    CreatedAt = DateTime.UtcNow
                }
            );
        }
    }
}
