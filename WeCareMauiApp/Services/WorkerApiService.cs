using MauiGameLibrary.Configuration;
using System.Diagnostics;
using System.Text.Json;
using WeCare.CoreLib.Models;
using WeCareMauiApp.Intefaces;

namespace WeCareMauiApp.Services
{
    public class WorkerApiService : IWorkerService
    {
        private HttpClient _httpClient;
        private ApplicationSettings _applicationSettings;

        private JsonSerializerOptions _jsonSerializerOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true, // Handles case mismatches between API and model
            WriteIndented = true
        };

        public WorkerApiService(ApplicationSettings applicationSettings)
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

        public async Task<List<Worker>> GetAllWorkersAsync()
        {
            // Create correct URI pointing to the customers API endpoint
            string baseUrl = _applicationSettings.ServiceUrl;
            Uri uri = new Uri($"{baseUrl}Workers");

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

                    List<Worker>? workers = JsonSerializer.Deserialize<List<Worker>>(content, _jsonSerializerOptions);

                    Debug.WriteLine($"Deserialized {workers?.Count ?? 0} customers");
                    return workers ?? new List<Worker>();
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
                Debug.WriteLine($"Exception in GetAllWorkersAsync: {ex.Message}");
                Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
            }

            return new List<Worker>();
        }

        public async Task<Worker?> GetWorkerByIdAsync(int workerId)
        {
            // Create correct URI pointing to the specific worker API endpoint
            string baseUrl = _applicationSettings.ServiceUrl;
            Uri uri = new Uri($"{baseUrl}Workers/{workerId}");

            Debug.WriteLine($"Making API call to get worker by ID: {uri}");

            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(uri);

                Debug.WriteLine($"API Response Status: {response.StatusCode}");

                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();
                    Debug.WriteLine($"API Response Content Length: {content.Length}");
                    Debug.WriteLine($"API Response Content: {content}");

                    Worker? worker = JsonSerializer.Deserialize<Worker>(content, _jsonSerializerOptions);

                    Debug.WriteLine($"Deserialized worker: {worker?.FirstName} {worker?.LastName}");
                    return worker;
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
                Debug.WriteLine($"Exception in GetWorkerByIdAsync: {ex.Message}");
                Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
            }

            return null;
        }

        public async Task<Worker?> UpdateWorkerAsync(Worker worker)
        {
            string baseUrl = _applicationSettings.ServiceUrl;
            Uri uri = new Uri($"{baseUrl}Workers/{worker.WorkerId}");

            Debug.WriteLine($"Making API call to update worker: {uri}");
            Debug.WriteLine($"Worker Data: Name={worker.FirstName} {worker.LastName}, HasImage={worker.ImageData != null}");

            try
            {
                string jsonContent = JsonSerializer.Serialize(worker, _jsonSerializerOptions);
                StringContent content = new StringContent(jsonContent, System.Text.Encoding.UTF8, "application/json");
                
                HttpResponseMessage response = await _httpClient.PutAsync(uri, content);

                Debug.WriteLine($"API Response Status: {response.StatusCode}");

                if (response.IsSuccessStatusCode)
                {
                    string responseContent = await response.Content.ReadAsStringAsync();
                    Debug.WriteLine($"API Response: Worker updated successfully");

                    Worker? updatedWorker = JsonSerializer.Deserialize<Worker>(responseContent, _jsonSerializerOptions);
                    return updatedWorker;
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
                Debug.WriteLine($"Exception in UpdateWorkerAsync: {ex.Message}");
                Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
            }

            return null;
        }
    }
}