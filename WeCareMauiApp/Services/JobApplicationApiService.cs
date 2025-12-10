using System.Diagnostics;
using System.Net.Http.Json;
using System.Text.Json;
using MauiGameLibrary.Configuration;
using WeCare.CoreLib.Models;
using WeCare.CoreLib.Models.DTOs;
using WeCareMauiApp.Intefaces;

namespace WeCareMauiApp.Services
{
    // Uses cached worker/customer context via IDataCacheService upstream; keeps focus on application submit.
    public class JobApplicationApiService : IJobApplicationApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ApplicationSettings _settings;
        private readonly JsonSerializerOptions _json = new()
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = false
        };

        public JobApplicationApiService(ApplicationSettings settings)
        {
#if DEBUG
            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = (m, c, ch, e) =>
                c != null && c.Issuer.Equals("CN=localhost") || e == System.Net.Security.SslPolicyErrors.None;
            _httpClient = new HttpClient(handler);
#else
            _httpClient = new HttpClient();
#endif
            _settings = settings;
        }

        public async Task<JobApplication?> CreateAsync(CreateJobApplicationDTO dto)
        {
            try
            {
                var uri = new Uri($"{_settings.ServiceUrl}JobApplications");
                var resp = await _httpClient.PostAsJsonAsync(uri, dto, _json);
                var content = await resp.Content.ReadAsStringAsync();
                Debug.WriteLine($"[JobApp] POST {uri} -> {resp.StatusCode}");
                if (!resp.IsSuccessStatusCode) return null;
                return JsonSerializer.Deserialize<JobApplication>(content, _json);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[JobApp] CreateAsync error: {ex}");
                return null;
            }
        }

        public async Task<List<JobApplication>> GetByJobIdAsync(int jobId)
        {
            try
            {
                var uri = new Uri($"{_settings.ServiceUrl}JobApplications/job/{jobId}");
                var resp = await _httpClient.GetAsync(uri);
                var content = await resp.Content.ReadAsStringAsync();
                Debug.WriteLine($"[JobApp] GET {uri} -> {resp.StatusCode}");
                if (!resp.IsSuccessStatusCode) return new();
                return JsonSerializer.Deserialize<List<JobApplication>>(content, _json) ?? new();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[JobApp] GetByJobIdAsync error: {ex}");
                return new();
            }
        }

        public async Task<bool> DeleteAsync(int applicationId)
        {
            try
            {
                var uri = new Uri($"{_settings.ServiceUrl}JobApplications/{applicationId}");
                var resp = await _httpClient.DeleteAsync(uri);
                Debug.WriteLine($"[JobApp] DELETE {uri} -> {resp.StatusCode}");
                return resp.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[JobApp] DeleteAsync error: {ex}");
                return false;
            }
        }
    }
}
