using GameStore.Domain.Entities;
using GameStore.Infrastructure.Data;
using GameStore.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Infrastructure.Repositories
{
    public class GameRepository : Repository<Game>, IGameRepository
    {
        public GameRepository(GameStoreDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Game>> GetAllWithCategoryAsync()
        {
            return await _dbSet
                .Include(g => g.Category)
                .OrderBy(g => g.Title)
                .ToListAsync();
        }

        public async Task<Game?> GetByIdWithCategoryAsync(Guid id)
        {
            return await _dbSet
                .Include(g => g.Category)
                .FirstOrDefaultAsync(g => g.Id == id);
        }

        public async Task<IEnumerable<Game>> GetByCategoryAsync(Guid categoryId)
        {
            return await _dbSet
                .Include(g => g.Category)
                .Where(g => g.CategoryId == categoryId)
                .OrderBy(g => g.Title)
                .ToListAsync();
        }

        public async Task<IEnumerable<Game>> GetActiveAsync()
        {
            return await _dbSet
                .Include(g => g.Category)
                .Where(g => g.IsActive)
                .OrderBy(g => g.Title)
                .ToListAsync();
        }
    }
}
