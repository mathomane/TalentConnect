using System.Collections.ObjectModel;
using WeCare.CoreLib.Models;

namespace WeCareMauiApp.ViewModels
{
    public class ServiceDetailsViewModel : BaseViewModel
    {
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public ObservableCollection<string> Services { get; set; } = new();

        public ServiceDetailsViewModel()
        {
        }

        public void Initialize(string category)
        {
            NewMethod(category);
        }

        private void NewMethod(string category)
        {
            // map category to details
            switch (category)
            {
                case "Household Care & Cleaning":
                    CategoryName = "Household Care & Cleaning";
                    Description = "Common household cleaning and organization services.";
                    Services = new ObservableCollection<string>
                    {
                        "General House Cleaning",
                        "Deep Cleaning",
                        "Laundry & Ironing",
                        "Window Cleaning",
                        "Housekeeping & Organization"
                    };
                    break;
                case "Cooking & Food Assistance":
                    CategoryName = "Cooking & Food Assistance";
                    Description = "Meals and food-related services.";
                    Services = new ObservableCollection<string>
                    {
                        "Daily Cooking",
                        "Meal Preparation",
                        "Private Chef Services",
                        "Kitchen Cleaning",
                        "Grocery Shopping"
                    };
                    break;
                case "Child & Family Care":
                    CategoryName = "Child & Family Care";
                    Description = "Childcare and family support services.";
                    Services = new ObservableCollection<string>
                    {
                        "Babysitting",
                        "Nanny Services",
                        "Au Pair Assistance",
                        "Homework / Tutoring Support",
                        "Child Companion"
                    };
                    break;
                case "Elderly & Health Support":
                    CategoryName = "Elderly & Health Support";
                    Description = "Care and support for elderly and health-related needs.";
                    Services = new ObservableCollection<string>
                    {
                        "Elderly Caregiving",
                        "Home Nursing Assistance",
                        "Medication Support",
                        "Companionship Services",
                        "Mobility Assistance"
                    };
                    break;
                case "Pet & Animal Care":
                //case "Pet & Animal Care":
                    CategoryName = "Pet & Animal Care";
                    Description = "Pet and animal care services.";
                    Services = new ObservableCollection<string>
                    {
                        "Pet Sitting",
                        "Dog Walking",
                        "Pet Feeding",
                        "Pet Grooming",
                        "Pet Area Cleaning"
                    };
                    break;
                case "Garden & Outdoor Maintenance":
                    CategoryName = "Garden & Outdoor Maintenance";
                    Description = "Outdoor and garden maintenance services.";
                    Services = new ObservableCollection<string>
                    {
                        "Gardening",
                        "Lawn Care",
                        "Landscaping Support",
                        "Pool Care",
                        "Yard Sweeping"
                    };
                    break;
                case "Domestic & Household Driving":
                    CategoryName = "Domestic & Household Driving";
                    Description = "Driving and chauffeur services for household needs.";
                    Services = new ObservableCollection<string>
                    {
                        "Private Household Driver",
                        "Chauffeur Services",
                        "Errand / Delivery Driver",
                        "School Pick-up & Drop-off Driver"
                    };
                    break;
                default:
                    CategoryName = category;
                    Description = string.Empty;
                    Services = new ObservableCollection<string>();
                    break;
            }
        }
    }
}