using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Diploma1.Application.Interfaces;
using Diploma1.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using System.ComponentModel.DataAnnotations;

public class CreateMonitoringModel : PageModel
{
    private readonly IMonitoringUseCaseService _useCase;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IConfiguration _config;
    public CreateMonitoringModel(
        IMonitoringUseCaseService useCase,
        UserManager<ApplicationUser> userManager,
        IConfiguration config)
    {
        _useCase = useCase;
        _userManager = userManager;
        _config = config;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();
    public string? ValidationMessage { get; set; }

    public class InputModel
    {
        [Range(0, double.MaxValue, ErrorMessage = "Значение не может быть отрицательным")]
        public double Temperature { get; set; }
        [Range(0, double.MaxValue, ErrorMessage = "Значение не может быть отрицательным")]
        public double Illumination { get; set; }
        [Range(0, double.MaxValue, ErrorMessage = "Значение не может быть отрицательным")]
        public double Noise { get; set; }
        [Range(0, double.MaxValue, ErrorMessage = "Значение не может быть отрицательным")]
        public double Humidity { get; set; }
        public string? HazardFactors { get; set; }
    }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        var minTemp = _config.GetValue<double>("BelarusNorms:MinTemperature");
        var maxTemp = _config.GetValue<double>("BelarusNorms:MaxTemperature");
        var minIllum = _config.GetValue<double>("BelarusNorms:MinIllumination");
        var maxNoise = _config.GetValue<double>("BelarusNorms:MaxNoise");
        var minHum = _config.GetValue<double>("BelarusNorms:MinHumidity");
        var maxHum = _config.GetValue<double>("BelarusNorms:MaxHumidity");
        var currentUser = await _userManager.GetUserAsync(User);

        var result = await _useCase.CreateRecordAsync(
            Input.Temperature,
            Input.Illumination,
            Input.Noise,
            Input.Humidity,
            Input.HazardFactors,
            minTemp,
            maxTemp,
            minIllum,
            maxNoise,
            minHum,
            maxHum,
            currentUser?.Email);

        if (!result.IsSuccess)
        {
            ValidationMessage = result.Error ?? "Не удалось сохранить запись мониторинга.";
            return Page();
        }

        return RedirectToPage("/Monitoring/Index");
    }
}
