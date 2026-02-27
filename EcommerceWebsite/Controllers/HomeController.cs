
using EcommerceWebsite.Data;
using EcommerceWebsite.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace EcommerceWebsite.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int PageSize = 8;
        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index(string searchString, string category)
        {
           
            var productsQuery = _context.Products.AsQueryable();

            
            if (!string.IsNullOrEmpty(category))
            {
                productsQuery = productsQuery.Where(p => p.Category == category);
            }

       
            if (!string.IsNullOrEmpty(searchString))
            {
                productsQuery = productsQuery.Where(p => p.Name.Contains(searchString)
                                                || p.Description.Contains(searchString));
            }

        
            var filteredProducts = productsQuery.ToList();

            return View(filteredProducts);
        }
       
        public async Task<IActionResult> Product(
     string category,
     int page = 1
 )
        {
            var query = _context.Products.AsQueryable();

            if (!string.IsNullOrEmpty(category))
                query = query.Where(p => p.Category == category);

            int totalItems = await query.CountAsync();

            var products = await query
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages =
                (int)Math.Ceiling(totalItems / (double)PageSize);

            return View(products);
        }

        public IActionResult Details(int id)
        {
            // Current product fetch karein
            var product = _context.Products.FirstOrDefault(p => p.Id == id);

            if (product == null) return NotFound();

            // Similar products: Same category, different ID, take 6
            ViewBag.RelatedProducts = _context.Products
                .Where(p => p.Category == product.Category && p.Id != id)
                .Take(6)
                .ToList();

            return View(product);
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
