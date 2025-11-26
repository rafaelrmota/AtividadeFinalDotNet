using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using GameStore.Application.Interfaces;
using GameStore.Application.ViewModels;

namespace GameStore.Presentation.Controllers
{
    public class GamesController : Controller
    {
        private readonly IGameService _gameService;
        private readonly ICategoryService _categoryService;

        public GamesController(IGameService gameService, ICategoryService categoryService)
        {
            _gameService = gameService;
            _categoryService = categoryService;
        }

        // GET: Games
        public async Task<IActionResult> Index()
        {
            var games = await _gameService.GetAllAsync();
            return View(games);
        }

        [HttpGet]
        public async Task<IActionResult> Search(string searchTerm, string? categoryId = null)
        {
            Guid? parsedCategoryId = null;
            
            if (!string.IsNullOrEmpty(categoryId) && Guid.TryParse(categoryId, out var categoryIdGuid))
            {
                parsedCategoryId = categoryIdGuid;
            }

            var games = await _gameService.SearchAsync(searchTerm, parsedCategoryId);
            
            // Retornar partial view para ser renderizado via AJAX
            return PartialView("_GamesTable", games);
        }

        // GET: Games/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
                return NotFound();

            var game = await _gameService.GetByIdAsync(id.Value);
            
            if (game == null)
                return NotFound();

            return View(game);
        }

        // GET: Games/Create
        public async Task<IActionResult> Create()
        {
            await PopulateCategoriesDropDown();
            return View();
        }

        // POST: Games/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(GameViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                await _gameService.CreateAsync(viewModel);
                TempData["Success"] = "Jogo criado com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            
            await PopulateCategoriesDropDown(viewModel.CategoryId);
            return View(viewModel);
        }

        // GET: Games/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
                return NotFound();

            var game = await _gameService.GetByIdAsync(id.Value);
            
            if (game == null)
                return NotFound();

            await PopulateCategoriesDropDown(game.CategoryId);
            return View(game);
        }

        // POST: Games/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, GameViewModel viewModel)
        {
            if (id != viewModel.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    await _gameService.UpdateAsync(viewModel);
                    TempData["Success"] = "Jogo atualizado com sucesso!";
                    return RedirectToAction(nameof(Index));
                }
                catch (KeyNotFoundException)
                {
                    return NotFound();
                }
            }
            
            await PopulateCategoriesDropDown(viewModel.CategoryId);
            return View(viewModel);
        }

        // GET: Games/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
                return NotFound();

            var game = await _gameService.GetByIdAsync(id.Value);
            
            if (game == null)
                return NotFound();

            return View(game);
        }

        // POST: Games/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var result = await _gameService.DeleteAsync(id);
            
            if (result)
            {
                TempData["Success"] = "Jogo excluído com sucesso!";
                return RedirectToAction(nameof(Index));
            }

            TempData["Error"] = "Erro ao excluir jogo.";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateCategoriesDropDown(object? selectedCategory = null)
        {
            var categories = await _categoryService.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", selectedCategory);
        }
    }
}
