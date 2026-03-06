using System.Net.Http.Json;
using Diploma1.Web.Models;

namespace Diploma1.Web.Services;

public class AttestationService
{
    private readonly HttpClient _http;
    public AttestationService(HttpClient http) => _http = http;

    public async Task<List<AttestationDto>> GetAllAsync()
        => await _http.GetFromJsonAsync<List<AttestationDto>>("api/attestations") ?? new();

    public async Task<AttestationDto?> GetByIdAsync(Guid id)
        => await _http.GetFromJsonAsync<AttestationDto>($"api/attestations/{id}");

    public async Task<bool> CreateAsync(AttestationDto dto)
    {
        var resp = await _http.PostAsJsonAsync("api/attestations", dto);
        return resp.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateAsync(AttestationDto dto)
    {
        var resp = await _http.PutAsJsonAsync($"api/attestations/{dto.Id}", dto);
        return resp.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var resp = await _http.DeleteAsync($"api/attestations/{id}");
        return resp.IsSuccessStatusCode;
    }
}
