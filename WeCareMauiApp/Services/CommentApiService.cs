using MauiGameLibrary.Configuration;
using System.Diagnostics;
using System.Text;
using System.Text.Json;
using WeCare.CoreLib.Models;
using WeCare.CoreLib.Models.DTOs;
using WeCareMauiApp.Intefaces;

namespace WeCareMauiApp.Services
{
  public class CommentApiService : ICommentApiService
  {
  private readonly HttpClient _httpClient;
   private readonly ApplicationSettings _applicationSettings;

  private JsonSerializerOptions _jsonSerializerOptions = new JsonSerializerOptions
     {
     PropertyNameCaseInsensitive = true,
            WriteIndented = true
        };

        public CommentApiService(ApplicationSettings applicationSettings)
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

public async Task<List<Comment>> GetAllCommentsAsync()
  {
            string baseUrl = _applicationSettings.ServiceUrl;
     Uri uri = new Uri($"{baseUrl}Comments");

       Debug.WriteLine($"Making API call to: {uri}");

      try
     {
  HttpResponseMessage response = await _httpClient.GetAsync(uri);
 Debug.WriteLine($"API Response Status: {response.StatusCode}");

  if (response.IsSuccessStatusCode)
         {
   string content = await response.Content.ReadAsStringAsync();
        List<Comment>? comments = JsonSerializer.Deserialize<List<Comment>>(content, _jsonSerializerOptions);
            return comments ?? new List<Comment>();
        }
    }
   catch (Exception ex)
     {
      Debug.WriteLine($"Exception in GetAllCommentsAsync: {ex.Message}");
        }

  return new List<Comment>();
        }

  public async Task<Comment?> GetCommentByIdAsync(int commentId)
   {
  string baseUrl = _applicationSettings.ServiceUrl;
     Uri uri = new Uri($"{baseUrl}Comments/{commentId}");

            Debug.WriteLine($"Making API call to: {uri}");

     try
        {
  HttpResponseMessage response = await _httpClient.GetAsync(uri);
     Debug.WriteLine($"API Response Status: {response.StatusCode}");

   if (response.IsSuccessStatusCode)
 {
        string content = await response.Content.ReadAsStringAsync();
     Comment? comment = JsonSerializer.Deserialize<Comment>(content, _jsonSerializerOptions);
      return comment;
      }
        }
   catch (Exception ex)
  {
       Debug.WriteLine($"Exception in GetCommentByIdAsync: {ex.Message}");
   }

  return null;
        }

   public async Task<List<Comment>> GetCommentsByReviewIdAsync(int reviewId)
   {
        string baseUrl = _applicationSettings.ServiceUrl;
      Uri uri = new Uri($"{baseUrl}Comments/Review/{reviewId}");

      Debug.WriteLine($"Making API call to: {uri}");

      try
     {
        HttpResponseMessage response = await _httpClient.GetAsync(uri);
      Debug.WriteLine($"API Response Status: {response.StatusCode}");

if (response.IsSuccessStatusCode)
{
       string content = await response.Content.ReadAsStringAsync();
      List<Comment>? comments = JsonSerializer.Deserialize<List<Comment>>(content, _jsonSerializerOptions);
    return comments ?? new List<Comment>();
            }
        }
       catch (Exception ex)
    {
    Debug.WriteLine($"Exception in GetCommentsByReviewIdAsync: {ex.Message}");
       }

        return new List<Comment>();
        }

    public async Task<Comment> CreateCommentAsync(Comment comment)
        {
string baseUrl = _applicationSettings.ServiceUrl;
        Uri uri = new Uri($"{baseUrl}Comments");

    try
         {
        var json = JsonSerializer.Serialize(comment, _jsonSerializerOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync(uri, content);
    
       if (response.IsSuccessStatusCode)
        {
      string responseContent = await response.Content.ReadAsStringAsync();
  return JsonSerializer.Deserialize<Comment>(responseContent, _jsonSerializerOptions) ?? comment;
      }
     }
     catch (Exception ex)
     {
  Debug.WriteLine($"Exception in CreateCommentAsync: {ex.Message}");
   }

      return comment;
        }

  public async Task<Comment> UpdateCommentAsync(Comment comment)
 {
  string baseUrl = _applicationSettings.ServiceUrl;
      Uri uri = new Uri($"{baseUrl}Comments/{comment.CommentId}");

    try
        {
        var json = JsonSerializer.Serialize(comment, _jsonSerializerOptions);
  var content = new StringContent(json, Encoding.UTF8, "application/json");

 var response = await _httpClient.PutAsync(uri, content);
        
    if (response.IsSuccessStatusCode)
         {
            string responseContent = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<Comment>(responseContent, _jsonSerializerOptions) ?? comment;
       }
   }
      catch (Exception ex)
      {
       Debug.WriteLine($"Exception in UpdateCommentAsync: {ex.Message}");
        }

      return comment;
      }

     public async Task<bool> DeleteCommentAsync(int commentId)
  {
        string baseUrl = _applicationSettings.ServiceUrl;
        Uri uri = new Uri($"{baseUrl}Comments/{commentId}");

     try
  {
        HttpResponseMessage response = await _httpClient.DeleteAsync(uri);
        return response.IsSuccessStatusCode;
    }
        catch (Exception ex)
    {
      Debug.WriteLine($"Exception in DeleteCommentAsync: {ex.Message}");
      return false;
        }
  }
        public async Task<List<WorkerComment>> GetCommentsByWorkerIdAsync(int workerId)
   {
   string baseUrl = _applicationSettings.ServiceUrl;
    Uri uri = new Uri($"{baseUrl}Comments/Worker/{workerId}");

Debug.WriteLine($"Making API call to: {uri}");

      try
      {
   HttpResponseMessage response = await _httpClient.GetAsync(uri);
 Debug.WriteLine($"API Response Status: {response.StatusCode}");

      if (response.IsSuccessStatusCode)
     {
  string content = await response.Content.ReadAsStringAsync();
List<WorkerComment>? comments = JsonSerializer.Deserialize<List<WorkerComment>>(content, _jsonSerializerOptions);
  return comments ?? new List<WorkerComment>();
     }
     }
   catch (Exception ex)
{
    Debug.WriteLine($"Exception in GetCommentsByWorkerIdAsync: {ex.Message}");
     }

  return new List<WorkerComment>();
      }

      public async Task<List<ReviewCommentDTO>> GetReviewCommentsByWorkerIdAsync(int workerId)
   {
   string baseUrl = _applicationSettings.ServiceUrl;
    Uri uri = new Uri($"{baseUrl}Comments/Worker/{workerId}");

      Debug.WriteLine($"Making API call to: {uri}");

      try
    {
        HttpResponseMessage response = await _httpClient.GetAsync(uri);
        Debug.WriteLine($"API Response Status: {response.StatusCode}");

      if (response.IsSuccessStatusCode)
     {
  string content = await response.Content.ReadAsStringAsync();
  List<ReviewCommentDTO>? comments = JsonSerializer.Deserialize<List<ReviewCommentDTO>>(content, _jsonSerializerOptions);
  return comments ?? new List<ReviewCommentDTO>();
     }
     }
   catch (Exception ex)
{
    Debug.WriteLine($"Exception in GetReviewCommentsByWorkerIdAsync: {ex.Message}");
     }

  return new List<ReviewCommentDTO>();
      }
   }

    // Model class to match the SQL query structure for worker comments
     public class WorkerComment
     {
        public int BookingId { get; set; }
    public int WorkerId { get; set; }
        public double Rating { get; set; }
     public string CommentText { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
        }
}