using Friday.Data;
using Friday.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Friday.Controllers
{
    public class HomeController : Controller
    {
        private readonly MyDbcontext _dbContext;
        public HomeController(MyDbcontext dbContext)
        {
            _dbContext=dbContext;
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(User mm)
        {
            if (!ModelState.IsValid)
            {
                return View(mm);
            }                    
            var check = _dbContext.Users.FirstOrDefault(u => u.Name==mm.Name&&u.Password==mm.Password);
            if (check!=null)
            {
              return  RedirectToAction("SuccessLogin");
            }
           else

               return View("Choose");
        
        }
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Register(User mm)
        {
            if(!ModelState.IsValid)
            {
                return View(mm);
            }
            _dbContext.Add(mm);
            _dbContext.SaveChanges();
            return View("Login");
        }
    }
}
