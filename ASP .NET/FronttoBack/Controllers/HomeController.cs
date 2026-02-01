using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebAppPractiece.Data;
using WebAppPractiece.Models;

namespace WebAppPractiece.Controllers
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
            List<Slider> sliders = _context.Sliders.ToList();
            return View(sliders);
        }
    }
}
