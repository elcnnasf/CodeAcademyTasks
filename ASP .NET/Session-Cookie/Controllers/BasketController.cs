using EntityFrameworkProject.Data;
using EntityFrameworkProject.Models;
using EntityFrameworkProject.ViewModels.BasketVMs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace EntityFrameworkProject.Controllers
{
    public class BasketController : Controller
    {
        private readonly AppDbContext _context;

        public BasketController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            List<BasketVM> basket = JsonConvert.DeserializeObject<List<BasketVM>>(HttpContext.Request.Cookies["basket"]);

            List<BasketDetailVM> basketDetails = new();

            foreach (var item in basket)
            {
                Product product = await _context.Products.Include(m => m.ProductImages).Include(m => m.Cate).FirstOrDefaultAsync(m => m.Id == item.Id
                && !m.IsDeleted);

                basketDetails.Add(new BasketDetailVM
                {
                    Id = item.Id,
                    Count = item.Count,
                    Image = product.ProductImages.FirstOrDefault(m => m.IsMain)?.Image,
                    Name = product.Name,
                    Category = product.Category.Name,
                    Price = product.Price,
                    TotalPrice = product.Price * item.Count
                });
            }

            return View(basketDetails);
        }

        [HttpPost]
        public async Task<IActionResult> Add(int? id)
        {
            if (id is null) return BadRequest();

            bool isExist = await _context.Products.AnyAsync(p => p.Id == id);

            if (!isExist) return NotFound();

            List<BasketVM> basket;

            if (HttpContext.Request.Cookies["basket"] != null)
            {
                basket = JsonConvert.DeserializeObject<List<BasketVM>>(HttpContext.Request.Cookies["basket"]);
            }
            else
            {
                basket = new();
            }

            var isProductExist = basket.FirstOrDefault(m => m.Id == id);

            if (isProductExist == null)
            {
                basket.Add(new BasketVM()
                {
                    Id = (int)id,
                    Count = 1
                });
            }
            else
            {
                isProductExist.Count++;
            }

            HttpContext.Response.Cookies.Append("basket", JsonConvert.SerializeObject(basket));

            return RedirectToAction("Index", "Home");
        }
    }
}
