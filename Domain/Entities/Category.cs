using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GameStore.Domain.Entities
{
    public class Category : Entity
    {
        [Required(ErrorMessage = "O nome da categoria é obrigatório")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 100 caracteres")]
        public string Name { get; private set; }

        [StringLength(500, ErrorMessage = "A descrição não pode exceder 500 caracteres")]
        public string? Description { get; private set; }

        public bool IsActive { get; private set; }

        // Navigation property
        public virtual ICollection<Game> Games { get; private set; }

        // Construtor padrão
        public Category()
        {
            Name = string.Empty;              // Inicializa string obrigatória
            Games = new List<Game>();          // Inicializa coleção
            IsActive = true;
        }

        // Construtor principal
        public Category(string name, string? description = null) : this()
        {
            Name = name;
            Description = description;
        }

        public void Update(string name, string? description)
        {
            Name = name;
            Description = description;
            SetUpdatedAt();
        }

        public void Activate() => IsActive = true;
        public void Deactivate() => IsActive = false;
    }
}
