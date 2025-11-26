using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GameStore.Domain.Entities
{
    public class Game : Entity
    {
        [Required(ErrorMessage = "O título do jogo é obrigatório")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "O título deve ter entre 2 e 200 caracteres")]
        public string Title { get; private set; }

        [StringLength(2000, ErrorMessage = "A descrição não pode exceder 2000 caracteres")]
        public string? Description { get; private set; }

        [Required(ErrorMessage = "O desenvolvedor é obrigatório")]
        [StringLength(150, ErrorMessage = "O nome do desenvolvedor não pode exceder 150 caracteres")]
        public string Developer { get; private set; }

        [StringLength(150, ErrorMessage = "O nome da publicadora não pode exceder 150 caracteres")]
        public string? Publisher { get; private set; }

        [Required(ErrorMessage = "O preço é obrigatório")]
        [Range(0.01, 9999.99, ErrorMessage = "O preço deve estar entre 0.01 e 9999.99")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; private set; }

        [Range(0, 1000, ErrorMessage = "O estoque deve estar entre 0 e 1000")]
        public int Stock { get; private set; }

        [DataType(DataType.Date)]
        public DateTime? ReleaseDate { get; private set; }

        [StringLength(500, ErrorMessage = "A URL da imagem não pode exceder 500 caracteres")]
        [Url(ErrorMessage = "URL da imagem inválida")]
        public string? ImageUrl { get; private set; }

        public bool IsActive { get; private set; }

        // Foreign Key
        [Required(ErrorMessage = "A categoria é obrigatória")]
        public Guid CategoryId { get; private set; }

        // Navigation property
        [ForeignKey("CategoryId")]
        public virtual Category? Category { get; private set; } // Tornada anulável para eliminar warning

        // Construtor protegido para EF Core
        public Game()
        {
            Title = string.Empty;
            Developer = string.Empty;
            CategoryId = Guid.Empty;
            IsActive = true;
        }

        // Construtor principal com parâmetros
        public Game(
            string title,
            string developer,
            decimal price,
            Guid categoryId,
            string? description = null,
            string? publisher = null,
            int stock = 0,
            DateTime? releaseDate = null,
            string? imageUrl = null)
        {
            Title = title;
            Developer = developer;
            Price = price;
            CategoryId = categoryId;
            Description = description;
            Publisher = publisher;
            Stock = stock;
            ReleaseDate = releaseDate;
            ImageUrl = imageUrl;
            IsActive = true;
        }

        public void Update(
            string title,
            string developer,
            decimal price,
            Guid categoryId,
            string? description = null,
            string? publisher = null,
            DateTime? releaseDate = null,
            string? imageUrl = null)
        {
            Title = title;
            Developer = developer;
            Price = price;
            CategoryId = categoryId;
            Description = description;
            Publisher = publisher;
            ReleaseDate = releaseDate;
            ImageUrl = imageUrl;
            SetUpdatedAt();
        }

        public void UpdateStock(int quantity)
        {
            Stock = quantity;
            SetUpdatedAt();
        }

        public void AddStock(int quantity)
        {
            Stock += quantity;
            SetUpdatedAt();
        }

        public void RemoveStock(int quantity)
        {
            if (Stock - quantity < 0)
                throw new InvalidOperationException("Estoque insuficiente");

            Stock -= quantity;
            SetUpdatedAt();
        }

        public void Activate() => IsActive = true;
        public void Deactivate() => IsActive = false;
    }
}
