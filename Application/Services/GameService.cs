using GameStore.Application.Interfaces;
using GameStore.Application.ViewModels;
using GameStore.Domain.Entities;
using GameStore.Infrastructure.Interfaces;
using Mapster;

namespace GameStore.Application.Services
{
    public class GameService : IGameService
    {
        private readonly IGameRepository _gameRepository;
        private readonly ICategoryRepository _categoryRepository;

        public GameService(IGameRepository gameRepository, ICategoryRepository categoryRepository)
        {
            _gameRepository = gameRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task<IEnumerable<GameViewModel>> GetAllAsync()
        {
            var games = await _gameRepository.GetAllWithCategoryAsync();
            return games.Adapt<IEnumerable<GameViewModel>>();
        }

        public async Task<GameViewModel?> GetByIdAsync(Guid id)
        {
            var game = await _gameRepository.GetByIdWithCategoryAsync(id);
            return game?.Adapt<GameViewModel>();
        }

        public async Task<IEnumerable<GameViewModel>> GetByCategoryAsync(Guid categoryId)
        {
            var games = await _gameRepository.GetByCategoryAsync(categoryId);
            return games.Adapt<IEnumerable<GameViewModel>>();
        }

        public async Task<IEnumerable<GameViewModel>> SearchAsync(string searchTerm, Guid? categoryId = null)
        {
            var games = await _gameRepository.GetAllWithCategoryAsync();

            // Filtrar por termo de busca
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.ToLower();
                games = games.Where(g =>
                    g.Title.ToLower().Contains(term) ||
                    g.Developer.ToLower().Contains(term) ||
                    g.Description != null && g.Description.ToLower().Contains(term) ||
                    g.Publisher != null && g.Publisher.ToLower().Contains(term)
                ).ToList();
            }

            // Filtrar por categoria
            if (categoryId.HasValue && categoryId.Value != Guid.Empty)
            {
                games = games.Where(g => g.CategoryId == categoryId.Value).ToList();
            }

            return games.Adapt<IEnumerable<GameViewModel>>();
        }

        public async Task<GameViewModel> CreateAsync(GameViewModel viewModel)
        {
            var game = viewModel.Adapt<Game>();
            
            await _gameRepository.AddAsync(game);
            await _gameRepository.SaveChangesAsync();

            var createdGame = await _gameRepository.GetByIdWithCategoryAsync(game.Id);
            return createdGame!.Adapt<GameViewModel>();
        }

        public async Task<GameViewModel> UpdateAsync(GameViewModel viewModel)
        {
            var game = await _gameRepository.GetByIdAsync(viewModel.Id);
            
            if (game == null)
                throw new KeyNotFoundException($"Jogo com ID {viewModel.Id} não encontrado");

            viewModel.Adapt(game);

            _gameRepository.Update(game);
            await _gameRepository.SaveChangesAsync();

            var updatedGame = await _gameRepository.GetByIdWithCategoryAsync(game.Id);
            return updatedGame!.Adapt<GameViewModel>();
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var game = await _gameRepository.GetByIdAsync(id);
            
            if (game == null)
                return false;

            _gameRepository.Delete(game);
            await _gameRepository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _gameRepository.ExistsAsync(id);
        }

        public async Task UpdateStockAsync(Guid id, int quantity)
        {
            var game = await _gameRepository.GetByIdAsync(id);
            
            if (game == null)
                throw new KeyNotFoundException($"Jogo com ID {id} não encontrado");

            game.UpdateStock(quantity);
            _gameRepository.Update(game);
            await _gameRepository.SaveChangesAsync();
        }
    }
}
