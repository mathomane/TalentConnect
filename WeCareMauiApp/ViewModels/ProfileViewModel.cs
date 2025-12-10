using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using WeCareMauiApp.Intefaces;
using WeCareMauiApp.Services;
using WeCare.CoreLib.Models;
using WeCare.CoreLib.Models.DTOs;

namespace WeCareMauiApp.ViewModels
{
    public class ProfileViewModel : BaseViewModel
    {
        private readonly IDataCacheService _dataCacheService;
        private readonly IReviewApiService _reviewApiService;
   private readonly IBookingApiService _bookingApiService;
     private readonly ICommentApiService _commentApiService;
      private readonly ICustomerService _customerService;
        private readonly IWorkerService _workerService;
     private readonly TestDataService _testDataService;
        private string _userRole;
        private string _userName;
        private string _userEmail;
        private string _userPhone;
        private string _userLocation;
        private string _userBio;
        private string _userSkills;
        private bool _isVerified;
        private double _rating;
        private int _totalServices;
        private bool _isEditing;
        private ObservableCollection<string> _portfolioImages;
        private ObservableCollection<PortfolioImageViewModel> _portfolioImageViewModels;
        private ObservableCollection<Review> _userReviews;
        private ObservableCollection<Booking> _userBookings;
        private byte[] _profileImageData;
        private ImageSource _profileImageSource;
  private ObservableCollection<ReviewCommentDTO> _reviewComments;

        public ProfileViewModel(IDataCacheService dataCacheService, IReviewApiService reviewApiService, IBookingApiService bookingApiService, ICustomerService customerService, IWorkerService workerService, ICommentApiService commentApiService)
   {
    _dataCacheService = dataCacheService;
        _reviewApiService = reviewApiService;
    _bookingApiService = bookingApiService;
         _commentApiService = commentApiService;
        _customerService = customerService;
        _workerService = workerService;
     _testDataService = new TestDataService();
   Title = "Profile";
 _portfolioImages = new ObservableCollection<string>();
_userReviews = new ObservableCollection<Review>();
   _userBookings = new ObservableCollection<Booking>();
 _reviewComments = new ObservableCollection<ReviewCommentDTO>();
  
    EditProfileCommand = new AsyncRelayCommand(OnEditProfile);
    SaveProfileCommand = new AsyncRelayCommand(OnSaveProfile);
     CancelEditCommand = new AsyncRelayCommand(OnCancelEdit);
  LogoutCommand = new AsyncRelayCommand(OnLogout);
    ShareProfileCommand = new AsyncRelayCommand(OnShareProfile);
 UploadPortfolioImageCommand = new AsyncRelayCommand(OnUploadPortfolioImage);
   DeletePortfolioImageCommand = new AsyncRelayCommand<string>(OnDeletePortfolioImage);
     RefreshDataCommand = new AsyncRelayCommand(OnRefreshData);
    SettingsCommand = new AsyncRelayCommand(OnSettings);
    UploadProfilePictureCommand = new AsyncRelayCommand(OnUploadProfilePicture);
 
 LoadUserProfile();
     LoadPortfolioImages();
     
     // Load data asynchronously
     _ = Task.Run(async () =>
  {
        await LoadUserReviewsAsync();
        await LoadUserBookingsAsync();
   await LoadReviewCommentsAsync();
        });
   }

        // Properties
        public string UserRole
        {
            get => _userRole;
            set => SetProperty(ref _userRole, value);
        }

        public bool IsCustomer => UserRole == "Customer";
        public bool IsWorker => UserRole == "Worker";

        public string UserName
        {
            get => _userName;
            set => SetProperty(ref _userName, value);
        }

        public string UserEmail
        {
            get => _userEmail;
            set => SetProperty(ref _userEmail, value);
        }

        public string UserPhone
        {
            get => _userPhone;
            set => SetProperty(ref _userPhone, value);
        }

        public string UserAddress
        {
   get => _userLocation;
set => SetProperty(ref _userLocation, value);
        }

        public string UserBio
        {
            get => _userBio;
            set => SetProperty(ref _userBio, value);
        }

        public string UserSkills
        {
            get => _userSkills;
            set => SetProperty(ref _userSkills, value);
        }

        public bool IsVerified
        {
            get => _isVerified;
            set => SetProperty(ref _isVerified, value);
        }

        public double Rating
        {
            get => _rating;
            set => SetProperty(ref _rating, value);
        }

        public int TotalServices
        {
            get => _totalServices;
            set => SetProperty(ref _totalServices, value);
        }

        public bool IsEditing
        {
            get => _isEditing;
            set => SetProperty(ref _isEditing, value);
        }

        public bool IsNotEditing => !IsEditing;

        public ObservableCollection<string> PortfolioImages
        {
            get => _portfolioImages;
            set => SetProperty(ref _portfolioImages, value);
        }

        public bool HasPortfolioImages => PortfolioImageViewModels?.Count > 0;

        public ObservableCollection<PortfolioImageViewModel> PortfolioImageViewModels
        {
            get => _portfolioImageViewModels;
            set => SetProperty(ref _portfolioImageViewModels, value);
        }

        public ObservableCollection<Review> UserReviews
        {
            get => _userReviews;
            set => SetProperty(ref _userReviews, value);
        }

        public ObservableCollection<Booking> UserBookings
        {
            get => _userBookings;
            set => SetProperty(ref _userBookings, value);
        }

        public ObservableCollection<ReviewCommentDTO> ReviewComments
 {
      get => _reviewComments;
   set => SetProperty(ref _reviewComments, value);
   }

   public bool HasReviewComments => ReviewComments?.Count > 0;

        public bool HasReviews => UserReviews?.Count > 0;
        public bool HasBookings => UserBookings?.Count > 0;

        public byte[] ProfileImageData
        {
            get => _profileImageData;
            set => SetProperty(ref _profileImageData, value);
        }

        public ImageSource ProfileImageSource
        {
            get => _profileImageSource;
            set => SetProperty(ref _profileImageSource, value);
        }

        // Commands
        public ICommand EditProfileCommand { get; }
        public ICommand SaveProfileCommand { get; }
        public ICommand CancelEditCommand { get; }
        public ICommand LogoutCommand { get; }
        public ICommand ShareProfileCommand { get; }
        public ICommand BurgerMenuCommand { get; }
        public ICommand UploadPortfolioImageCommand { get; }
        public ICommand DeletePortfolioImageCommand { get; }
        public ICommand RefreshDataCommand { get; }
        public ICommand SettingsCommand { get; }
        public ICommand UploadProfilePictureCommand { get; }

        private void LoadUserProfile()
        {
            _dataCacheService.EnsureTestDataExists();

            var userRole = _dataCacheService.GetCurrentUserRole();
            var (user, profile) = _dataCacheService.GetCurrentUserProfile();

            System.Diagnostics.Debug.WriteLine($"LoadUserProfile - UserRole: {userRole}, User: {user?.Email}, Profile: {profile?.GetType().Name}");

            if (userRole.HasValue)
            {
                UserRole = userRole.Value.ToString();
            }
            else
            {
                UserRole = Preferences.Get("UserRole", "Customer");
                System.Diagnostics.Debug.WriteLine($"Using fallback UserRole: {UserRole}");
            }

     // Load profile data from cached entities
       if (profile is Customer customer)
     {
  UserName = $"{customer.FirstName} {customer.LastName}";
 UserEmail = user?.Email ?? "";
  UserPhone = customer.PhoneNumber;
 UserAddress = customer.Address ?? "";
 // Remove default bio for customers
            UserBio = "";
            IsVerified = user?.IsVerified ?? false;
        // Remove default rating and total services for customers
            Rating = 0;
   TotalServices = 0;
          ProfileImageData = customer.ImageData;
 LoadProfileImage();
      
        System.Diagnostics.Debug.WriteLine($"Loaded Customer: {UserName}, Email: {UserEmail}, Phone: {UserPhone}");
     }
   else if (profile is Worker worker)
   {
     UserName = $"{worker.FirstName} {worker.LastName}";
   UserEmail = user?.Email ?? "";
         UserPhone = worker.PhoneNumber;
   UserAddress = worker.Address ?? "";
   UserBio = worker.Bio;
   UserSkills = worker.Skills;
     IsVerified = worker.IsVerified;
     Rating = 4.8; // Default rating for workers
        TotalServices = 127; // Default total services for workers
 ProfileImageData = worker.ImageData;
 LoadProfileImage();
 
   System.Diagnostics.Debug.WriteLine($"Loaded Worker: {UserName}, Email: {UserEmail}, Phone: {UserPhone}, Skills: {UserSkills}");
   }
   else
  {
   System.Diagnostics.Debug.WriteLine("No cached profile found, using fallback data");
   // No profile cached, use fallback data
 UserName = Preferences.Get($"{UserRole}_Name", IsCustomer ? "Martha Van Wyk" : "Pinky Nxumalo");
    UserEmail = Preferences.Get($"{UserRole}_Email", IsCustomer ? "vanwykmartha@gmail.com" : "pinkynxumalo@gmail.com");
  UserPhone = Preferences.Get($"{UserRole}_Phone", "+27 69 890 3460");
        UserAddress = Preferences.Get($"{UserRole}_Address", "Cape Town, CPT");

                if (IsWorker)
                {
                    UserBio = Preferences.Get("Worker_Bio", "Experienced caregiver with a passion for helping others maintain their independence and quality of life.");
                    UserSkills = Preferences.Get("Worker_Skills", "Personal Care, Medical Assistance, Companionship");
                    IsVerified = Preferences.Get("Worker_Verified", true);
                    Rating = Preferences.Get("Worker_Rating", 4.8);
                    TotalServices = Preferences.Get("Worker_TotalServices", 127);
                }
                else
                {
                    UserBio = "";
                    Rating = 0;
                    TotalServices = 0;
                }
            }
        }

        private void LoadProfileImage()
        {
            if (ProfileImageData != null && ProfileImageData.Length > 0)
            {
                try
                {
                    ProfileImageSource = ImageSource.FromStream(() => new MemoryStream(ProfileImageData));
                    System.Diagnostics.Debug.WriteLine("Loaded profile image from cached data");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error loading profile image: {ex.Message}");
                    ProfileImageSource = ImageSource.FromFile("person.svg");
                }
            }
            else
            {
                ProfileImageSource = ImageSource.FromFile("person.svg");
                System.Diagnostics.Debug.WriteLine("Using default profile image");
            }
        }

        private async Task LoadUserReviewsAsync()
        {
            try
            {
                var (user, profile) = _dataCacheService.GetCurrentUserProfile();
                List<Review> reviews = new List<Review>();

                if (profile is Worker worker)
                {
                    try
                    {
                        reviews = await _reviewApiService.GetReviewsByWorkerIdAsync(worker.WorkerId);
                        System.Diagnostics.Debug.WriteLine($"Loaded {reviews.Count} reviews from API for worker {worker.WorkerId}");
                    }
                    catch (Exception apiEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"API call failed, using test data: {apiEx.Message}");
                        reviews = _testDataService.GetTestReviews(worker.WorkerId, false);
                    }
                }

                UserReviews.Clear();
                foreach (var review in reviews)
                {
                    UserReviews.Add(review);
                }

                OnPropertyChanged(nameof(HasReviews));

                if (UserReviews.Any() && IsWorker)
                {
                    Rating = UserReviews.Average(r => r.Rating);
                }

                System.Diagnostics.Debug.WriteLine($"Final review count: {UserReviews.Count}, Average rating: {Rating}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading reviews: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }

        private async Task LoadUserBookingsAsync()
        {
            try
            {
                var (user, profile) = _dataCacheService.GetCurrentUserProfile();
                List<Booking> bookings = new List<Booking>();

                if (profile is Customer customer)
                {
                    try
                    {
                        bookings = await _bookingApiService.GetBookingsByCustomerIdAsync(customer.CustomerId);
                        System.Diagnostics.Debug.WriteLine($"Loaded {bookings.Count} bookings from API for customer {customer.CustomerId}");
                    }
                    catch (Exception apiEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"API call failed, using test data: {apiEx.Message}");
                        bookings = _testDataService.GetTestBookings(customer.CustomerId, true);
                    }
                }
                else if (profile is Worker worker)
                {
                    try
                    {
                        bookings = await _bookingApiService.GetBookingsByWorkerIdAsync(worker.WorkerId);
                        System.Diagnostics.Debug.WriteLine($"Loaded {bookings.Count} bookings from API for worker {worker.WorkerId}");
                    }
                    catch (Exception apiEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"API call failed, using test data: {apiEx.Message}");
                        bookings = _testDataService.GetTestBookings(worker.WorkerId, false);
                    }
                }

                UserBookings.Clear();
                foreach (var booking in bookings)
                {
                    UserBookings.Add(booking);
                }

                OnPropertyChanged(nameof(HasBookings));

                if (IsWorker)
                {
                    TotalServices = UserBookings.Count;
                }

                System.Diagnostics.Debug.WriteLine($"Final booking count: {UserBookings.Count}, Total services: {TotalServices}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading bookings: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }

        private async Task LoadReviewCommentsAsync()
     {
   try
    {
         var (user, profile) = _dataCacheService.GetCurrentUserProfile();
    List<ReviewCommentDTO> comments = new List<ReviewCommentDTO>();
   
// Only load review comments for workers, not customers
         if (profile is Worker worker)
   {
   try
    {
                  comments = await _commentApiService.GetReviewCommentsByWorkerIdAsync(worker.WorkerId);
System.Diagnostics.Debug.WriteLine($"Loaded {comments.Count} review comments from API for worker {worker.WorkerId}");
   }
       catch (Exception apiEx)
     {
     System.Diagnostics.Debug.WriteLine($"API call failed for review comments: {apiEx.Message}");
        // Could add fallback to test data here if needed
     }
      }

     ReviewComments.Clear();
    foreach (var comment in comments)
   {
   ReviewComments.Add(comment);
      }

 OnPropertyChanged(nameof(HasReviewComments));
    
 System.Diagnostics.Debug.WriteLine($"Final review comment count: {ReviewComments.Count}");
   }
      catch (Exception ex)
     {
 System.Diagnostics.Debug.WriteLine($"Error loading review comments: {ex.Message}");
  System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
     }
    }

    private async Task OnRefreshData()
  {
     if (IsBusy) return;
            
    IsBusy = true;
      try
      {
      LoadUserProfile();
      await LoadUserReviewsAsync();
      await LoadUserBookingsAsync();
   await LoadReviewCommentsAsync();
      LoadPortfolioImages();
  }
     finally
     {
        IsBusy = false;
    }
     }

        private void LoadPortfolioImages()
        {
            if (!IsWorker) return;

            try
            {
                PortfolioImages.Clear();
                PortfolioImageViewModels.Clear();

                var (user, profile) = _dataCacheService.GetCurrentUserProfile();
                if (profile is Worker worker && worker.PortfolioImages != null && worker.PortfolioImages.Any())
                {
                    System.Diagnostics.Debug.WriteLine($"Loading {worker.PortfolioImages.Count} portfolio images from worker profile");

                    foreach (var portfolioImage in worker.PortfolioImages)
                    {
                        if (portfolioImage.ImageData != null && portfolioImage.ImageData.Length > 0)
                        {
                            try
                            {
                                var imageSource = ImageSource.FromStream(() => new MemoryStream(portfolioImage.ImageData));

                                var viewModel = new PortfolioImageViewModel
                                {
                                    PortfolioImageId = portfolioImage.PortfolioImageId,
                                    ImageSource = imageSource,
                                    ImageData = portfolioImage.ImageData,
                                    UploadDate = portfolioImage.UploadDate
                                };

                                PortfolioImageViewModels.Add(viewModel);
                                System.Diagnostics.Debug.WriteLine($"Loaded portfolio image {portfolioImage.PortfolioImageId}");
                            }
                            catch (Exception ex)
                            {
                                System.Diagnostics.Debug.WriteLine($"Error loading portfolio image: {ex.Message}");
                            }
                        }
                    }
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("Loading portfolio images from Preferences (fallback)");
                    var savedImages = Preferences.Get("Worker_PortfolioImages", "");
                    if (!string.IsNullOrEmpty(savedImages))
                    {
                        var imagePaths = savedImages.Split('|');
                        foreach (var imagePath in imagePaths)
                        {
                            if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
                            {
                                PortfolioImages.Add(imagePath);

                                var viewModel = new PortfolioImageViewModel
                                {
                                    ImageSource = ImageSource.FromFile(imagePath),
                                    FilePath = imagePath
                                };
                                PortfolioImageViewModels.Add(viewModel);
                            }
                        }
                    }
                }

                OnPropertyChanged(nameof(HasPortfolioImages));
                System.Diagnostics.Debug.WriteLine($"Total portfolio images loaded: {PortfolioImageViewModels.Count}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in LoadPortfolioImages: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }

        private void SavePortfolioImages()
        {
            if (!IsWorker) return;

            var imagesString = string.Join("|", PortfolioImages);
            Preferences.Set("Worker_PortfolioImages", imagesString);
        }

        private async Task OnUploadPortfolioImage()
        {
            try
            {
                var result = await MediaPicker.PickPhotoAsync(new MediaPickerOptions
                {
                    Title = "Select a photo of your work"
                });

                if (result != null)
                {
                    IsBusy = true;
                    byte[] imageData;

                    using (var stream = await result.OpenReadAsync())
                    using (var memoryStream = new MemoryStream())
                    {
                        await stream.CopyToAsync(memoryStream);
                        imageData = memoryStream.ToArray();
                    }

                    System.Diagnostics.Debug.WriteLine($"Image selected: {imageData.Length} bytes");

                    var imageSource = ImageSource.FromStream(() => new MemoryStream(imageData));

                    var viewModel = new PortfolioImageViewModel
                    {
                        ImageSource = imageSource,
                        ImageData = imageData,
                        UploadDate = DateTime.Now
                    };

                    PortfolioImageViewModels.Add(viewModel);
                    OnPropertyChanged(nameof(HasPortfolioImages));

                    var (user, profile) = _dataCacheService.GetCurrentUserProfile();
                    if (profile is Worker worker)
                    {
                        var portfolioImage = new PortfolioImage
                        {
                            WorkerId = worker.WorkerId,
                            ImageData = imageData,
                            UploadDate = DateTime.Now
                        };

                        if (worker.PortfolioImages == null)
                        {
                            worker.PortfolioImages = new List<PortfolioImage>();
                        }
                        worker.PortfolioImages.Add(portfolioImage);

                        bool savedSuccessfully = false;

                        try
                        {
                            var updatedWorker = await _workerService.UpdateWorkerAsync(worker);
                            if (updatedWorker != null)
                            {
                                _dataCacheService.CacheUserProfile(user!, null, updatedWorker);
                                savedSuccessfully = true;
                                System.Diagnostics.Debug.WriteLine("Portfolio image saved to API and cache");
                                
                                // Update the view model with the actual ID from database
                                var savedImage = updatedWorker.PortfolioImages?.LastOrDefault();
                                if (savedImage != null)
                                {
                                    viewModel.PortfolioImageId = savedImage.PortfolioImageId;
                                }
                            }
                        }
                        catch (Exception apiEx)
                        {
                            System.Diagnostics.Debug.WriteLine($"API save failed, saving locally: {apiEx.Message}");
                            _dataCacheService.CacheUserProfile(user!, null, worker);
                            savedSuccessfully = true;
                        }

                        // Also save to Preferences as backup
                        var newFile = Path.Combine(FileSystem.AppDataDirectory, $"portfolio_{Guid.NewGuid()}.jpg");
                        using (var fileStream = File.OpenWrite(newFile))
                        {
                            await fileStream.WriteAsync(imageData, 0, imageData.Length);
                        }
                        PortfolioImages.Add(newFile);
                        SavePortfolioImages();

                        IsBusy = false;

                        if (savedSuccessfully)
                        {
                            await Shell.Current.DisplayAlert("Success", "Image added to your portfolio and saved!", "OK");
                        }
                        else
                        {
                            await Shell.Current.DisplayAlert("Partial Success", "Image added but may not be saved permanently.", "OK");
                        }
                    }
                    else
                    {
                        IsBusy = false;
                        await Shell.Current.DisplayAlert("Error", "Only workers can upload portfolio images", "OK");
                    }
                }
            }
            catch (Exception ex)
            {
                IsBusy = false;
                await Shell.Current.DisplayAlert("Error", $"Failed to upload image: {ex.Message}", "OK");
                System.Diagnostics.Debug.WriteLine($"Error uploading portfolio image: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }

        private async Task OnDeletePortfolioImage(string imageIdentifier)
        {
            if (string.IsNullOrEmpty(imageIdentifier)) return;

            bool confirm = await Shell.Current.DisplayAlert(
                "Delete Image",
                "Are you sure you want to remove this image from your portfolio?",
                "Yes",
                "No");

            if (confirm)
            {
                try
                {
                    IsBusy = true;
                    bool deletedSuccessfully = false;

                    if (File.Exists(imageIdentifier))
                    {
                        File.Delete(imageIdentifier);
                        PortfolioImages.Remove(imageIdentifier);
                        SavePortfolioImages();

                        var vmToRemove = PortfolioImageViewModels.FirstOrDefault(vm => vm.FilePath == imageIdentifier);
                        if (vmToRemove != null)
                        {
                            PortfolioImageViewModels.Remove(vmToRemove);
                        }
                        deletedSuccessfully = true;
                    }
                    else if (int.TryParse(imageIdentifier, out int portfolioImageId))
                    {
                        var vmToRemove = PortfolioImageViewModels.FirstOrDefault(vm => vm.PortfolioImageId == portfolioImageId);
                        if (vmToRemove != null)
                        {
                            PortfolioImageViewModels.Remove(vmToRemove);

                            var (user, profile) = _dataCacheService.GetCurrentUserProfile();
                            if (profile is Worker worker && worker.PortfolioImages != null)
                            {
                                var imageToRemove = worker.PortfolioImages.FirstOrDefault(pi => pi.PortfolioImageId == portfolioImageId);
                                if (imageToRemove != null)
                                {
                                    worker.PortfolioImages.Remove(imageToRemove);

                                    try
                                    {
                                        var updatedWorker = await _workerService.UpdateWorkerAsync(worker);
                                        if (updatedWorker != null)
                                        {
                                            _dataCacheService.CacheUserProfile(user!, null, updatedWorker);
                                            deletedSuccessfully = true;
                                            System.Diagnostics.Debug.WriteLine("Portfolio image deleted from database");
                                        }
                                    }
                                    catch (Exception apiEx)
                                    {
                                        System.Diagnostics.Debug.WriteLine($"API delete failed: {apiEx.Message}");
                                        _dataCacheService.CacheUserProfile(user!, null, worker);
                                        deletedSuccessfully = true;
                                    }
                                }
                            }
                        }
                    }

                    OnPropertyChanged(nameof(HasPortfolioImages));
                    IsBusy = false;

                    if (deletedSuccessfully)
                    {
                        await Shell.Current.DisplayAlert("Success", "Image removed from portfolio", "OK");
                    }
                    else
                    {
                        await Shell.Current.DisplayAlert("Error", "Could not find image to delete", "OK");
                    }
                }
                catch (Exception ex)
                {
                    IsBusy = false;
                    await Shell.Current.DisplayAlert("Error", $"Failed to delete image: {ex.Message}", "OK");
                    System.Diagnostics.Debug.WriteLine($"Error deleting portfolio image: {ex.Message}");
                }
            }
        }

        private async Task OnEditProfile()
        {
            await Shell.Current.GoToAsync("EditProfile");
        }

        private async Task OnSaveProfile()
        {
            if (IsBusy) return;

  IsBusy = true;
  try
     {
 // Save profile data to Preferences
 Preferences.Set($"{UserRole}_Name", UserName);
     Preferences.Set($"{UserRole}_Email", UserEmail);
        Preferences.Set($"{UserRole}_Phone", UserPhone);
 Preferences.Set($"{UserRole}_Address", UserAddress);

                if (IsWorker)
                {
                    Preferences.Set("Worker_Bio", UserBio);
                    Preferences.Set("Worker_Skills", UserSkills);
                }
                else
                {
                    Preferences.Set("Customer_Bio", UserBio);
                }

        // Update profile in API and cache
        var (user, profile) = _dataCacheService.GetCurrentUserProfile();
        
        if (profile is Customer customer)
        {
            // Update customer data
            var nameParts = UserName.Split(' ', 2);
            customer.FirstName = nameParts.Length > 0 ? nameParts[0] : UserName;
            customer.LastName = nameParts.Length > 1 ? nameParts[1] : "";
            customer.PhoneNumber = UserPhone;
            customer.Address = UserAddress;
            customer.ImageData = ProfileImageData;  // Save image
            
            // Save to API
            var updatedCustomer = await _customerService.UpdateCustomerAsync(customer);
            if (updatedCustomer != null)
            {
                // Update cache with new data including image
                _dataCacheService.CacheUserProfile(user!, updatedCustomer);
                System.Diagnostics.Debug.WriteLine("Customer profile and image saved successfully");
            }
        }
        else if (profile is Worker worker)
        {
            // Update worker data
            var nameParts = UserName.Split(' ', 2);
            worker.FirstName = nameParts.Length > 0 ? nameParts[0] : UserName;
            worker.LastName = nameParts.Length > 1 ? nameParts[1] : "";
            worker.PhoneNumber = UserPhone;
            worker.Address = UserAddress;
            worker.Bio = UserBio;
            worker.Skills = UserSkills;
            worker.ImageData = ProfileImageData;  // Save image
            
            // Save to API
            var updatedWorker = await _workerService.UpdateWorkerAsync(worker);
            if (updatedWorker != null)
            {
                // Update cache with new data including image
                _dataCacheService.CacheUserProfile(user!, null, updatedWorker);
                System.Diagnostics.Debug.WriteLine("Worker profile and image saved successfully");
            }
        }

                IsEditing = false;
                OnPropertyChanged(nameof(IsNotEditing));

                await Shell.Current.DisplayAlert("Success", "Profile updated successfully!", "OK");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Failed to save profile: {ex.Message}", "OK");
                System.Diagnostics.Debug.WriteLine($"Error saving profile: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task OnUploadProfilePicture()
        {
            try
            {
                var result = await MediaPicker.PickPhotoAsync(new MediaPickerOptions
                {
                    Title = "Select a profile picture"
                });

                if (result != null)
                {
                    IsBusy = true;

                    using (var stream = await result.OpenReadAsync())
                    using (var memoryStream = new MemoryStream())
                    {
                        await stream.CopyToAsync(memoryStream);
                        ProfileImageData = memoryStream.ToArray();
                    }

                    LoadProfileImage();

                    System.Diagnostics.Debug.WriteLine($"Profile picture selected: {ProfileImageData.Length} bytes");

                    // Save immediately to database
                    var (user, profile) = _dataCacheService.GetCurrentUserProfile();
                    bool savedSuccessfully = false;

                    if (profile is Customer customer)
                    {
                        customer.ImageData = ProfileImageData;
                        
                        try
                        {
                            var updatedCustomer = await _customerService.UpdateCustomerAsync(customer);
                            if (updatedCustomer != null)
                            {
                                _dataCacheService.CacheUserProfile(user!, updatedCustomer);
                                savedSuccessfully = true;
                                System.Diagnostics.Debug.WriteLine("Customer profile picture saved to database");
                            }
                        }
                        catch (Exception apiEx)
                        {
                            System.Diagnostics.Debug.WriteLine($"API save failed: {apiEx.Message}");
                            _dataCacheService.CacheUserProfile(user!, customer);
                            savedSuccessfully = true;
                        }
                    }
                    else if (profile is Worker worker)
                    {
                        worker.ImageData = ProfileImageData;
                        
                        try
                        {
                            var updatedWorker = await _workerService.UpdateWorkerAsync(worker);
                            if (updatedWorker != null)
                            {
                                _dataCacheService.CacheUserProfile(user!, null, updatedWorker);
                                savedSuccessfully = true;
                                System.Diagnostics.Debug.WriteLine("Worker profile picture saved to database");
                            }
                        }
                        catch (Exception apiEx)
                        {
                            System.Diagnostics.Debug.WriteLine($"API save failed: {apiEx.Message}");
                            _dataCacheService.CacheUserProfile(user!, null, worker);
                            savedSuccessfully = true;
                        }
                    }

                    IsBusy = false;

                    if (savedSuccessfully)
                    {
                        await Shell.Current.DisplayAlert("Success",
                            "Profile picture updated and saved successfully!",
                            "OK");
                    }
                    else
                    {
                        await Shell.Current.DisplayAlert("Partial Success",
                            "Profile picture updated but may not be saved permanently. Please check your connection.",
                            "OK");
                    }
                }
            }
            catch (Exception ex)
            {
                IsBusy = false;
                await Shell.Current.DisplayAlert("Error", $"Failed to upload profile picture: {ex.Message}", "OK");
                System.Diagnostics.Debug.WriteLine($"Error uploading profile picture: {ex.Message}");
            }
        }

        public override void OnAppearing()
        {
      base.OnAppearing();
      // Refresh profile data when page appears
      LoadUserProfile();
      LoadPortfolioImages();
    
    // Load reviews and bookings asynchronously
  _ = Task.Run(async () =>
      {
 await LoadUserReviewsAsync();
       await LoadUserBookingsAsync();
       await LoadReviewCommentsAsync();
   });
        }

        private async Task OnCancelEdit()
        {
            LoadUserProfile();
            IsEditing = false;
            OnPropertyChanged(nameof(IsNotEditing));
        }

        private async Task OnLogout()
        {
            bool confirm = await Shell.Current.DisplayAlert(
                "Logout",
                "Are you sure you want to logout?",
                "Yes",
                "No");

            if (confirm)
            {
                Preferences.Remove("UserRole");
                _dataCacheService.ClearAllCache();

                await Shell.Current.GoToAsync("//RoleSelection");
            }
        }

        private async Task OnShareProfile()
        {
            try
            {
                string shareText = $"Check out {UserName}'s profile on WeCare!\n";

                if (IsWorker)
                {
                    shareText += $"Rating: {Rating:F1} ?\n";
                    shareText += $"Services: {TotalServices}\n";
                    if (!string.IsNullOrEmpty(UserSkills))
                    {
                        shareText += $"Skills: {UserSkills}";
                    }
                }

                await Share.Default.RequestAsync(new ShareTextRequest
                {
                    Text = shareText,
                    Title = "Share Profile"
                });
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Failed to share profile: {ex.Message}", "OK");
            }
        }

        private async Task OnSettings()
        {
            await Shell.Current.GoToAsync("Settings");
        }

        private async Task ShowBurgerMenu()
        {
            string[] options = IsWorker ?
                new[] { "Reviews & Ratings", "Edit Profile", "Settings", "Help & Support", "Logout" } :
                new[] { "Edit Profile", "Settings", "Booking History", "Help & Support", "Logout" };

            string action = await Shell.Current.DisplayActionSheet("Menu", "Cancel", null, options);

            switch (action)
            {
                case "Reviews & Ratings":
                    await Shell.Current.GoToAsync("RatingsReviews");
                    break;
                case "Edit Profile":
                    await OnEditProfile();
                    break;
                case "Settings":
                    await OnSettings();
                    break;
                case "Booking History":
                    await Shell.Current.DisplayAlert("Booking History", "View your past bookings", "OK");
                    break;
                case "Help & Support":
                    await Shell.Current.DisplayAlert("Help & Support", "Contact support or view FAQs", "OK");
                    break;
                case "Logout":
                    await OnLogout();
                    break;
            }
        }

        // Nested class for portfolio image view model
        public class PortfolioImageViewModel : BaseViewModel
        {
            private int _portfolioImageId;
            private ImageSource? _imageSource;
            private byte[]? _imageData;
            private string? _filePath;
            private DateTime _uploadDate;

            public int PortfolioImageId
            {
                get => _portfolioImageId;
                set => SetProperty(ref _portfolioImageId, value);
            }

            public ImageSource? ImageSource
            {
                get => _imageSource;
                set => SetProperty(ref _imageSource, value);
            }

            public byte[]? ImageData
            {
                get => _imageData;
                set => SetProperty(ref _imageData, value);
            }

            public string? FilePath
            {
                get => _filePath;
                set => SetProperty(ref _filePath, value);
            }

            public DateTime UploadDate
            {
                get => _uploadDate;
                set => SetProperty(ref _uploadDate, value);
            }

            public string Identifier => PortfolioImageId > 0 ? PortfolioImageId.ToString() : FilePath ?? "";
        }
    }
}
