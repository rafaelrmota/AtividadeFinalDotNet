using System.ComponentModel.DataAnnotations;
using GameStore.Domain.Validations;

namespace GameStore.Application.ViewModels
{
    public class GameViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "O título do jogo é obrigatório")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "O título deve ter entre 2 e 200 caracteres")]
        [Display(Name = "Título")]
        [ValidGameTitle(ErrorMessage = "Título de jogo inválido")]
        public string Title { get; set; } = string.Empty;

        [StringLength(2000, ErrorMessage = "A descrição não pode exceder 2000 caracteres")]
        [Display(Name = "Descrição")]
        [DataType(DataType.MultilineText)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "O desenvolvedor é obrigatório")]
        [StringLength(150, ErrorMessage = "O nome do desenvolvedor não pode exceder 150 caracteres")]
        [Display(Name = "Desenvolvedor")]
        public string Developer { get; set; } = string.Empty;

        [StringLength(150, ErrorMessage = "O nome da publicadora não pode exceder 150 caracteres")]
        [Display(Name = "Publicadora")]
        public string? Publisher { get; set; }

        [Required(ErrorMessage = "O preço é obrigatório")]
        [Range(0.01, 9999.99, ErrorMessage = "O preço deve estar entre 0.01 e 9999.99")]
        [Display(Name = "Preço")]
        [DisplayFormat(DataFormatString = "{0:C2}")]
        [DataType(DataType.Currency)]
        [MinimumPrice(9.99)]
        public decimal Price { get; set; }

        [Range(0, 1000, ErrorMessage = "O estoque deve estar entre 0 e 1000")]
        [Display(Name = "Estoque")]
        public int Stock { get; set; }

        [Display(Name = "Data de Lançamento")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? ReleaseDate { get; set; }

        [StringLength(500, ErrorMessage = "A URL da imagem não pode exceder 500 caracteres")]
        [Display(Name = "URL da Imagem")]
        [Url(ErrorMessage = "URL da imagem inválida")]
        public string? ImageUrl { get; set; }

        [Display(Name = "Ativo")]
        public bool IsActive { get; set; }

        [Required(ErrorMessage = "A categoria é obrigatória")]
        [Display(Name = "Categoria")]
        public Guid CategoryId { get; set; }

        [Display(Name = "Categoria")]
        public string? CategoryName { get; set; }

        [Display(Name = "Data de Criação")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}")]
        public DateTime CreatedAt { get; set; }

        [Display(Name = "Última Atualização")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}")]
        public DateTime? UpdatedAt { get; set; }
    }
}
