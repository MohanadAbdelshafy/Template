using Microsoft.AspNetCore.Mvc;
using Template.Models;

namespace Template.Controllers
{
    public class ProductController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            //ContentResult contentResult = new ContentResult()
            //{
            //    Content = "<h1>Hello from ProductController</h1>",
            //    StatusCode = 200,
            //    ContentType = "text/html"
            //};
            // return contentResult;
            return View();
        }
        public IActionResult GetProduct()
        {
            var product = new List<Product>()
            {
             new Product { Id = 1, Name = "Product 1" },
             new Product { Id = 2, Name = "Product 2" },
            };
            return Json(product);
        }
        public IActionResult GetProductById(int id)
        { 
        if(id<0) return BadRequest();
            else if(id==0)return RedirectToAction(nameof(Index));
        else if (id<10)return NotFound();
        else return Json(new Product { Id = id, Name = $"Product {id}" });
        }
        public IActionResult FileAction()
        {
            var FileBytes = System.IO.File.ReadAllBytes("wwwroot/files/Lecture 1 - Assembly - Dr. Sara Elmetwally.pdf");
            return File(FileBytes, "application/pdf", "Lecture 1 - Assembly - Dr. Sara Elmetwally.pdf");
        }
        public IActionResult RedirectAction()
        {
            return Redirect("http://google.com");
        }
    }
}
