using MauiGameLibrary.Configuration;
using Microsoft.Extensions.Logging;
using Plugin.LocalNotification;
using WeCareMauiApp.Intefaces;
using WeCareMauiApp.Services;
using WeCareMauiApp.ViewModels;
using WeCareMauiApp.Views;

namespace WeCareMauiApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseLocalNotification()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Views
            builder.Services.AddTransient<HomePage>();
            builder.Services.AddTransient<ActivityPage>();
            builder.Services.AddTransient<PostJobPage>();
            builder.Services.AddTransient<NotificationsPage>();
            builder.Services.AddTransient<ProfilePage>();
            builder.Services.AddTransient<RatingsReviewsPage>();
            builder.Services.AddTransient<JobListPage>();
            builder.Services.AddTransient<RoleSelectionPage>();
            builder.Services.AddTransient<AvailableJobsPage>();
            builder.Services.AddTransient<ApplicationsPage>();
            builder.Services.AddTransient<CustomerSelectionPage>();
            builder.Services.AddTransient<WorkerSelectionPage>();
            builder.Services.AddTransient<WorkerListPage>();
            builder.Services.AddTransient<JobDetailPage>();
            builder.Services.AddTransient<WorkerDetailPage>();
            builder.Services.AddTransient<SettingsPage>();
            builder.Services.AddTransient<EditPagexaml>();

            // ViewModels
            builder.Services.AddTransient<HomeViewModel>();
            builder.Services.AddTransient<ActivityViewModel>();
            builder.Services.AddTransient<PostJobViewModel>();
            builder.Services.AddTransient<NotificationsViewModel>();
            builder.Services.AddTransient<ProfileViewModel>();
            builder.Services.AddTransient<JobListViewModel>();
            builder.Services.AddTransient<RoleSelectionViewModel>();
            builder.Services.AddTransient<ApplicationsViewModel>();
            builder.Services.AddTransient<CustomerListViewModel>();
            builder.Services.AddTransient<WorkerSelectionViewModel>();
            builder.Services.AddTransient<WorkerListViewModel>();
            builder.Services.AddTransient<CustomerSelectionViewModel>();
            builder.Services.AddTransient<CustomerDetailViewModel>();
            builder.Services.AddTransient<WorkerDetailViewModel>();
            builder.Services.AddTransient<SettingsViewModel>();
            builder.Services.AddTransient<EditViewModel>();

            // Core Services
            builder.Services.AddMemoryCache();
            builder.Services.AddSingleton<IDataCacheService, DataCacheService>();
            builder.Services.AddSingleton<IThemeService, ThemeService>();
            builder.Services.AddTransient<IReviewApiService, ReviewApiService>();
            builder.Services.AddTransient<IBookingApiService, BookingApiService>();
            builder.Services.AddTransient<IJobApiService, JobApiService>();
            builder.Services.AddTransient<ICommentApiService, CommentApiService>();
            builder.Services.AddTransient<ICustomerService, CustomerApiService>();
            builder.Services.AddTransient<IWorkerService, WorkerApiService>();
            builder.Services.AddTransient<IJobApplicationApiService, JobApplicationApiService>();
            builder.Services.AddTransient<LocationApiService>(); // Add LocationApiService

#if ANDROID
            builder.Services.AddSingleton<INotificationManagerService,
                WeCareMauiApp.Platforms.Android.NotificationManagerService>();
#endif

            Routing.RegisterRoute("EditProfile", typeof(EditPagexaml));
            Routing.RegisterRoute("JobDetail", typeof(JobDetailPage));
            Routing.RegisterRoute("Applications", typeof(ApplicationsPage));

            builder.Services.AddSingleton(serviceProvider => new ApplicationSettings());

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
