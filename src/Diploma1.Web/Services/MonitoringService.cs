using System.Net.Http.Json;
using Diploma1.Web.Models;

namespace Diploma1.Web.Services;

public class MonitoringService
{
    private readonly HttpClient _http;
    public MonitoringService(HttpClient http) => _http = http;

    public async Task<List<MonitoringRecordDto>> GetAllAsync()
        => await _http.GetFromJsonAsync<List<MonitoringRecordDto>>("api/monitoring") ?? new();

    public async Task<MonitoringRecordDto?> GetByIdAsync(Guid id)
        => await _http.GetFromJsonAsync<MonitoringRecordDto>($"api/monitoring/{id}");

    public async Task<bool> CreateAsync(MonitoringRecordDto dto)
    {
        var resp = await _http.PostAsJsonAsync("api/monitoring", dto);
        return resp.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateAsync(MonitoringRecordDto dto)
    {
        var resp = await _http.PutAsJsonAsync($"api/monitoring/{dto.Id}", dto);
        return resp.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var resp = await _http.DeleteAsync($"api/monitoring/{id}");
        return resp.IsSuccessStatusCode;
    }
}
