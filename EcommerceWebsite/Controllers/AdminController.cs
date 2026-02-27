using EcommerceWebsite.Data;
using EcommerceWebsite.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcommerceWebsite.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AdminController(ApplicationDbContext context) => _context = context;
        public IActionResult Dashboard()
        {
            return View();
        }
        public IActionResult Index(string searchString)
        {
            // 1. Pehle Admin Check karein
            if (!User.Identity.IsAuthenticated || User.Identity.Name != "admin@yourstore.com")
            {
                // Agar admin nahi hai toh Access Denied par bhej dein
                return RedirectToAction("AccessDenied", "Account");
            }

            // 2. Database se products ki query start karein
            var productsQuery = _context.Products.AsQueryable();

            // 3. Stats calculate karein (Dashboard ke liye)
            ViewBag.TotalProducts = productsQuery.Count();
            ViewBag.LowStock = productsQuery.Count(p => p.Stock < 5);
            ViewBag.TotalCategories = productsQuery.Select(p => p.Category).Distinct().Count();
            ViewBag.TotalCustomers = _context.Users.Count();

            // 4. Search filter apply karein
            if (!string.IsNullOrEmpty(searchString))
            {
                productsQuery = productsQuery.Where(s =>
                    s.Name.Contains(searchString) ||
                    s.Category.Contains(searchString));

                ViewBag.CurrentSearch = searchString; // Search box mein text rakhne ke liye
            }

            // 5. Final list nikal kar View ko bhej dein
            var result = productsQuery.ToList();
            return View(result);
        }
        public IActionResult AccessDenied()
        {
            return View(); // Ek simple view banayein jispe likha ho "You don't have permission"
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var product = _context.Products.Find(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
     
        public IActionResult Create() => View();

   
        [HttpPost]
        public IActionResult Create(Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Add(product);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }

        public IActionResult Edit(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost]
        public IActionResult Edit(Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Products.Update(product);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index)); 
            }
            return View(product); 
        }


    }
}
