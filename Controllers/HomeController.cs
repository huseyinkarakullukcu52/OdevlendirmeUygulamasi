using Microsoft.AspNetCore.Mvc;
using OdevlendirmeUygulamasi.Data;

namespace OdevlendirmeUygulamasi.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Hakkimizda()
        {
            return View();
        }

        public IActionResult Iletisim()
        {
            return View();
        }

    }
}
