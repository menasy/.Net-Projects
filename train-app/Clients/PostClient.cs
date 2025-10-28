
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using train_app.Models.DTOs;

namespace train_app.Clients
{
    public class PostClient : IPostClient
    {
        private readonly HttpClient _client;
        
        public PostClient(HttpClient client)
        {
            _client = client;
            
            var baseUrl = Environment.GetEnvironmentVariable("BaseUrl") ?? "https://jsonplaceholder.typicode.com";
            _client.BaseAddress = new Uri(baseUrl);
            
        }

        public async Task<List<PostDto>> GetAllPostsAsync()
        {
            var response = await _client.GetAsync("/posts");
            response.EnsureSuccessStatusCode();
            var posts = await response.Content.ReadFromJsonAsync<List<PostDto>>();
            return posts ?? new List<PostDto>();
        }

        
    }
}
