using GameStore.Domain.Entities;

namespace GameStore.Infrastructure.Interfaces
{
    public interface IGameRepository : IRepository<Game>
    {
        Task<IEnumerable<Game>> GetAllWithCategoryAsync();
        Task<Game?> GetByIdWithCategoryAsync(Guid id);
        Task<IEnumerable<Game>> GetByCategoryAsync(Guid categoryId);
        Task<IEnumerable<Game>> GetActiveAsync();
    }
}
