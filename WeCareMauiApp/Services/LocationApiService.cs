using MauiGameLibrary.Configuration;
using System.Diagnostics;
using System.Text.Json;
using WeCare.CoreLib.Models.DTOs;

namespace WeCareMauiApp.Services
{
    public class LocationApiService
    {
        private HttpClient _httpClient;
        private ApplicationSettings _applicationSettings;

        private JsonSerializerOptions _jsonSerializerOptions = new JsonSerializerOptions
        {
         PropertyNameCaseInsensitive = true,
     WriteIndented = true
        };

        public LocationApiService(ApplicationSettings applicationSettings)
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

        public async Task<List<LocationResult>> GetLocationsWithinRadiusAsync(decimal latitude, decimal longitude, decimal radiusKm)
{
  string baseUrl = _applicationSettings.ServiceUrl;
            Uri uri = new Uri($"{baseUrl}Locations/nearby?latitude={latitude}&longitude={longitude}&radiusKm={radiusKm}");

    Debug.WriteLine($"Making API call to: {uri}");

        try
    {
     HttpResponseMessage response = await _httpClient.GetAsync(uri);

     Debug.WriteLine($"API Response Status: {response.StatusCode}");

              if (response.IsSuccessStatusCode)
          {
         string content = await response.Content.ReadAsStringAsync();
    Debug.WriteLine($"API Response Content Length: {content.Length}");
       Debug.WriteLine($"API Response Content: {content.Substring(0, Math.Min(500, content.Length))}...");

        List<LocationResult>? locations = JsonSerializer.Deserialize<List<LocationResult>>(content, _jsonSerializerOptions);

   Debug.WriteLine($"Deserialized {locations?.Count ?? 0} locations");
      return locations ?? new List<LocationResult>();
     }
        else
   {
       Debug.WriteLine($"API Error: {response.StatusCode} - {response.ReasonPhrase}");
     string errorContent = await response.Content.ReadAsStringAsync();
  Debug.WriteLine($"Error Content: {errorContent}");
      }
          }
            catch (Exception ex)
      {
      Debug.WriteLine($"Exception in GetLocationsWithinRadiusAsync: {ex.Message}");
   Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
      }

    return new List<LocationResult>();
    }

  public async Task<LocationRequest?> GetUserLocationAsync(int userId)
     {
        string baseUrl = _applicationSettings.ServiceUrl;
      Uri uri = new Uri($"{baseUrl}Locations/user/{userId}/location");

       Debug.WriteLine($"Making API call to get user location: {uri}");

     try
        {
    HttpResponseMessage response = await _httpClient.GetAsync(uri);

       Debug.WriteLine($"API Response Status: {response.StatusCode}");

     if (response.IsSuccessStatusCode)
   {
           string content = await response.Content.ReadAsStringAsync();
       Debug.WriteLine($"API Response Content: {content}");

      LocationRequest? location = JsonSerializer.Deserialize<LocationRequest>(content, _jsonSerializerOptions);

      Debug.WriteLine($"Deserialized location: Lat={location?.Latitude}, Lon={location?.Longitude}");
      return location;
       }
        else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
       {
 Debug.WriteLine($"No location found for user ID: {userId}");
     return null;
     }
  else
 {
         Debug.WriteLine($"API Error: {response.StatusCode} - {response.ReasonPhrase}");
string errorContent = await response.Content.ReadAsStringAsync();
   Debug.WriteLine($"Error Content: {errorContent}");
              }
     }
          catch (Exception ex)
            {
  Debug.WriteLine($"Exception in GetUserLocationAsync: {ex.Message}");
       Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
        }

  return null;
     }
    }
}