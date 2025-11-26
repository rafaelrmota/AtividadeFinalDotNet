using GameStore.Domain.Entities;

namespace GameStore.Infrastructure.Interfaces
{
    public interface ICategoryRepository : IRepository<Category>
    {
        Task<IEnumerable<Category>> GetActiveAsync();
    }
}
