using Microsoft.AspNetCore.Mvc;
using SITE.Models;

namespace SITE.Controllers
{
    public class RegistrationController : Controller
    {
        public static RegistrationModel registeredUser;
        [HttpGet]
        public IActionResult Registration()
        {
            return View(new RegistrationModel());
        }
        [HttpPost]
        public IActionResult Registration(Models.RegistrationModel obj)
        {
            if (ModelState.IsValid)
            {
                registeredUser = obj;
                return RedirectToAction("Login","Login");
            }
            return View(obj);
        }
    }
}
