using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MiniProject_MVC_Movie.Models;

namespace MiniProject_MVC_Movie.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index() => View();

        public IActionResult Privacy() => View();

        // Action för AccessDenied
        public IActionResult AccessDenied()
        {
            return View(); // ska ligga i Views/Shared/AccessDenied.cshtml
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
