using Microsoft.AspNetCore.Mvc;
using ShopEase_Ecommerce.Models;

namespace ShopEase_Ecommerce.Controllers
{
    public class UserController : Controller
    {

        private readonly ShopEaseContext dbcontext;

        public UserController(ShopEaseContext _context)
        {
            this.dbcontext = _context;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User user)
        {
            dbcontext.Users.Add(user);
            dbcontext.SaveChanges();
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(User user)
        {
            User U = dbcontext.Users.Where(x => x.UEmail == user.UEmail && x.UPassword == user.UPassword).FirstOrDefault();

            if(U!=null)
            {
                HttpContext.Session.SetInt32("Uid", U.UId);
                int? userId = HttpContext.Session.GetInt32("Uid");
                TempData["userId"] = userId;
                TempData["username"] = U.UFirstName;
                return RedirectToAction("HomePage", "Home");
            }
            else
            {
                TempData["error"] = "Enter Valid Email Or Password";
                return RedirectToAction("Login");
            }
              
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ForgotPassword(User user)
        {
            var U = dbcontext.Users.Where(x => x.UEmail == user.UEmail).SingleOrDefault();
            if(U!=null)
            {
               
                U.UEmail = user.UEmail;
                U.UPassword = user.UPassword;

                dbcontext.Users.Update(U);
                dbcontext.SaveChanges();

                return RedirectToAction("Login");
            }
            return View();
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
