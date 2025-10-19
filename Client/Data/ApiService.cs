using System.Net.Http.Json;
using Shared.Models;
using static System.Net.WebRequestMethods;
namespace Client.Data
{
    public class ApiService
    {
        private readonly HttpClient http;
        public ApiService(HttpClient http)
        { this.http = http; }
    
    public async Task<List<ThreadPost>> GetThreads()
        {
            var response = await http.GetFromJsonAsync<List<ThreadPost>>("/api/threads");
            return response ?? new List<ThreadPost>();
        }
        public async Task <ThreadPost?> GetThread(int id)
        {
            var response = await http.GetFromJsonAsync<ThreadPost>($"/api/threads/{id}");
            return response;
        }
        public async Task<string> AddComment(int threadId, string author, string text)
        {
            var data = new { Author = author, Text = text };
            var response = await http.PostAsJsonAsync($"/api/threads/{threadId}/messages", data);
            return await response.Content.ReadAsStringAsync();
        }
        public async Task<string> AddThread(string title, string? url, string? text, string author)
        {
            var data = new { Title = title, Url = url, Text = text, Author = author };
            var response = await http.PostAsJsonAsync("/api/threads", data);
            return await response.Content.ReadAsStringAsync();
        }
        public async Task<string> VoteThread(int id, bool upvote)
        {
            var response = await http.PostAsJsonAsync($"/api/threads/{id}/vote", upvote);
            return await response.Content.ReadAsStringAsync();
        }
        public async Task<string> VoteMessage(int id, bool upvote)
        {
            var response = await http.PostAsJsonAsync($"/api/messages/{id}/vote", upvote);
            return await response.Content.ReadAsStringAsync();
        }



    }
}
