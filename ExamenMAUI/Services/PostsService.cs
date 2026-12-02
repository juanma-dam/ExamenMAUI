using ExamenMAUI.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace ExamenMAUI.Services
{
    public class PostsService : IPostService
    {
        private readonly HttpClient _httpClient;

        private readonly JsonSerializerOptions _jsonOptions;

        private const string BaseUrl = "https://jsonplaceholder.typicode.com/posts";

        public PostsService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        public async Task<List<Post>> GetPostsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync(BaseUrl);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<List<Post>>(content, _jsonOptions) ?? new List<Post>();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al obtener posts: {ex.Message}");
            }

            return new List<Post>();

        }
        public async Task<bool> DeletePostAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync(BaseUrl + "/" + id.ToString());
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al borrar el coche: {ex.Message}");
                return false;
            }

        }
    }
}
