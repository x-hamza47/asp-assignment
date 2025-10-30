using crud_practice.Data;
using crud_practice.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace crud_practice.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext context;
        public ProductsController(ApplicationDbContext context)
        {
            this.context = context;
        }

        public async Task<IActionResult> Index()
        {
            var products = await context.Products.ToListAsync();
            return View(products);
        }
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Add(Product product)
        {
            if (ModelState.IsValid)
            {
                await context.AddAsync(product);
                await context.SaveChangesAsync();
                return RedirectToAction("Index");  
            }
            return View(product);
        }
        public IActionResult Edit(int id)
        {
            var productExists =  context.Products.Find(id);
            if (productExists == null)
            {
                return NotFound();
            }
            ViewBag.QualityList = new SelectList(
                new List<string> { "High", "Medium", "Low" },
                productExists.Quality
            );
            return View(productExists);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Product product)
        {
            if (ModelState.IsValid)
            {
                context.Products.Update(product);
                await context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(product);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var productExists = await context.Products.FindAsync(id);
            if (productExists == null)
            {
                return NotFound();
            }
            context.Products.Remove(productExists);
            await context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
