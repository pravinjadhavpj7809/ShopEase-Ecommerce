using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopEase_Ecommerce.Models;
using System.Diagnostics;

namespace ShopEase_Ecommerce.Controllers
{
    public class HomeController : Controller
    {
        private readonly ShopEaseContext dbcontext;

        public HomeController(ShopEaseContext _dbcontext)
        {
            this.dbcontext = _dbcontext;
        }
        public IActionResult Search(string query)
        {
            if (string.IsNullOrEmpty(query))
            {
                ViewBag.MessNull = "Please enter a search term.";
                return View("HomePage", new List<Category>()); // Return empty result if no query is provided
            }

            var products = dbcontext.Categories
                .Where(p => p.CName.Contains(query))
                .ToList();
            if (!products.Any()) // Check if no category is found
            {
                ViewBag.Message = "Category not found!";
            }

            return View("HomePage", products); // Assuming the search results will be displayed on Index view
        }

        public IActionResult HomePage()
        {

            int? userId = HttpContext.Session.GetInt32("Uid");
            TempData["userId"] = userId;
            return View(dbcontext.Categories.OrderByDescending(x => x.CId).ToList());
        }

        public IActionResult ViewProducts(int id)
        {
            int? userId = HttpContext.Session.GetInt32("Uid");
            TempData["userId"] = userId;

            TempData["Id"] = id;
            List<Product> pr = dbcontext.Products.Where(x => x.CategoryId == id).ToList();
            return View(pr);
        }

        [HttpPost]
        public IActionResult AddToCart(int id)
        {
            int? userId = HttpContext.Session.GetInt32("Uid");
            TempData["userId"] = userId;

            var UniqueId = dbcontext.Carts.Where(x => x.CProId == id).SingleOrDefault();
            if (UniqueId != null)
            {
                TempData["Uni"] = "Product is already present";
                return RedirectToAction("ViewCart");
            }
            if (userId != null && UniqueId == null)
            {
                var P = dbcontext.Products.Where(x => x.PId == id).SingleOrDefault();
                Cart C = new Cart();
                C.CDate = DateTime.Now;
                C.CUserId = userId;
                C.CProId = P.PId;
                C.CProImage = P.ProImage;
                C.CProductName = P.PName;
                C.Price = P.PPrice;
                dbcontext.Carts.Add(C);
                dbcontext.SaveChanges();
                return RedirectToAction("ViewProducts", new { id = TempData["Id"] });
            }
            else
            {
                return RedirectToAction("Login", "User");
            }
        }

        public IActionResult ViewCart()
        {

            int? userId = HttpContext.Session.GetInt32("Uid");
            TempData["userId"] = userId;

            List<Cart> C = dbcontext.Carts.Where(x => x.CUserId == userId).OrderByDescending(x => x.CUserId).ToList();
            return View(C);
        }


        public IActionResult RemovefromCart(int id)
        {
            var Pro = dbcontext.Carts.FirstOrDefault(x => x.CProId == id);
            dbcontext.Carts.Remove(Pro);
            dbcontext.SaveChanges();
            return RedirectToAction("ViewCart");
        }

        public IActionResult Order(int id)
        {
            int? userId = HttpContext.Session.GetInt32("Uid");
            TempData["userId"] = userId;
            if (userId != null)
            {
                var product = dbcontext.Products.Where(x => x.PId == id).SingleOrDefault();

                ProductOrderModel viewModel = new ProductOrderModel
                {
                    Product = product,
                    Order = new Order()
                };

                return View(viewModel);
            }

            return RedirectToAction("Login", "User");
        }

       
        public IActionResult SubmitOrder(ProductOrderModel viewModel)
        {
            int? userId = HttpContext.Session.GetInt32("Uid");
            TempData["userId"] = userId;

            var pr = dbcontext.Products.Where(x => x.PId == viewModel.Product.PId).SingleOrDefault();

            Order O = new Order();
            if(pr!=null)
            {
                O.OProductId = pr.PId;
                O.OProductName = pr.PName;
                O.OrderDate = DateTime.Now;
                O.OAddress = viewModel.Order.OAddress;
                O.OTotalAmount = pr.PPrice;
                O.OUserId = (int)userId;

                dbcontext.Orders.Add(O);
                dbcontext.SaveChanges();

                // Store Cart Count in Session
                int count = HttpContext.Session.GetInt32("NewOrdercnt") ?? 0;
                count++;
                HttpContext.Session.SetInt32("OrderCount", count);
            }
            return RedirectToAction("HomePage");
        }

        public IActionResult ViewOrder()
        {
            int? userId = HttpContext.Session.GetInt32("Uid");
            TempData["userId"] = userId;
            if (userId != null)
            {
                // Reset the cart count in session
                HttpContext.Session.SetInt32("OrderCount", 0);

                return View(dbcontext.Orders.OrderByDescending(x => x.OId).ToList());
            }
            return RedirectToAction("Login");
        }

        public IActionResult EmptyCart()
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