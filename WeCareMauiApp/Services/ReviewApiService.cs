using MauiGameLibrary.Configuration;
using System.Diagnostics;
using System.Text.Json;
using WeCare.CoreLib.Models;
using WeCareMauiApp.Intefaces;

namespace WeCareMauiApp.Services
{
    public class ReviewApiService : IReviewApiService
  {
        private readonly HttpClient _httpClient;
        private readonly ApplicationSettings _applicationSettings;

   private JsonSerializerOptions _jsonSerializerOptions = new JsonSerializerOptions
    {
         PropertyNameCaseInsensitive = true,
 WriteIndented = true
  };

        public ReviewApiService(ApplicationSettings applicationSettings)
   {
#if DEBUG
     HttpClientHandler insecureHandler = GetInsecureHandler();
     _httpClient = new HttpClient(insecureHandler);
#else
     _httpClient = new HttpClient();
#endif
         _applicationSettings = applicationSettings;
 }

 private HttpClientHandler GetInsecureHandler()
    {
     HttpClientHandler handler = new HttpClientHandler();
    handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) =>
         {
 if (cert != null && cert.Issuer.Equals("CN=localhost"))
         return true;
    return errors == System.Net.Security.SslPolicyErrors.None;
         };
     return handler;
  }

  public async Task<List<Review>> GetAllReviewsAsync()
        {
   string baseUrl = _applicationSettings.ServiceUrl;
            Uri uri = new Uri($"{baseUrl}Reviews");

    Debug.WriteLine($"Making API call to: {uri}");

    try
      {
  HttpResponseMessage response = await _httpClient.GetAsync(uri);
          Debug.WriteLine($"API Response Status: {response.StatusCode}");

    if (response.IsSuccessStatusCode)
          {
         string content = await response.Content.ReadAsStringAsync();
     List<Review>? reviews = JsonSerializer.Deserialize<List<Review>>(content, _jsonSerializerOptions);
         return reviews ?? new List<Review>();
      }
       }
    catch (Exception ex)
      {
      Debug.WriteLine($"Exception in GetAllReviewsAsync: {ex.Message}");
  }

        return new List<Review>();
   }

        public async Task<Review?> GetReviewByIdAsync(int reviewId)
       {
      string baseUrl = _applicationSettings.ServiceUrl;
      Uri uri = new Uri($"{baseUrl}Reviews/{reviewId}");

Debug.WriteLine($"Making API call to: {uri}");

    try
      {
   HttpResponseMessage response = await _httpClient.GetAsync(uri);
 Debug.WriteLine($"API Response Status: {response.StatusCode}");

   if (response.IsSuccessStatusCode)
         {
  string content = await response.Content.ReadAsStringAsync();
              Review? review = JsonSerializer.Deserialize<Review>(content, _jsonSerializerOptions);
           return review;
     }
   }
   catch (Exception ex)
{
   Debug.WriteLine($"Exception in GetReviewByIdAsync: {ex.Message}");
        }

         return null;
    }

        public async Task<List<Review>> GetReviewsByCustomerIdAsync(int customerId)
   {
        string baseUrl = _applicationSettings.ServiceUrl;
        Uri uri = new Uri($"{baseUrl}Reviews/Customer/{customerId}");

        Debug.WriteLine($"Making API call to: {uri}");

      try
         {
      HttpResponseMessage response = await _httpClient.GetAsync(uri);
 Debug.WriteLine($"API Response Status: {response.StatusCode}");

     if (response.IsSuccessStatusCode)
   {
   string content = await response.Content.ReadAsStringAsync();
      List<Review>? reviews = JsonSerializer.Deserialize<List<Review>>(content, _jsonSerializerOptions);
  return reviews ?? new List<Review>();
   }
         }
       catch (Exception ex)
     {
   Debug.WriteLine($"Exception in GetReviewsByCustomerIdAsync: {ex.Message}");
     }

    return new List<Review>();
     }

  public async Task<List<Review>> GetReviewsByWorkerIdAsync(int workerId)
        {
        string baseUrl = _applicationSettings.ServiceUrl;
          Uri uri = new Uri($"{baseUrl}Reviews/Worker/{workerId}");

   Debug.WriteLine($"Making API call to: {uri}");

  try
  {
      HttpResponseMessage response = await _httpClient.GetAsync(uri);
     Debug.WriteLine($"API Response Status: {response.StatusCode}");

         if (response.IsSuccessStatusCode)
    {
  string content = await response.Content.ReadAsStringAsync();
     List<Review>? reviews = JsonSerializer.Deserialize<List<Review>>(content, _jsonSerializerOptions);
       return reviews ?? new List<Review>();
   }
     }
     catch (Exception ex)
   {
 Debug.WriteLine($"Exception in GetReviewsByWorkerIdAsync: {ex.Message}");
  }

     return new List<Review>();
    }

      public async Task<List<Review>> GetReviewsByBookingIdAsync(int bookingId)
      {
string baseUrl = _applicationSettings.ServiceUrl;
 Uri uri = new Uri($"{baseUrl}Reviews/Booking/{bookingId}");

   Debug.WriteLine($"Making API call to: {uri}");

        try
         {
     HttpResponseMessage response = await _httpClient.GetAsync(uri);
   Debug.WriteLine($"API Response Status: {response.StatusCode}");

       if (response.IsSuccessStatusCode)
   {
    string content = await response.Content.ReadAsStringAsync();
        List<Review>? reviews = JsonSerializer.Deserialize<List<Review>>(content, _jsonSerializerOptions);
    return reviews ?? new List<Review>();
      }
     }
      catch (Exception ex)
   {
      Debug.WriteLine($"Exception in GetReviewsByBookingIdAsync: {ex.Message}");
      }

    return new List<Review>();
   }
    }
}