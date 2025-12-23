using System.Diagnostics;
using LoginForm.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
namespace LoginForm.Controllers
{
    public class HomeController : Controller
    {
        private readonly UserformContext userform;

        //private readonly ILogger<HomeController> _logger;

        //public HomeController(ILogger<HomeController> logger)
        //{
        //    _logger = logger;
        //}

        public HomeController(UserformContext userform)
        {
            this.userform = userform;
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult login()
        {
            if (HttpContext.Session.GetString("mykey") != null)
            {
                return RedirectToAction("logout");
            }            
            return View();
        }
        [HttpPost]
        public IActionResult login(User user)
        {
            var data = userform.Users.Where(x => x.Email == user.Email && x.Password == user.Password).FirstOrDefault();
            if (data != null)
            {
                HttpContext.Session.SetString("mykey",user.Email);
                return RedirectToAction("dashboard");
            }
            else
            {
                ViewBag.error = "Login Failed";
            }            
            return View();
        }

        public IActionResult dashboard()
        {
            if (HttpContext.Session.GetString("mykey") != null)            
            {
                ViewBag.session = HttpContext.Session.GetString("mykey");
            }
            else
            {
                return RedirectToAction("login");
            }
            
            return View();
        }

        public IActionResult logout()
        {
            if (HttpContext.Session.GetString("mykey") != null)
            {
                HttpContext.Session.Remove("mykey");
                return RedirectToAction("login");
            }
            
            return View();
        }

        public IActionResult Register()
        {

            return View();
        }

        [HttpPost]
        public IActionResult Register(User user)
        {
            if (ModelState.IsValid)
            {
                userform.Users.Add(user);
                userform.SaveChanges();
                TempData["mytem"] = "Register is sucessfully";
                return RedirectToAction("login");
            }

            return View();
        }


        //public IActionResult login()
        //{
        //    if (HttpContext.Session.GetString("mykey") != null)
        //    {
        //        return RedirectToAction("logout");
        //    }

        //    return View();
        //}

        //[HttpPost]
        //public IActionResult login(User user)
        //{
        //    var data = userform.Users.Where(z => z.Email == user.Email && z.Password == user.Password).FirstOrDefault();
        //    if (data != null)
        //    {
        //           HttpContext.Session.SetString("mykey",user.Email);
        //           //ViewBag.session = HttpContext.Session.GetString("mykey");

        //        return RedirectToAction("dashboard");
        //    }
        //    else
        //    {
        //       ViewBag.error = "Login Failed";
        //    }

        //    return View();
        //}

        //public IActionResult dashboard()
        //{
        //    if (HttpContext.Session.GetString("mykey") != null)
        //    {
        //        ViewBag.session = HttpContext.Session.GetString("mykey");
        //    }
        //    else
        //    {
        //        return RedirectToAction("login");
        //    }


        //    return View();
        //}
        //public IActionResult logout()
        //{
        //    if (HttpContext.Session.GetString("mykey") != null)
        //    {
        //        HttpContext.Session.Remove("mykey");
        //        return RedirectToAction("login");
        //    }
        //    return View();
        //}

        //public IActionResult Register()
        //{
        //    return View();
        //}

        //[HttpPost]
        //public IActionResult Register(User user)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        userform.Users.Add(user);
        //        userform.SaveChanges();
        //        return RedirectToAction("login");
        //    }           

        //    return View();
        //}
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
