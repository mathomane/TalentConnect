using MauiGameLibrary.Configuration;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using WeCare.CoreLib.Models;
using WeCareMauiApp.Intefaces;

namespace WeCareMauiApp.Services
{
    public class CustomerApiService : ICustomerService
    {
        
        private readonly HttpClient _httpClient;
        private ApplicationSettings _applicationSettings;

        private JsonSerializerOptions _jsonSerializerOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true, // Handles case mismatches between API and model
            WriteIndented = true
        };
       

        public CustomerApiService(ApplicationSettings applicationSettings)
        {
            //To be removed to Services
#if DEBUG
            HttpClientHandler insecureHandler = GetInsecureHandler();
            _httpClient = new HttpClient(insecureHandler);
#else
            _httpClient = new HttpClient();
#endif
            _applicationSettings = applicationSettings;

            Debug.WriteLine($"CustomerSelectionViewModel initialized");
            Debug.WriteLine($"ServiceUrl: {_applicationSettings.ServiceUrl}");
            Debug.WriteLine($"ServerName: {_applicationSettings.ServerName}");
            Debug.WriteLine($"Port: {_applicationSettings.Port}");
            //End To be removed to Services
        }

        //To be removed to Services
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

        public async Task<List<Customer>> GetAllCustomersAsync()
        {
            // Create correct URI pointing to the customers API endpoint
            string baseUrl = _applicationSettings.ServiceUrl;
            Uri uri = new Uri($"{baseUrl}Customers");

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

                    List<Customer>? customers = JsonSerializer.Deserialize<List<Customer>>(content, _jsonSerializerOptions);

                    Debug.WriteLine($"Deserialized {customers?.Count ?? 0} customers");
                    return customers ?? new List<Customer>();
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
                Debug.WriteLine($"Exception in GetAllCustomersAsync: {ex.Message}");
                Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
            }

            return new List<Customer>();
        }

        public async Task<Customer?> GetCustomerByIdAsync(int customerId)
        {
            // Create correct URI pointing to the specific customer API endpoint
            string baseUrl = _applicationSettings.ServiceUrl;
            Uri uri = new Uri($"{baseUrl}Customers/{customerId}");

            Debug.WriteLine($"Making API call to get customer by ID: {uri}");

            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(uri);

                Debug.WriteLine($"API Response Status: {response.StatusCode}");

                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();
                    Debug.WriteLine($"API Response Content Length: {content.Length}");
                    Debug.WriteLine($"API Response Content: {content}");

                    Customer? customer = JsonSerializer.Deserialize<Customer>(content, _jsonSerializerOptions);

                    Debug.WriteLine($"Deserialized customer: {customer?.FirstName} {customer?.LastName}");
                    return customer;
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
                Debug.WriteLine($"Exception in GetCustomerByIdAsync: {ex.Message}");
                Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
            }

            return null;
        }

        public async Task<Customer?> UpdateCustomerAsync(Customer customer)
        {
            string baseUrl = _applicationSettings.ServiceUrl;
            Uri uri = new Uri($"{baseUrl}Customers/{customer.CustomerId}");

            Debug.WriteLine($"Making API call to update customer: {uri}");
            Debug.WriteLine($"Customer Data: Name={customer.FirstName} {customer.LastName}, HasImage={customer.ImageData != null}");

            try
            {
                string jsonContent = JsonSerializer.Serialize(customer, _jsonSerializerOptions);
                StringContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                
                HttpResponseMessage response = await _httpClient.PutAsync(uri, content);

                Debug.WriteLine($"API Response Status: {response.StatusCode}");

                if (response.IsSuccessStatusCode)
                {
                    string responseContent = await response.Content.ReadAsStringAsync();
                    Debug.WriteLine($"API Response: Customer updated successfully");

                    Customer? updatedCustomer = JsonSerializer.Deserialize<Customer>(responseContent, _jsonSerializerOptions);
                    return updatedCustomer;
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
                Debug.WriteLine($"Exception in UpdateCustomerAsync: {ex.Message}");
                Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
            }

            return null;
        }

    }
}
