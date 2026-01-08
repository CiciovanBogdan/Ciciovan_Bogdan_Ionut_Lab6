using System.Diagnostics;
using Ciciovan_Bogdan_Ionut_Lab6.Models;
using Microsoft.AspNetCore.Mvc;

namespace Ciciovan_Bogdan_Ionut_Lab6.Controllers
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

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
