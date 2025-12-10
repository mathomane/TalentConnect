using MauiGameLibrary.Configuration;
using System.Diagnostics;
using System.Net.Http.Json;
using System.Text.Json;
using WeCare.CoreLib.Models;
using WeCare.CoreLib.Models.DTOs;
using WeCareMauiApp.Intefaces;

namespace WeCareMauiApp.Services
{
    public class JobApiService : IJobApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ApplicationSettings _applicationSettings;

        private JsonSerializerOptions _jsonSerializerOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = true
        };

        public JobApiService(ApplicationSettings applicationSettings)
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

        public async Task<List<Job>> GetAllJobsAsync()
        {
            string baseUrl = _applicationSettings.ServiceUrl;
            Uri uri = new Uri($"{baseUrl}Jobs");

            Debug.WriteLine($"Making API call to: {uri}");

            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(uri);
                Debug.WriteLine($"API Response Status: {response.StatusCode}");

                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();
                    List<Job>? jobs = JsonSerializer.Deserialize<List<Job>>(content, _jsonSerializerOptions);
                    return jobs ?? new List<Job>();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Exception in GetAllJobsAsync: {ex.Message}");
            }

            return new List<Job>();
        }

        public async Task<Job?> GetJobByIdAsync(int jobId)
        {
            string baseUrl = _applicationSettings.ServiceUrl;
            Uri uri = new Uri($"{baseUrl}Jobs/{jobId}");

            Debug.WriteLine($"Making API call to: {uri}");

            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(uri);
                Debug.WriteLine($"API Response Status: {response.StatusCode}");

                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();
                    Job? job = JsonSerializer.Deserialize<Job>(content, _jsonSerializerOptions);
                    return job;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Exception in GetJobByIdAsync: {ex.Message}");
            }

            return null;
        }

        public async Task<List<Job>> GetJobsByCustomerIdAsync(int customerId)
        {
            string baseUrl = _applicationSettings.ServiceUrl;
            Uri uri = new Uri($"{baseUrl}Jobs/Customer/{customerId}");

            Debug.WriteLine($"Making API call to: {uri}");

            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(uri);
                Debug.WriteLine($"API Response Status: {response.StatusCode}");

                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();
                    List<Job>? jobs = JsonSerializer.Deserialize<List<Job>>(content, _jsonSerializerOptions);
                    return jobs ?? new List<Job>();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Exception in GetJobsByCustomerIdAsync: {ex.Message}");
            }

            return new List<Job>();
        }

        public async Task<Job?> CreateJobAsync(Job job)
        {
            string baseUrl = _applicationSettings.ServiceUrl;
            Uri uri = new Uri($"{baseUrl}Jobs");

            Debug.WriteLine($"Making API POST call to: {uri}");

            try
            {
                var response = await _httpClient.PostAsJsonAsync(uri, job, _jsonSerializerOptions);
                Debug.WriteLine($"API Response Status: {response.StatusCode}");

                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();
                    Job? createdJob = JsonSerializer.Deserialize<Job>(content, _jsonSerializerOptions);
                    Debug.WriteLine($"Job created successfully: JobId={createdJob?.JobId}");
                    return createdJob;
                }
                else
                {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    Debug.WriteLine($"Error creating job: {errorContent}");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Exception in CreateJobAsync: {ex.Message}");
            }

            return null;
        }

        public async Task<bool> UpdateJobStatusAsync(int jobId, string status)
        {
            string baseUrl = _applicationSettings.ServiceUrl;
            Uri uri = new Uri($"{baseUrl}Jobs/{jobId}");

            Debug.WriteLine($"Making API PUT call to: {uri}");

            try
            {
                var updateDto = new { Status = status };
                var response = await _httpClient.PutAsJsonAsync(uri, updateDto, _jsonSerializerOptions);
                Debug.WriteLine($"API Response Status: {response.StatusCode}");

                if (response.IsSuccessStatusCode)
                {
                    Debug.WriteLine($"Job {jobId} status updated to {status}");
                    return true;
                }
                else
                {
                    string errorContent = await response.Content.ReadAsStringAsync();
                    Debug.WriteLine($"Error updating job status: {errorContent}");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Exception in UpdateJobStatusAsync: {ex.Message}");
            }

            return false;
        }
    }
}
