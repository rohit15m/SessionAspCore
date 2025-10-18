using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SessionAspCore.Models;

namespace SessionAspCore.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            HttpContext.Session.SetString("SessionKeyName", "SessionValue");
            return View();
        }
        public IActionResult About()
        {
            if (HttpContext.Session.GetString("SessionKeyName") != null)
            {
                ViewBag.data = HttpContext.Session.GetString("SessionKeyName").ToString();

            }
            return View();
        }
        public IActionResult Details()
        {
            if (HttpContext.Session.GetString("SessionKeyName") != null)
            {
                ViewBag.data = HttpContext.Session.GetString("SessionKeyName").ToString();

            }
            return View();
        }

        public IActionResult Logout() {
            if (HttpContext.Session.GetString("SessionKeyName") != null)
            {
                HttpContext.Session.Remove("SessionKeyName");

            }

            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
