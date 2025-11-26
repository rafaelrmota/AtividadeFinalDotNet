using GameStore.Application.ViewModels;

namespace GameStore.Application.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryViewModel>> GetAllAsync();
        Task<CategoryViewModel?> GetByIdAsync(Guid id);
        Task<CategoryViewModel> CreateAsync(CategoryViewModel viewModel);
        Task<CategoryViewModel> UpdateAsync(CategoryViewModel viewModel);
        Task<bool> DeleteAsync(Guid id);
        Task<bool> ExistsAsync(Guid id);
    }
}
