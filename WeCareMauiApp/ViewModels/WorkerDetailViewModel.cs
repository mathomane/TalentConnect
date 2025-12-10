using CommunityToolkit.Mvvm.Input;
using System.Windows.Input;
using WeCare.CoreLib.Models;

namespace WeCareMauiApp.ViewModels
{
    [QueryProperty(nameof(WorkerId), "workerId")]
    public class WorkerDetailViewModel : BaseViewModel
    {
        private Worker? worker;
        private int workerId;

        public WorkerDetailViewModel()
        {
            Title = "Worker Details";
            LoadWorkerCommand = new AsyncRelayCommand(OnLoadWorker);
            ContactWorkerCommand = new AsyncRelayCommand(OnContactWorker);
            HireWorkerCommand = new AsyncRelayCommand(OnHireWorker);
            BackCommand = new AsyncRelayCommand(OnBack);
        }

        public Worker? Worker
        {
            get => worker;
            set => SetProperty(ref worker, value);
        }

        public int WorkerId
        {
            get => workerId;
            set
            {
                SetProperty(ref workerId, value);
                _ = Task.Run(async () => await OnLoadWorker());
            }
        }

        public ICommand LoadWorkerCommand { get; }
        public ICommand ContactWorkerCommand { get; }
        public ICommand HireWorkerCommand { get; }
        public ICommand BackCommand { get; }

        private async Task OnLoadWorker()
        {
            if (IsBusy) return;

            IsBusy = true;
            try
            {
                // TODO: Replace with actual API call
                // For now, using sample data
                Worker = GetSampleWorker(WorkerId);
                Title = $"{Worker?.FirstName} {Worker?.LastName}";
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Unable to load worker: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task OnContactWorker()
        {
            if (Worker == null) return;

            string action = await Shell.Current.DisplayActionSheet(
                "Contact Worker",
                "Cancel",
                null,
                $"Call {Worker.PhoneNumber}",
                "Send Message");

            switch (action)
            {
                case var call when call?.StartsWith("Call") == true:
                    // TODO: Implement phone call
                    await Shell.Current.DisplayAlert("Call", $"Calling {Worker.PhoneNumber}", "OK");
                    break;
                case "Send Message":
                    // TODO: Implement messaging
                    await Shell.Current.DisplayAlert("Message", "Open messaging interface", "OK");
                    break;
            }
        }

        private async Task OnHireWorker()
        {
            if (Worker == null) return;

            // TODO: Navigate to hiring/booking page
            await Shell.Current.DisplayAlert("Hire Worker", "Navigate to hiring interface", "OK");
        }

        private async Task OnBack()
        {
            try
            {
                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Unable to navigate back: {ex.Message}", "OK");
            }
        }

        private Worker? GetSampleWorker(int id)
        {
            var workers = new List<Worker>
            {
                new Worker
                {
                    WorkerId = 1,
                    FirstName = "Thabo",
                    LastName = "Maseko",
                    PhoneNumber = "+27 81 234 5678",
                    Bio = "Ervare loodgieter met 10 jaar ondervinding in residensiële en kommersiële loodgieterswerk. Gespesialiseer in geyser herstelwerk, pypwerkstukke, en sanitêre installasies. Beskikbaar vir noodgevalle en weekends.",
                    Address = "Johannesburg, Gauteng",
                    Skills = "Plumbing, Pipe Repair, Geyser Installation, Bathroom Renovations, COC Certificates",
                    IsVerified = true,
                    CreatedAt = DateTime.Now.AddDays(-60)
                },
                new Worker
                {
                    WorkerId = 2,
                    FirstName = "Naledi",
                    LastName = "Molefe",
                    PhoneNumber = "+27 82 345 6789",
                    Bio = "Licensed electrician with City of Cape Town approval, specializing in home electrical systems, solar installations, and compliance certificates. 8 years experience with residential and commercial electrical work.",
                    Address = "Cape Town, Western Cape",
                    Skills = "Electrical Work, Wiring, Solar Systems, Compliance Certificates, Smart Home Setup",
                    IsVerified = true,
                    CreatedAt = DateTime.Now.AddDays(-45)
                },
                new Worker
                {
                    WorkerId = 3,
                    FirstName = "Sipho",
                    LastName = "Ngcobo",
                    PhoneNumber = "+27 83 456 7890",
                    Bio = "Master carpenter with 15 years experience in custom woodwork, built-in cupboards, and home renovations. Specializes in Balau decking, custom kitchen cupboards, and outdoor entertainment areas.",
                    Address = "Durban, KwaZulu-Natal",
                    Skills = "Carpentry, Woodworking, Built-in Cupboards, Deck Building, Kitchen Renovations",
                    IsVerified = true,
                    CreatedAt = DateTime.Now.AddDays(-30)
                },
                new Worker
                {
                    WorkerId = 4,
                    FirstName = "Nomsa",
                    LastName = "Dlamini",
                    PhoneNumber = "+27 84 567 8901",
                    Bio = "Professional painter with expertise in interior and exterior painting, waterproofing, and damp proofing. Experienced with all paint brands available in South Africa and specializes in color matching.",
                    Address = "Pretoria, Gauteng",
                    Skills = "Interior Painting, Exterior Painting, Waterproofing, Damp Proofing, Color Consultation",
                    IsVerified = true,
                    CreatedAt = DateTime.Now.AddDays(-25)
                },
                new Worker
                {
                    WorkerId = 5,
                    FirstName = "Mandla",
                    LastName = "Mthembu",
                    PhoneNumber = "+27 85 678 9012",
                    Bio = "Certified landscaper specializing in indigenous garden design, irrigation systems, and lawn maintenance. Expert in creating water-wise gardens perfect for South African climate conditions.",
                    Address = "Bloemfontein, Free State",
                    Skills = "Landscaping, Indigenous Gardens, Irrigation Systems, Tree Felling, Water-wise Gardens",
                    IsVerified = true,
                    CreatedAt = DateTime.Now.AddDays(-20)
                },
                new Worker
                {
                    WorkerId = 6,
                    FirstName = "Zanele",
                    LastName = "Khumalo",
                    PhoneNumber = "+27 86 789 0123",
                    Bio = "Professional home cleaner with 6 years experience using eco-friendly cleaning solutions. Specializes in deep cleaning, move-in/out cleaning, and post-construction cleanup.",
                    Address = "Port Elizabeth, Eastern Cape",
                    Skills = "Deep Cleaning, Domestic Cleaning, Move-in/Move-out Cleaning, Office Cleaning",
                    IsVerified = true,
                    CreatedAt = DateTime.Now.AddDays(-15)
                },
                new Worker
                {
                    WorkerId = 7,
                    FirstName = "Dumisani",
                    LastName = "Sithole",
                    PhoneNumber = "+27 87 890 1234",
                    Bio = "HVAC technician with 12 years experience in air conditioning, ventilation, and heating systems. Certified to work on all major AC brands sold in South Africa.",
                    Address = "Polokwane, Limpopo",
                    Skills = "Air Conditioning Repair, Ventilation, Heating Systems, Refrigeration, HVAC Installation",
                    IsVerified = true,
                    CreatedAt = DateTime.Now.AddDays(-12)
                },
                new Worker
                {
                    WorkerId = 8,
                    FirstName = "Precious",
                    LastName = "Nkomo",
                    PhoneNumber = "+27 88 901 2345",
                    Bio = "Multi-skilled handywoman experienced in various home repairs, tiling, and maintenance tasks. Available for both emergency repairs and scheduled maintenance work.",
                    Address = "Nelspruit, Mpumalanga",
                    Skills = "General Repairs, Tiling, Door/Window Repair, Minor Plumbing, Painting Touch-ups",
                    IsVerified = true,
                    CreatedAt = DateTime.Now.AddDays(-10)
                },
                new Worker
                {
                    WorkerId = 9,
                    FirstName = "Blessing",
                    LastName = "Mahlangu",
                    PhoneNumber = "+27 89 012 3456",
                    Bio = "Experienced roofer specializing in roof repairs, IBR sheeting, and gutter installations. Works with both residential and commercial properties throughout North West Province.",
                    Address = "Rustenburg, North West",
                    Skills = "Roofing, IBR Sheeting, Roof Repair, Gutter Installation, Roof Maintenance",
                    IsVerified = false,
                    CreatedAt = DateTime.Now.AddDays(-8)
                },
                new Worker
                {
                    WorkerId = 10,
                    FirstName = "Lerato",
                    LastName = "Mokoena",
                    PhoneNumber = "+27 90 123 4567",
                    Bio = "Professional organizer helping clients declutter and organize their homes efficiently. Specializes in wardrobe organization, storage solutions, and space optimization.",
                    Address = "Kimberley, Northern Cape",
                    Skills = "Home Organization, Decluttering, Space Planning, Storage Solutions, Wardrobe Organization",
                    IsVerified = true,
                    CreatedAt = DateTime.Now.AddDays(-5)
                }
            };

            return workers.FirstOrDefault(w => w.WorkerId == id);
        }
    }
}
