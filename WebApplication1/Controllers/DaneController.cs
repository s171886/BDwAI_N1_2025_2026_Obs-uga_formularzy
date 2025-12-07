using Microsoft.AspNetCore.Mvc;
using NuGet.Protocol;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class DaneController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Form()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Form(Dane2 dane)
        {
            if (ModelState.IsValid)
            {
                return View("Wynik", dane);
            }
            else return View();
        }

        public IActionResult Wynik(Dane2 dane)
        {
            return View(dane);
        }
    }
}
