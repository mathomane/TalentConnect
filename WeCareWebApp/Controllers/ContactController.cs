using Microsoft.AspNetCore.Mvc;

namespace WeCareWebApp.Controllers
{
    public class ContactController : Controller
    {
      public IActionResult Index()
        {
            return View();
  }

        [HttpPost]
        public IActionResult Index(string name, string email, string phone, string city, string service, string message)
  {
         // In a real application, you would save this to a database or send an email
     ViewBag.SuccessMessage = "Thank you for your message! A WeCare representative will contact you within 24 hours during business days (Monday-Friday, 8AM-5PM SAST).";
  return View();
      }
    }
}