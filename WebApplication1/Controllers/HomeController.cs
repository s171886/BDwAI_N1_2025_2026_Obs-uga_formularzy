using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using NuGet.Protocol;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult About()
        {
            ViewBag.Name = "Dawid";
            ViewBag.godzina = DateTime.Now.Hour;
            ViewBag.powitanie = ViewBag.godzina < 17 ? "Dzieñ dobry" : "Dobry wieczór";
            return View();
        }

        public IActionResult Dane()
        {
            Dane[] osoby =
            {
                new Dane{Imie = "Marek", Nazwisko = "Kowalski" },
                new Dane{Imie = "Dawid", Nazwisko = "Leœniak" },
                new Dane{Imie = "Jakub", Nazwisko = "Strzech" }
            };

            return View(osoby);
        }

        public IActionResult UrodzinyForm()
        {
            return View();
        }

        public IActionResult Urodziny(Urodziny urodziny)
        {
            ViewBag.Message = $"witaj {urodziny.Imie} {urodziny.Nazwisko} masz {DateTime.Now.Year - urodziny.Rok}";
            return View();
        }

        public IActionResult KalkulatorForm()
        {
            return View();
        }

        public IActionResult Wynik(Kalkulator kalkulator)
        {
            int wynik = 0;

            if (kalkulator.Znak == "dod") wynik = kalkulator.Liczba1 + kalkulator.Liczba2;
            else if (kalkulator.Znak == "ode") wynik = kalkulator.Liczba1 - kalkulator.Liczba2;
            else if (kalkulator.Znak == "mno") wynik = kalkulator.Liczba1 * kalkulator.Liczba2;
            else if (kalkulator.Znak == "dzi") wynik = kalkulator.Liczba1 / kalkulator.Liczba2;

            ViewBag.wynik = wynik;
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
