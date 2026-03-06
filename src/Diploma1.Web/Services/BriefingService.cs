using System.Net.Http.Json;
using Diploma1.Web.Models;

namespace Diploma1.Web.Services;

public class BriefingService
{
    private readonly HttpClient _http;
    public BriefingService(HttpClient http) => _http = http;

    public async Task<List<BriefingDto>> GetAllAsync()
        => await _http.GetFromJsonAsync<List<BriefingDto>>("api/briefings") ?? new();

    public async Task<BriefingDto?> GetByIdAsync(Guid id)
        => await _http.GetFromJsonAsync<BriefingDto>($"api/briefings/{id}");

    public async Task<bool> CreateAsync(BriefingDto dto)
    {
        var resp = await _http.PostAsJsonAsync("api/briefings", dto);
        return resp.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateAsync(BriefingDto dto)
    {
        var resp = await _http.PutAsJsonAsync($"api/briefings/{dto.Id}", dto);
        return resp.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var resp = await _http.DeleteAsync($"api/briefings/{id}");
        return resp.IsSuccessStatusCode;
    }
}
