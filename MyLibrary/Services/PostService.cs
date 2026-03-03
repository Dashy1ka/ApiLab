using System.Net.Http;
using System.Net.Http.Json;
using MyLibrary.Models;

namespace MyLibrary.Services
{
    public class PostService : IPostService
    {
        private readonly HttpClient _httpClient;

        public PostService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("https://jsonplaceholder.typicode.com");
        }

        public async Task<Post> GetPostAsync(int id)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<Post>($"posts/{id}");
            }
            catch
            {
                throw new Exception("Ошибка при запросе");
            }
        }
    }
}