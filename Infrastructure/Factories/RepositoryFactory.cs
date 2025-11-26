using GameStore.Infrastructure.Data;
using GameStore.Infrastructure.Interfaces;
using GameStore.Infrastructure.Repositories;

namespace GameStore.Infrastructure.Factories
{
    public class RepositoryFactory
    {
        private readonly GameStoreDbContext _context;

        public RepositoryFactory(GameStoreDbContext context)
        {
            _context = context;
        }

        public ICategoryRepository CreateCategoryRepository()
        {
            return new CategoryRepository(_context);
        }

        public IGameRepository CreateGameRepository()
        {
            return new GameRepository(_context);
        }
    }
}
