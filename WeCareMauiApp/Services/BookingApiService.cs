using MauiGameLibrary.Configuration;
using System.Diagnostics;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using WeCare.CoreLib.Models;
using WeCare.CoreLib.Models.DTOs;
using WeCareMauiApp.Intefaces;

namespace WeCareMauiApp.Services
{
    public class BookingApiService : IBookingApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ApplicationSettings _applicationSettings;

        private JsonSerializerOptions _jsonSerializerOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = true
        };

        public BookingApiService(ApplicationSettings applicationSettings)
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

        public async Task<List<Booking>> GetAllBookingsAsync()
        {
            string baseUrl = _applicationSettings.ServiceUrl;
            Uri uri = new Uri($"{baseUrl}Bookings");

            Debug.WriteLine($"Making API call to: {uri}");

            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(uri);
                Debug.WriteLine($"API Response Status: {response.StatusCode}");

                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();
                    List<Booking>? bookings = JsonSerializer.Deserialize<List<Booking>>(content, _jsonSerializerOptions);
                    return bookings ?? new List<Booking>();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Exception in GetAllBookingsAsync: {ex.Message}");
            }

            return new List<Booking>();
        }

        public async Task<Booking?> GetBookingByIdAsync(int bookingId)
        {
            string baseUrl = _applicationSettings.ServiceUrl;
            Uri uri = new Uri($"{baseUrl}Bookings/{bookingId}");

            Debug.WriteLine($"Making API call to: {uri}");

            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(uri);
                Debug.WriteLine($"API Response Status: {response.StatusCode}");

                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();
                    Booking? booking = JsonSerializer.Deserialize<Booking>(content, _jsonSerializerOptions);
                    return booking;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Exception in GetBookingByIdAsync: {ex.Message}");
            }

            return null;
        }

        public async Task<List<Booking>> GetBookingsByCustomerIdAsync(int customerId)
        {
            string baseUrl = _applicationSettings.ServiceUrl;
            Uri uri = new Uri($"{baseUrl}Bookings/customer/{customerId}");

            Debug.WriteLine($"Making API call to: {uri}");

            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(uri);
                Debug.WriteLine($"API Response Status: {response.StatusCode}");

                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();
                    List<Booking>? bookings = JsonSerializer.Deserialize<List<Booking>>(content, _jsonSerializerOptions);
                    return bookings ?? new List<Booking>();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Exception in GetBookingsByCustomerIdAsync: {ex.Message}");
            }

            return new List<Booking>();
        }

        public async Task<List<Booking>> GetBookingsByWorkerIdAsync(int workerId)
        {
            string baseUrl = _applicationSettings.ServiceUrl;
            Uri uri = new Uri($"{baseUrl}Bookings/worker/{workerId}");

            Debug.WriteLine($"Making API call to: {uri}");

            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(uri);
                Debug.WriteLine($"API Response Status: {response.StatusCode}");

                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();
                    List<Booking>? bookings = JsonSerializer.Deserialize<List<Booking>>(content, _jsonSerializerOptions);
                    return bookings ?? new List<Booking>();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Exception in GetBookingsByWorkerIdAsync: {ex.Message}");
            }

            return new List<Booking>();
        }

        public async Task<List<Booking>> GetBookingsByJobIdAsync(int jobId)
        {
            string baseUrl = _applicationSettings.ServiceUrl;
            Uri uri = new Uri($"{baseUrl}Bookings/job/{jobId}");

            Debug.WriteLine($"Making API call to: {uri}");

            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(uri);
                Debug.WriteLine($"API Response Status: {response.StatusCode}");

                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();
                    List<Booking>? bookings = JsonSerializer.Deserialize<List<Booking>>(content, _jsonSerializerOptions);
                    return bookings ?? new List<Booking>();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Exception in GetBookingsByJobIdAsync: {ex.Message}");
            }

            return new List<Booking>();
        }

        public async Task<Booking?> CreateBookingAsync(CreateBookingDTO createBookingDto)
        {
            string baseUrl = _applicationSettings.ServiceUrl;
            Uri uri = new Uri($"{baseUrl}Bookings");

            Debug.WriteLine($"Making API POST call to: {uri}");

            try
            {
                var response = await _httpClient.PostAsJsonAsync(uri, createBookingDto, _jsonSerializerOptions);
                Debug.WriteLine($"API Response Status: {response.StatusCode}");

                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();
                    Booking? booking = JsonSerializer.Deserialize<Booking>(content, _jsonSerializerOptions);
                    Debug.WriteLine($"Booking created successfully: BookingId={booking?.BookingId}");
                    return booking;
                }
                else
                {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    Debug.WriteLine($"Error creating booking: {errorContent}");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Exception in CreateBookingAsync: {ex.Message}");
            }

            return null;
        }

        public async Task<bool> UpdateBookingStatusAsync(int bookingId, string status)
        {
            string baseUrl = _applicationSettings.ServiceUrl;
            Uri uri = new Uri($"{baseUrl}Bookings/{bookingId}");

            Debug.WriteLine($"Making API PUT call to: {uri}");

            try
            {
                var updateDto = new UpdateBookingDTO
                {
                    Status = status
                };

                var response = await _httpClient.PutAsJsonAsync(uri, updateDto, _jsonSerializerOptions);
                Debug.WriteLine($"API Response Status: {response.StatusCode}");

                if (response.IsSuccessStatusCode)
                {
                    Debug.WriteLine($"Booking {bookingId} status updated to {status}");
                    return true;
                }
                else
                {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    Debug.WriteLine($"Error updating booking status: {errorContent}");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Exception in UpdateBookingStatusAsync: {ex.Message}");
            }

            return false;
        }
    }
}