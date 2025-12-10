using Microsoft.Maui.Controls;

namespace WeCareMauiApp.Views;

public partial class TutorialOverlay : ContentView
{
    private int _currentStep = 0;
    private List<TutorialStep> _steps;
    private string _userFirstName = string.Empty;

    public TutorialOverlay()
    {
        InitializeComponent();
        
        // Get user first name from preferences or cache
        _userFirstName = GetUserFirstName();
        
        InitializeTutorialSteps();
    }

    private string GetUserFirstName()
    {
        try
        {
            // Try to get from preferences first
            var userName = Preferences.Get("Customer_Name", "");
            if (string.IsNullOrEmpty(userName))
            {
                userName = Preferences.Get("Worker_Name", "");
            }
            
            if (!string.IsNullOrEmpty(userName))
            {
                // Extract first name
                var parts = userName.Split(' ');
                return parts.Length > 0 ? parts[0] : "there";
            }
            
            return "there"; // Default fallback
        }
        catch
        {
            return "there";
        }
    }



    private void InitializeTutorialSteps()
    {
        // Get user role to customize tutorial
        string userRole = Preferences.Get("UserRole", "Worker");
        
        if (userRole == "Customer")
        {
            _steps = new List<TutorialStep>
            {
                new TutorialStep
                {
                    Title = $"Welcome to WeCare {_userFirstName}!",
                    Message = "Let's explore the app's features. We'll show you what each icon does!",
                    PageToNavigate = null
                },
                new TutorialStep
                {
                    Title = "Search Icon",
                    Message = "Located at the top of your home page",
                    PageToNavigate = "//Home",
                    IconToShow = "search.svg",
                    IconName = "Search",
                    IconDescription = "Use this to find caregivers by name, service type, or location. Quick and easy way to discover workers!"
                },
                new TutorialStep
                {
                    Title = "Profile Icon",
                    Message = "This shows your account avatar",
                    PageToNavigate = "//Home",
                    IconToShow = "person.svg",
                    IconName = "Profile Avatar",
                    IconDescription = "Tap this circular icon at the top-right to quickly access your profile settings and account details."
                },
                new TutorialStep
                {
                    Title = "Service Categories",
                    Message = "Featured service cards on your homepage",
                    PageToNavigate = "//Home",
                    IconToShow = "cleaning.png",
                    IconName = "Service Cards",
                    IconDescription = "Each colorful card represents a service category. Tap any card to see workers offering that service!"
                },
                new TutorialStep
                {
                    Title = "Post Job Tab",
                    Message = "Create a new job posting",
                    PageToNavigate = "//Home",
                    IconToShow = "plus_circle.png",
                    IconName = "Post Job",
                    IconDescription = "Tap this plus icon in the bottom tab bar to create a new job posting. Workers will see it and can apply!",
                },
                new TutorialStep
                {
                    Title = "Bookings Tab",
                    Message = "View all your scheduled services",
                    PageToNavigate = "//Home",
                    IconToShow = "clipboard2.png",
                    IconName = "Bookings",
                    IconDescription = "See all your active bookings, scheduled services, and booking history. Track everything in one place!",
                },
                new TutorialStep
                {
                    Title = "Notifications Bell",
                    Message = "Stay updated with important alerts",
                    PageToNavigate = "//Home",
                    IconToShow = "bell.png",
                    IconName = "Notifications",
                    IconDescription = "Tap the bell icon to see messages from workers, booking confirmations, and important updates!",
                },
                new TutorialStep
                {
                    Title = "Profile Tab",
                    Message = "Manage your account",
                    PageToNavigate = "//Home",
                    IconToShow = "person.png",
                    IconName = "Profile",
                    IconDescription = "Access your profile settings, view your activity, and manage account preferences from here.",
                },
                new TutorialStep
                {
                    Title = "Home Icon",
                    Message = "Return to your dashboard",
                    PageToNavigate = "//Home",
                    IconToShow = "house_door.png",
                    IconName = "Home",
                    IconDescription = "Tap this house icon anytime to return to your main dashboard with featured services and nearby workers."
                },
                new TutorialStep
                {
                    Title = "You're All Set!",
                    Message = "Now you know what each icon does! Start exploring and post your first job.",
                    PageToNavigate = "//Home"
                }
            };
        }
        else // Worker
        {
            _steps = new List<TutorialStep>
            {
                new TutorialStep
                {
                    Title = $"Welcome Worker {_userFirstName}!",
                    Message = "Let's explore the tools that help you find work. We'll show you what each icon does!",
                    PageToNavigate = null
                },
                new TutorialStep
                {
                    Title = "Search Icon ??",
                    Message = "Find job opportunities quickly",
                    PageToNavigate = "//Home",
                    IconToShow = "search.svg",
                    IconName = "Search Jobs",
                    IconDescription = "Use this to search for jobs by type, location, or customer. Find the perfect opportunity fast!"
                },
                new TutorialStep
                {
                    Title = "Service Categories",
                    Message = "Services you can offer",
                    PageToNavigate = "//Home",
                    IconToShow = "cleaning.png",
                    IconName = "Service Types",
                    IconDescription = "Each card shows a service type. These are the categories where you can find work. Choose your specialties!"      
                },
                new TutorialStep
                {
                    Title = "Find Jobs Tab",
                    Message = "Browse available opportunities",
                    PageToNavigate = "//Home",
                    IconToShow = "briefcase.svg",
                    IconName = "Find Jobs",
                    IconDescription = "Tap this briefcase icon to see all available jobs. Browse, filter, and apply to opportunities that match your skills!",
                },
                new TutorialStep
                {
                    Title = "Activity Tab",
                    Message = "Track your applications and earnings",
                    PageToNavigate = "//Home",
                    IconToShow = "clipboard2.png",
                    IconName = "Activity",
                    IconDescription = "See your job applications, active assignments, completed work, and track your earnings all in one place!",
                },
                new TutorialStep
                {
                    Title = "Notifications Bell",
                    Message = "Don't miss job offers!",
                    PageToNavigate = "//Home",
                    IconToShow = "bell.png",
                    IconName = "Notifications",
                    IconDescription = "Get instant alerts for job offers, customer messages, booking confirmations, and payment notifications!",
                },
                new TutorialStep
                {
                    Title = "Profile Tab",
                    Message = "Build your professional profile",
                    PageToNavigate = "//Home",
                    IconToShow = "person.png",
                    IconName = "Profile",
                    IconDescription = "Manage your profile, add skills, upload portfolio photos, and collect reviews. A great profile gets more jobs!",
                },
                new TutorialStep
                {
                    Title = "Add Photo Button",
                    Message = "Showcase your work with photos",
                  
                    IconToShow = "plus_circle.png",
                    IconName = "+ Add Photo",
                    IconDescription = "Upload before/after photos of your work. Workers with portfolios get 3x more bookings! Scroll down to find it.",
                },
                new TutorialStep
                {
                    Title = "Verification Badge",
                    Message = "Build trust with customers",
                    
                    IconToShow = "verifycolor.png",
                    IconName = "Verified Badge",
                    IconDescription = "This blue checkmark shows you're verified. Verified workers get 50% more job requests and higher trust!",
                   
                },
                new TutorialStep
                {
                    Title = "Home Icon",
                    Message = "Your quick access to opportunities",
                    PageToNavigate = "//Home",
                    IconToShow = "house_door.png",
                    IconName = "Home",
                    IconDescription = "Return to your dashboard to see new job postings, available work, and service opportunities."
                },
                new TutorialStep
                {
                    Title = "You're Ready!",
                    Message = "Now you know all the important icons! Start browsing jobs and building your profile.",
                    PageToNavigate = "//Home"
                }
            };
        }

        CreateStepIndicators();
    }

    private void CreateStepIndicators()
    {
        StepIndicator.Children.Clear();
        for (int i = 0; i < _steps.Count; i++)
        {
            var dot = new BoxView
            {
                WidthRequest = 8,
                HeightRequest = 8,
                CornerRadius = 4,
                Color = i == 0 ? Color.FromArgb("#4A90A4") : Color.FromArgb("#CCCCCC")
            };
            StepIndicator.Children.Add(dot);
        }
    }

    public async Task ShowTutorial()
    {
        // Check if user has seen the tutorial before
        if (Preferences.Get("HasSeenAppTutorial", false))
        {
            return;
        }

        _currentStep = 0;
        await UpdateTutorialContent();
        OverlayGrid.IsVisible = true;
        await OverlayGrid.FadeTo(1, 300);
    }

    private async Task UpdateTutorialContent()
    {
        if (_currentStep < 0 || _currentStep >= _steps.Count)
            return;

        var step = _steps[_currentStep];
        TutorialTitle.Text = step.Title;
        TutorialMessage.Text = step.Message;

        // Show icon explanation if available
        if (!string.IsNullOrEmpty(step.IconToShow))
        {
            IconExplanationFrame.IsVisible = true;
            IconPreview.Source = step.IconToShow;
            IconName.Text = step.IconName;
            IconDescription.Text = step.IconDescription;
        }
        else
        {
            IconExplanationFrame.IsVisible = false;
        }

        // Hide interactive elements (removed - not working)
        InteractiveTaskFrame.IsVisible = false;
        Spotlight.IsVisible = false;
        NextButton.IsEnabled = true;
        NextButton.Opacity = 1.0;

        // Navigate to the appropriate page if specified
        if (!string.IsNullOrEmpty(step.PageToNavigate))
        {
            try
            {
                await Shell.Current.GoToAsync(step.PageToNavigate);
                await Task.Delay(500);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Navigation error: {ex.Message}");
            }
        }

        // Update step indicators
        for (int i = 0; i < StepIndicator.Children.Count; i++)
        {
            if (StepIndicator.Children[i] is BoxView dot)
            {
                dot.Color = i == _currentStep ? Color.FromArgb("#4A90A4") : Color.FromArgb("#CCCCCC");
            }
        }

        // Update button visibility and text
        PreviousButton.IsVisible = _currentStep > 0;
        
        if (_currentStep == _steps.Count - 1)
        {
            NextButton.Text = "Get Started";
            SkipButton.IsVisible = false;
        }
        else
        {
            NextButton.Text = step.RequiresInteraction ? "Continue" : "Next";
            SkipButton.IsVisible = true;
        }
    }

    private async void OnNextClicked(object sender, EventArgs e)
    {
        if (_currentStep < _steps.Count - 1)
        {
            _currentStep++;
            await UpdateTutorialContent();
        }
        else
        {
            await CloseTutorial();
        }
    }

    private async void OnPreviousClicked(object sender, EventArgs e)
    {
        if (_currentStep > 0)
        {
            _currentStep--;
            await UpdateTutorialContent();
        }
    }

    private async void OnSkipClicked(object sender, EventArgs e)
    {
        bool confirm = await Application.Current.MainPage.DisplayAlert(
            "Skip Tutorial",
            "Are you sure you want to skip? You can replay this anytime from your profile.",
            "Skip",
            "Continue");

        if (confirm)
        {
            await CloseTutorial();
        }
    }

    private async void OnCloseClicked(object sender, EventArgs e)
    {
        bool confirm = await Application.Current.MainPage.DisplayAlert(
            "Close Tutorial",
            "Are you sure you want to close the tutorial? You can replay it anytime from your profile.",
            "Close",
            "Cancel");

        if (confirm)
        {
            await CloseTutorial();
        }
    }

    private async Task CloseTutorial()
    {
        Spotlight.HideSpotlight();
        Spotlight.IsVisible = false;
        
        await OverlayGrid.FadeTo(0, 300);
        OverlayGrid.IsVisible = false;
        
        await Shell.Current.GoToAsync("//Home");
        
        Preferences.Set("HasSeenAppTutorial", true);
    }

    public void ResetTutorial()
    {
        Preferences.Remove("HasSeenAppTutorial");
        InitializeTutorialSteps();
    }
}

public class TutorialStep
{
    public string Title { get; set; }
    public string Message { get; set; }
    public string? PageToNavigate { get; set; }
    public bool RequiresInteraction { get; set; }
    public string? IconToShow { get; set; }
    public string? IconName { get; set; }
    public string? IconDescription { get; set; }
}
