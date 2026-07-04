using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ShopEase_Ecommerce.Models;

namespace ShopEase_Ecommerce.Controllers
{
   
    public class Admin : Controller
    {
        private readonly ShopEaseContext dbcontext;

        public Admin(ShopEaseContext _context)
        {
            this.dbcontext = _context;
        }

        //changes in sql
        //1.increase the size of description column
       
        public IActionResult ManageUser()
        {
            
            return View(dbcontext.Users.ToList());
        }
        public IActionResult Index()
        {
            TempData["Usercnt"] = dbcontext.Users.Count();
            return View(dbcontext.Categories.ToList().OrderByDescending(x => x.CId));
        }

        [HttpGet]
        public IActionResult AddCategory()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddCategory(Category category,IFormFile imgfile)
        {

            Category cat = new Category();
            string physicalPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "CatImage");

            // Create the directory if it doesn't exist
            if (!Directory.Exists(physicalPath))
                Directory.CreateDirectory(physicalPath);

            // Construct the full path for the image
            string filePath = Path.Combine(physicalPath, imgfile.FileName);

            // Save the file to the specified path
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                imgfile.CopyTo(stream);

            }
            cat.CId = category.CId;
            cat.CName = category.CName;
            cat.CatImage = imgfile.FileName;

            dbcontext.Categories.Add(cat);
            dbcontext.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult AddProduct()
        {
            List<Category> li = dbcontext.Categories.ToList();
            ViewBag.Category = new SelectList(li, "CId", "CName");
            return View();
        }

        [HttpPost]
        public IActionResult AddProduct(Product product,IFormFile imgfile)
        {
            Product pr = new Product();
            string physicalPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "ProImage");

            // Create the directory if it doesn't exist
            if (!Directory.Exists(physicalPath))
                Directory.CreateDirectory(physicalPath);

            // Construct the full path for the image
            string filePath = Path.Combine(physicalPath, imgfile.FileName);

            // Save the file to the specified path
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                imgfile.CopyTo(stream);

            }
            pr.PId = product.PId;
            pr.PName = product.PName;
            pr.PPrice = product.PPrice;
            pr.CategoryId = product.ProFk;
            pr.PDescription = product.PDescription;
            pr.ProImage = imgfile.FileName;
            pr.Stock = product.Stock;

            dbcontext.Products.Add(pr);
            dbcontext.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult ViewProduct(int id)
        {
            List<Product> li = dbcontext.Products.Where(x => x.CategoryId == id).ToList();
            return View(li);
        }

        [HttpGet]
        public IActionResult Update(int id)
        {
            var cat = dbcontext.Categories.Where(x => x.CId == id).FirstOrDefault();
            return View(cat);
        }

        [HttpPost]
        public IActionResult Update(Category category)
        {
            //dbcontext.Categories.Update(category);
            dbcontext.Categories.Remove(category);
            dbcontext.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult DeletUser(int id)
        {
            var U = dbcontext.Users.Where(x => x.UId == id).SingleOrDefault();
            dbcontext.Users.Remove(U);
            dbcontext.SaveChanges();
            return RedirectToAction("Index");
            return View();
        }


    }
}
