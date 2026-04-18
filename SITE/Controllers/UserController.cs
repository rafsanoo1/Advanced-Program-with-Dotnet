using Microsoft.AspNetCore.Mvc;
using SITE.EF;

namespace SITE.Controllers
{
    public class UserController : Controller
    {
        private readonly SitedbContext _context;
        public UserController(SitedbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var users = _context.Users.ToList();
            return View(users);
        }
    }

}
