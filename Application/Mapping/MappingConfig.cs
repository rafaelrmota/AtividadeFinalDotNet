using GameStore.Application.ViewModels;
using GameStore.Domain.Entities;
using Mapster;

namespace GameStore.Application.Mapping
{
    /// <summary>
    /// Configuração de mapeamento entre entidades e ViewModels usando Mapster
    /// Segue o padrão de arquitetura limpa, mantendo a separação entre camadas
    /// </summary>
    public static class MappingConfig
    {
        public static void RegisterMappings()
        {
            TypeAdapterConfig<Game, GameViewModel>
                .NewConfig()
                .Map(dest => dest.CategoryName, src => src.Category != null ? src.Category.Name : string.Empty)
                .Compile();

            TypeAdapterConfig<GameViewModel, Game>
                .NewConfig()
                .IgnoreNullValues(true)
                .Compile();

            TypeAdapterConfig<Category, CategoryViewModel>
                .NewConfig()
                .Compile();

            TypeAdapterConfig<CategoryViewModel, Category>
                .NewConfig()
                .IgnoreNullValues(true)
                .Compile();
        }
    }
}
