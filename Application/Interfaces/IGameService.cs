using GameStore.Application.ViewModels;

namespace GameStore.Application.Interfaces
{
    public interface IGameService
    {
        Task<IEnumerable<GameViewModel>> GetAllAsync();
        Task<GameViewModel?> GetByIdAsync(Guid id);
        Task<IEnumerable<GameViewModel>> GetByCategoryAsync(Guid categoryId);
        Task<GameViewModel> CreateAsync(GameViewModel viewModel);
        Task<GameViewModel> UpdateAsync(GameViewModel viewModel);
        Task<bool> DeleteAsync(Guid id);
        Task<bool> ExistsAsync(Guid id);
        Task UpdateStockAsync(Guid id, int quantity);
        Task<IEnumerable<GameViewModel>> SearchAsync(string searchTerm, Guid? categoryId = null);
    }
}
