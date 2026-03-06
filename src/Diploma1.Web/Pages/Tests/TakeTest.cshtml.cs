using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Diploma1.Application.Interfaces;
using Diploma1.Domain.Enums;
using Diploma1.Web.Models;
using Diploma1.Web.Services;
using Diploma1.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

public class TakeTestModel : PageModel
{
    private readonly QuestionStoreService _questionStore;
    private readonly TestResultStoreService _testResultStore;
    private readonly IEmployeeService _employeeService;
    private readonly IAttestationService _attestationService;
    private readonly NotificationService _notificationService;
    private readonly UserManager<ApplicationUser> _userManager;

    public TakeTestModel(
        QuestionStoreService questionStore,
        TestResultStoreService testResultStore,
        IEmployeeService employeeService,
        IAttestationService attestationService,
        NotificationService notificationService,
        UserManager<ApplicationUser> userManager)
    {
        _questionStore = questionStore;
        _testResultStore = testResultStore;
        _employeeService = employeeService;
        _attestationService = attestationService;
        _notificationService = notificationService;
        _userManager = userManager;
    }

    public List<QuestionDto> Questions { get; set; } = new();
    [BindProperty]
    public List<string> Answers { get; set; } = new();
    public TestResult? Result { get; set; }
    public string? InfoMessage { get; set; }
    public string? AccessMessage { get; set; }

    public class TestResult
    {
        public int Correct { get; set; }
        public int Total { get; set; }
    }

    public async Task OnGetAsync()
    {
        var employee = await ResolveCurrentEmployeeAsync();
        if (employee is null)
        {
            AccessMessage = "Тест недоступен: учетная запись не связана с сотрудником.";
            return;
        }

        var activeAttestation = await GetActiveAttestationAsync(employee.Id);
        if (activeAttestation is null)
        {
            AccessMessage = "Тест недоступен: у вас нет назначенной активной аттестации.";
            return;
        }

        if (activeAttestation.Date.Date > DateTime.UtcNow.Date)
        {
            AccessMessage = $"Тест станет доступен с {activeAttestation.Date:dd.MM.yyyy}.";
            return;
        }

        var allQuestions = _questionStore.GetAll().ToList();

        // Случайно выбираем 10
        var rnd = new Random();
        Questions = allQuestions.OrderBy(x => rnd.Next()).Take(10).ToList();

        TempData["Questions"] = System.Text.Json.JsonSerializer.Serialize(Questions);
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var employee = await ResolveCurrentEmployeeAsync();
        if (employee is null)
        {
            AccessMessage = "Тест недоступен: учетная запись не связана с сотрудником.";
            return Page();
        }

        var activeAttestation = await GetActiveAttestationAsync(employee.Id);
        if (activeAttestation is null)
        {
            AccessMessage = "Тест недоступен: у вас нет назначенной активной аттестации.";
            return Page();
        }

        var questionsJson = TempData["Questions"] as string;
        if (questionsJson != null)
            Questions = System.Text.Json.JsonSerializer.Deserialize<List<QuestionDto>>(questionsJson) ?? new();

        int correct = 0;
        for (int i = 0; i < Questions.Count && i < Answers.Count; i++)
        {
            if (Answers[i]?.Trim().Equals(Questions[i].CorrectAnswer, StringComparison.OrdinalIgnoreCase) == true)
                correct++;
        }

        Result = new TestResult { Correct = correct, Total = Questions.Count };

        if (employee is not null)
        {
            _testResultStore.Add(new TestResultItem
            {
                EmployeeId = employee.Id,
                UserName = User.Identity?.Name ?? employee.Email,
                Correct = correct,
                Total = Questions.Count,
                Date = DateTime.UtcNow
            });

            var employeeAttestations = (await _attestationService.GetAllAsync())
                .Where(a => a.EmployeeId == employee.Id && a.Status == AttestationStatus.InProgress)
                .ToList();

            foreach (var attestation in employeeAttestations)
            {
                if (Result.Correct * 100 / Math.Max(1, Result.Total) >= 70)
                {
                    attestation.Status = AttestationStatus.Passed;
                    attestation.NextAttemptDate = null;
                }
                else
                {
                    attestation.Status = AttestationStatus.Failed;
                    attestation.NextAttemptDate = DateTime.UtcNow.AddDays(15);
                }

                await _attestationService.UpdateAsync(attestation);

                var engineers = (await _employeeService.GetAllAsync())
                    .Where(e => e.Role == Role.SafetyEngineer || e.Role == Role.Administrator)
                    .Select(e => e.Email)
                    .Distinct()
                    .ToList();

                foreach (var engineerEmail in engineers)
                {
                    await _notificationService.SendAsync(
                        engineerEmail,
                        "Результат тестирования сотрудника",
                        $"Сотрудник {employee.FirstName} {employee.LastName} завершил тест: {Result.Correct}/{Result.Total} ({(Result.Correct * 100 / Math.Max(1, Result.Total))}%).");
                }
            }
        }
        else
        {
            InfoMessage = "Результат теста сохранен, но сотрудник не сопоставлен с учетной записью. Обновление статуса аттестации не выполнено.";
        }

        return Page();
    }

    private async Task<Diploma1.Application.DTO.EmployeeDto?> ResolveCurrentEmployeeAsync()
    {
        var currentUser = await _userManager.GetUserAsync(User);
        var email = currentUser?.Email;
        var employees = (await _employeeService.GetAllAsync()).ToList();

        var employee = employees.FirstOrDefault(e =>
            !string.IsNullOrWhiteSpace(email) &&
            string.Equals(e.Email, email, StringComparison.OrdinalIgnoreCase));

        employee ??= employees.FirstOrDefault(e =>
            string.Equals(e.Email, User.Identity?.Name, StringComparison.OrdinalIgnoreCase));

        return employee;
    }

    private async Task<Diploma1.Application.DTO.AttestationDto?> GetActiveAttestationAsync(Guid employeeId)
    {
        var attestations = (await _attestationService.GetAllAsync())
            .Where(a => a.EmployeeId == employeeId && a.Status == AttestationStatus.InProgress)
            .OrderBy(a => a.Date)
            .ToList();

        return attestations.FirstOrDefault();
    }
}
