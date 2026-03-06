using System.Net.Http.Json;
using Diploma1.Web.Models;

namespace Diploma1.Web.Services;

public class RegulatoryDocumentService
{
    private readonly HttpClient _http;
    public RegulatoryDocumentService(HttpClient http) => _http = http;

    public async Task<List<RegulatoryDocumentDto>> GetAllAsync()
        => await _http.GetFromJsonAsync<List<RegulatoryDocumentDto>>("api/documents") ?? new();

    public async Task<RegulatoryDocumentDto?> GetByIdAsync(Guid id)
        => await _http.GetFromJsonAsync<RegulatoryDocumentDto>($"api/documents/{id}");

    public async Task<bool> CreateAsync(RegulatoryDocumentDto dto)
    {
        var resp = await _http.PostAsJsonAsync("api/documents", dto);
        return resp.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateAsync(RegulatoryDocumentDto dto)
    {
        var resp = await _http.PutAsJsonAsync($"api/documents/{dto.Id}", dto);
        return resp.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var resp = await _http.DeleteAsync($"api/documents/{id}");
        return resp.IsSuccessStatusCode;
    }
}
