using Microsoft.AspNetCore.Mvc;
using WeCareWebApp.Models;

namespace WeCareWebApp.Controllers
{
    public class ServicesController : Controller
    {
        public IActionResult Index()
        {
 var services = GetServices();
 return View(services);
        }

   public IActionResult Details(int id)
        {
   var service = GetServices().FirstOrDefault(s => s.Id == id);
          if (service == null)
            {
     return NotFound();
 }
            return View(service);
        }

     private List<ServiceModel> GetServices()
        {
   return new List<ServiceModel>
            {
   new ServiceModel
              {
  Id = 1,
         Name = "House Cleaning",
          Description = "Professional house cleaning services to keep your South African home spotless and organized.",
      DetailedDescription = "Our comprehensive house cleaning service includes dusting, vacuuming, mopping, bathroom cleaning, kitchen cleaning, and more. We use eco-friendly products and professional equipment to ensure your South African home is not only clean but also safe for your family. Serving Cape Town, Johannesburg, Durban, Pretoria, and surrounding areas. Prices start from R250 for regular cleaning and R350 for deep cleaning.",
   IconClass = "fa-home",
           Features = new List<string> { "Deep cleaning from R350", "Regular maintenance from R250", "Eco-friendly products", "SAPS cleared staff", "Insured professionals" }
       },
 new ServiceModel
     {
    Id = 2,
  Name = "Laundry and Ironing",
      Description = "Professional laundry and ironing services to keep your clothes fresh in the South African climate.",
        DetailedDescription = "Take the hassle out of laundry day with our comprehensive laundry and ironing services designed for South African conditions. We handle washing, drying, folding, and ironing with care and attention to detail. From everyday clothes to delicate fabrics, we ensure your garments are treated with the utmost care using high-quality detergents suitable for SA water conditions. Prices start from R120 for washing and drying, R8 per item for ironing.",
     IconClass = "fa-tshirt",
     Features = new List<string> { "Washing & drying from R120", "Professional ironing from R8/item", "Delicate fabric care", "Pickup & delivery available", "Load shedding backup plans" }
                },
 new ServiceModel
      {
           Id = 3,
         Name = "Cooking and Meal Preparation",
  Description = "Nutritious meal preparation services featuring traditional South African and international cuisine.",
       DetailedDescription = "Enjoy delicious, home-cooked meals without the time and effort of preparation. Our skilled South African cooks prepare fresh, nutritious meals according to your dietary requirements, preferences, and family size. We specialize in traditional SA dishes like bobotie, boerewors, potjiekos, and curry, as well as international cuisine. We can handle meal planning, grocery shopping at local stores like Pick n Pay and Woolworths, cooking, and kitchen cleanup. Halaal and kosher options available. Prices start from R200 per meal.",
      IconClass = "fa-utensils",
         Features = new List<string> { "Traditional SA dishes from R200", "Custom meal planning", "Halaal & kosher options", "Fresh local ingredients", "Kitchen cleanup included" }
             },
 new ServiceModel
                {
Id = 4,
                    Name = "Childcare",
     Description = "Reliable and nurturing childcare services for busy South African parents.",
      DetailedDescription = "Trusted childcare services providing a safe, nurturing environment for your children. Our experienced South African caregivers engage children in age-appropriate activities, help with homework in English and Afrikaans, prepare meals, and ensure their safety and well-being. All our caregivers have SAPS clearance certificates and understand the diverse cultural needs of South African families. We cater to all age groups from infants to teenagers. Rates start from R150 per hour.",
     IconClass = "fa-child",
  Features = new List<string> { "SAPS cleared caregivers from R150/hour", "Homework help in English & Afrikaans", "Age-appropriate activities", "Cultural sensitivity training", "Emergency protocols" }
       },
     new ServiceModel
   {
    Id = 5,
           Name = "Elderly Care",
         Description = "Compassionate care services for seniors to maintain independence and dignity in their South African homes.",
      DetailedDescription = "Providing compassionate, professional care for elderly family members in the comfort of their own homes across South Africa. Our caregivers assist with daily activities, medication reminders, companionship in all SA languages, light housekeeping, and meal preparation. We focus on maintaining dignity, independence, and quality of life for seniors while respecting cultural and religious needs. All staff are trained in elderly care and have SAPS clearance. Rates start from R180 per hour.",
    IconClass = "fa-heart",
 Features = new List<string> { "Personal care from R180/hour", "Companionship in all SA languages", "Medication management", "Cultural sensitivity", "Transportation to appointments" }
  },
       new ServiceModel
     {
       Id = 6,
        Name = "Animal Care",
         Description = "Professional pet care services for your beloved furry family members across South Africa.",
   DetailedDescription = "Comprehensive pet care services including dog walking, pet sitting, feeding, grooming assistance, and companionship. Our animal lovers ensure your pets receive the attention, exercise, and care they need while you're away. We understand the importance of pets in South African households and treat every animal as if they were our own. We're experienced with local breeds and climate considerations. Rates start from R120 per visit.",
             IconClass = "fa-paw",
            Features = new List<string> { "Dog walking from R120/visit", "Pet sitting overnight available", "Experience with SA breeds", "Feeding & medication", "Emergency vet contact" }
       },
                new ServiceModel
    {
       Id = 7,
    Name = "Household Driving",
       Description = "Safe and reliable transportation services for household errands and appointments across South Africa.",
      DetailedDescription = "Professional driving services for household members who need transportation across South African cities. Our licensed drivers provide safe, reliable transport for errands, medical appointments, shopping trips to malls like Sandton City or Canal Walk, and other daily activities. Perfect for elderly family members, busy parents, or anyone who needs dependable transportation. All drivers have valid SA driving licenses and clean driving records. Rates start from R25 per kilometer.",
  IconClass = "fa-car",
         Features = new List<string> { "Licensed SA drivers from R25/km", "Medical appointment transport", "Shopping mall trips", "Airport transfers available", "Safe & reliable vehicles" }
  },
 new ServiceModel
    {
     Id = 8,
       Name = "Garden and Outdoor Maintenance",
Description = "Professional garden care and outdoor maintenance to keep your South African property beautiful.",
       DetailedDescription = "Complete garden and outdoor maintenance services including lawn care, weeding, pruning, planting, and general garden upkeep designed for South African climate and indigenous plants. Our gardening experts help maintain your outdoor spaces, ensuring your garden remains healthy, beautiful, and well-maintained throughout all SA seasons. We work with local indigenous plants, manage water-wise gardens, and understand load shedding irrigation schedules. Rates start from R300 per session.",
   IconClass = "fa-seedling",
        Features = new List<string> { "Garden maintenance from R300/session", "Indigenous plant expertise", "Water-wise gardening", "Load shedding solutions", "Seasonal cleanup services" }
    },
   new ServiceModel
       {
       Id = 9,
    Name = "House Sitting",
   Description = "Trustworthy house sitting services to keep your South African home secure while you're away.",
 DetailedDescription = "Professional house sitting services providing peace of mind while you travel within SA or internationally. Our reliable house sitters maintain your home's security, care for plants and pets, collect mail, manage load shedding schedules, and ensure everything runs smoothly in your absence. All house sitters are SAPS cleared, fully insured, and background-checked for your security. We understand South African home security needs. Rates start from R400 per day.",
        IconClass = "fa-home-user",
  Features = new List<string> { "SAPS cleared sitters from R400/day", "Load shedding management", "Plant & pet care included", "Home security expertise", "Emergency response protocols" }
   },
    new ServiceModel
     {
  Id = 10,
    Name = "Errands and Grocery Shopping",
     Description = "Convenient errand and grocery shopping services at your favourite South African stores.",
      DetailedDescription = "Let us handle your errands and grocery shopping at popular SA stores so you can focus on what matters most. From grocery shopping at Pick n Pay, Woolworths, Checkers, and Spar with your specific list, to picking up prescriptions from Clicks or Dis-Chem, handling banking at FNB, Standard Bank, or ABSA, or visiting the Post Office. We take care of time-consuming tasks efficiently and reliably across all major SA cities. Rates start from R150 per hour plus shopping costs.",
            IconClass = "fa-shopping-bag",
         Features = new List<string> { "Shopping at Pick n Pay, Woolworths, Checkers", "Prescription pickup from Clicks, Dis-Chem", "Banking errands (FNB, Standard Bank, ABSA)", "Post Office services", "Delivery services available" }
   },
 new ServiceModel
     {
      Id = 11,
        Name = "Deep Cleaning",
        Description = "Thorough deep cleaning services for special occasions or seasonal maintenance in South Africa.",
  DetailedDescription = "Our intensive deep cleaning service goes beyond regular cleaning to tackle hard-to-reach areas, remove built-up grime, and restore your South African home to pristine condition. Perfect for spring cleaning before Heritage Day celebrations, moving in/out, post-renovation cleanup, or preparing for special events like weddings or braais. We use professional equipment and eco-friendly products suitable for SA conditions. Rates start from R350 for standard rooms, R500 for full house deep clean.",
     IconClass = "fa-sparkles",
    Features = new List<string> { "Deep cleaning from R350/room", "Post-renovation cleanup", "Move-in/out ready service", "Pre-event preparation", "Heritage Day spring cleaning" }
                },
   new ServiceModel
   {
       Id = 12,
              Name = "Event Cleaning",
 Description = "Professional cleaning services for events, parties, and special occasions across South Africa.",
             DetailedDescription = "Comprehensive event cleaning services for before, during, and after your special occasions including braais, Heritage Day celebrations, weddings, birthday parties, and corporate events. From pre-event preparation to post-party cleanup, we handle all aspects of event cleaning so you can focus on enjoying your celebration with family and friends. We understand SA entertaining culture and can accommodate traditional celebrations. Rates start from R500 for small gatherings, R1200 for large events.",
        IconClass = "fa-calendar-check",
         Features = new List<string> { "Event cleanup from R500", "Braai and Heritage Day events", "Wedding and party cleanup", "Corporate event services", "Traditional celebration support" }
      }
            };
   }
    }
}