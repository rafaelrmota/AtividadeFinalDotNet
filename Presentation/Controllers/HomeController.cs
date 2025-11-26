using Microsoft.AspNetCore.Mvc;
using GameStore.Application.Interfaces;

namespace GameStore.Presentation.Controllers
{
    public class HomeController : Controller
    {
        private readonly IGameService _gameService;
        private readonly ICategoryService _categoryService;

        public HomeController(IGameService gameService, ICategoryService categoryService)
        {
            _gameService = gameService;
            _categoryService = categoryService;
        }

        public IActionResult Index()
        {
            // Redireciona para a lista de jogos (Views/Games/Index.cshtml)
            return RedirectToAction("Index", "Games");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            // Retorna Problem() em vez de tentar renderizar uma view Error que não existe
            return Problem(title: "An unexpected error occurred.");
        }
    }
}