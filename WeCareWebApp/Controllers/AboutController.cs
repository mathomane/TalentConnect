using Microsoft.AspNetCore.Mvc;

namespace WeCareWebApp.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult Index()
  {
   return View();
        }

        public IActionResult Mission()
        {
  return View();
     }

        public IActionResult Team()
        {
      return View();
        }
    }
}