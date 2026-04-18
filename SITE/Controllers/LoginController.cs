using Microsoft.AspNetCore.Mvc;
using SITE.Models;

namespace SITE.Controllers
{
    public class LoginController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View(new LoginModel());
        }
        [HttpPost]
        public IActionResult Login(LoginModel obj)
        {

            if (ModelState.IsValid)
            {
                var user = RegistrationController.registeredUser;
                //validation
                if (user != null && user.Email == obj.Email && user.Password == obj.Password)
                {
                    HttpContext.Session.SetString("Name", user.Name);
                    HttpContext.Session.SetString("Email", obj.Email);
                    return RedirectToAction("Dashboard");
                }
                ViewBag.Message = "Invalid email or password";
            }

            return View(obj);
        }

     
    
      public IActionResult Dashboard()
        {
            string name = HttpContext.Session.GetString("Name");
            string email = HttpContext.Session.GetString("Email");

            if (name == null || email == null)
            {
                return RedirectToAction("Login");
            }

            DashboardModel obj = new DashboardModel
            {
                Name = name,
                Email = email
            };

            return View(obj);
        }
    }

}


