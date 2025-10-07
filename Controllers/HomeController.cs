using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Sessions_login.Models;

namespace Sessions_login.Controllers
{
    public class HomeController : Controller
    {
        private readonly LoginContext context;

        public HomeController(LoginContext context)
        {
            this.context = context;
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("UserSession") != null)
            {

             return RedirectToAction("Dashboard");
            }
            return View();
        }
        [HttpPost]
        public IActionResult Login(LoginDetail User)
        {
            var MyUser = context.LoginDetails
                .FirstOrDefault(x => x.Email == User.Email && x.Password == User.Password);

            if (MyUser != null)
            {
                HttpContext.Session.SetString("UserSession", MyUser.Email);
                return RedirectToAction("Dashboard");
            }
            else
            {
                ViewBag.Error = "Invalid Email or Password";
                return View();
            }
        }
        public IActionResult Dashboard()
        {
            if(HttpContext.Session.GetString("UserSession") !=null) {

                ViewBag.MySession = HttpContext.Session.GetString("UserSession").ToString();
            }
            else
            {
                return RedirectToAction("Login");
            }

                return View();
        }
        public IActionResult Logout()
        {
            if (HttpContext.Session.GetString("UserSession") != null)
            {

                HttpContext.Session.Remove("UserSession");
                return RedirectToAction("Login");
            }
            return View();
        }
        public IActionResult Register()
        {

            return View();
        }
        [HttpPost]
        public async Task <IActionResult> Register(LoginDetail user)
        {
            if (ModelState.IsValid) {
                await context.LoginDetails.AddAsync(user);
                await context.SaveChangesAsync();
                TempData["success"] = "Registered successfull";
                return RedirectToAction("Login");
                
            }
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
