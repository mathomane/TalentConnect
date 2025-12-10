using System;
using System.IO;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using WeCareMauiApp.Intefaces;
using WeCareMauiApp.Services;
using WeCare.CoreLib.Models;
using Microsoft.Maui.Controls;

namespace WeCareMauiApp.ViewModels
{
    public class EditViewModel : BaseViewModel
    {
        private readonly IDataCacheService _dataCacheService;
        private string _userRole;
        private string _userName;
        private string _userEmail;
        private string _userPhone;
        private string _userAddress;
        private string _userBio;
        private string _userSkills;
        private byte[] _profileImageData;
        private ImageSource _profileImageSource;

        public EditViewModel(IDataCacheService dataCacheService)
        {
            _dataCacheService = dataCacheService;
            Title = "Edit Profile";

            SaveProfileCommand = new AsyncRelayCommand(OnSaveProfile);
            CancelCommand = new AsyncRelayCommand(OnCancel);
            ChangeProfilePictureCommand = new AsyncRelayCommand(OnChangeProfilePicture);

            LoadUserProfile();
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
            get => _userAddress;
            set => SetProperty(ref _userAddress, value);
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
        public ICommand SaveProfileCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand ChangeProfilePictureCommand { get; }

        private void LoadUserProfile()
        {
            // Load data from cached profile
            var userRole = _dataCacheService.GetCurrentUserRole();
            var (user, profile) = _dataCacheService.GetCurrentUserProfile();

            if (userRole.HasValue)
            {
                UserRole = userRole.Value.ToString();
            }
            else
            {
                UserRole = Preferences.Get("UserRole", "Customer");
            }

            // Load profile data from cached entities
            if (profile is Customer customer)
            {
                UserName = $"{customer.FirstName} {customer.LastName}";
                UserEmail = user?.Email ?? "";
                UserPhone = customer.PhoneNumber;
                UserAddress = customer.Address ?? "";
                UserBio = "Looking for reliable and compassionate care services.";
                ProfileImageData = customer.ImageData;
                LoadProfileImage();
            }
            else if (profile is Worker worker)
            {
                UserName = $"{worker.FirstName} {worker.LastName}";
                UserEmail = user?.Email ?? "";
                UserPhone = worker.PhoneNumber;
                UserAddress = worker.Address ?? "";
                UserBio = worker.Bio;
                UserSkills = worker.Skills;
                ProfileImageData = worker.ImageData;
                LoadProfileImage();
            }
            else
            {
                // Fallback to preferences if no cached data
                UserName = Preferences.Get($"{UserRole}_Name", IsCustomer ? "Martha Van Wyk" : "Pinky Nxumalo");
                UserEmail = Preferences.Get($"{UserRole}_Email", IsCustomer ? "vanwykmartha@gmail.com" : "pinkynxumalo@gmail.com");
                UserPhone = Preferences.Get($"{UserRole}_Phone", "+27 69 890 3460");
                UserAddress = Preferences.Get($"{UserRole}_Address", "Cape Town, CPT");

                if (IsWorker)
                {
                    UserBio = Preferences.Get("Worker_Bio", "Experienced caregiver with a passion for helping others maintain their independence and quality of life.");
                    UserSkills = Preferences.Get("Worker_Skills", "Personal Care, Medical Assistance, Companionship");
                }
                else
                {
                    UserBio = Preferences.Get("Customer_Bio", "Looking for reliable and compassionate care services.");
                }

                // Default profile image
                ProfileImageSource = ImageSource.FromFile("person_add.svg");
            }
        }

        private void LoadProfileImage()
        {
            if (ProfileImageData != null && ProfileImageData.Length > 0)
            {
                try
                {
                    var stream = new MemoryStream(ProfileImageData);
                    ProfileImageSource = ImageSource.FromStream(() => stream);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error loading profile image: {ex.Message}");
                    ProfileImageSource = ImageSource.FromFile("person_add.svg");
                }
            }
            else
            {
                ProfileImageSource = ImageSource.FromFile("person_add.svg");
            }
        }

        private async Task OnSaveProfile()
        {
            if (IsBusy) return;

            // Validate inputs
            if (string.IsNullOrWhiteSpace(UserName))
            {
                await Shell.Current.DisplayAlert("Validation Error", "Please enter your name", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(UserEmail))
            {
                await Shell.Current.DisplayAlert("Validation Error", "Please enter your email", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(UserPhone))
            {
                await Shell.Current.DisplayAlert("Validation Error", "Please enter your phone number", "OK");
                return;
            }

            IsBusy = true;
            try
            {
                // Update cached data
                var (user, profile) = _dataCacheService.GetCurrentUserProfile();

                if (profile is Customer customer && user != null)
                {
                    // Parse name into first and last
                    var nameParts = UserName.Split(' ', 2);
                    customer.FirstName = nameParts.Length > 0 ? nameParts[0] : "";
                    customer.LastName = nameParts.Length > 1 ? nameParts[1] : "";
                    customer.PhoneNumber = UserPhone;
                    customer.Address = UserAddress;
                    customer.ImageData = ProfileImageData;

                    user.Email = UserEmail;

                    // Update cache
                    _dataCacheService.CacheUserProfile(user, customer: customer);
                }
                else if (profile is Worker worker && user != null)
                {
                    // Parse name into first and last
                    var nameParts = UserName.Split(' ', 2);
                    worker.FirstName = nameParts.Length > 0 ? nameParts[0] : "";
                    worker.LastName = nameParts.Length > 1 ? nameParts[1] : "";
                    worker.PhoneNumber = UserPhone;
                    worker.Address = UserAddress;
                    worker.Bio = UserBio;
                    worker.Skills = UserSkills;
                    worker.ImageData = ProfileImageData;

                    user.Email = UserEmail;

                    // Update cache
                    _dataCacheService.CacheUserProfile(user, worker: worker);
                }

                // Also save to preferences as backup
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

                await Shell.Current.DisplayAlert("Success", "Profile updated successfully!", "OK");

                // Navigate back to profile page
                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Failed to save profile: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task OnCancel()
        {
            bool confirm = await Shell.Current.DisplayAlert(
                "Discard Changes",
                "Are you sure you want to discard your changes?",
                "Yes",
                "No");

            if (confirm)
            {
                await Shell.Current.GoToAsync("..");
            }
        }

        private async Task OnChangeProfilePicture()
        {
            try
            {
                var result = await MediaPicker.Default.PickPhotoAsync(new MediaPickerOptions
                {
                    Title = "Pick a profile photo"
                });

                if (result != null)
                {
                    // Convert to byte array and update profile image
                    using (var stream = await result.OpenReadAsync())
                    using (var memoryStream = new MemoryStream())
                    {
                        await stream.CopyToAsync(memoryStream);
                        ProfileImageData = memoryStream.ToArray();
                        LoadProfileImage();

                        await Shell.Current.DisplayAlert("Success", "Profile picture updated!", "OK");
                    }
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Failed to pick photo: {ex.Message}", "OK");
            }
        }

        public override void OnAppearing()
        {
            base.OnAppearing();
            LoadUserProfile();
        }
    }
}
