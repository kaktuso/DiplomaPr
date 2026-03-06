using System.Net.Http.Json;
using Diploma1.Web.Models;

namespace Diploma1.Web.Services;

public class TestService
{
    private readonly HttpClient _http;
    public TestService(HttpClient http) => _http = http;

    public async Task<List<TestDto>> GetAllAsync()
        => await _http.GetFromJsonAsync<List<TestDto>>("api/tests") ?? new();

    public async Task<TestDto?> GetByIdAsync(Guid id)
        => await _http.GetFromJsonAsync<TestDto>($"api/tests/{id}");

    public async Task<bool> CreateAsync(TestDto dto)
    {
        var resp = await _http.PostAsJsonAsync("api/tests", dto);
        return resp.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateAsync(TestDto dto)
    {
        var resp = await _http.PutAsJsonAsync($"api/tests/{dto.Id}", dto);
        return resp.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var resp = await _http.DeleteAsync($"api/tests/{id}");
        return resp.IsSuccessStatusCode;
    }
}
