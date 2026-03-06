using System.Net.Http.Json;
using Diploma1.Web.Models;

namespace Diploma1.Web.Services;

public class CertificateService
{
    private readonly HttpClient _http;
    public CertificateService(HttpClient http) => _http = http;

    public async Task<List<CertificateDto>> GetAllAsync()
        => await _http.GetFromJsonAsync<List<CertificateDto>>("api/certificates") ?? new();

    public async Task<CertificateDto?> GetByIdAsync(Guid id)
        => await _http.GetFromJsonAsync<CertificateDto>($"api/certificates/{id}");

    public async Task<bool> CreateAsync(CertificateDto dto)
    {
        var resp = await _http.PostAsJsonAsync("api/certificates", dto);
        return resp.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateAsync(CertificateDto dto)
    {
        var resp = await _http.PutAsJsonAsync($"api/certificates/{dto.Id}", dto);
        return resp.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var resp = await _http.DeleteAsync($"api/certificates/{id}");
        return resp.IsSuccessStatusCode;
    }
}
