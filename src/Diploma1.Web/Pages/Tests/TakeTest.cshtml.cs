using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Diploma1.Application.Interfaces;
using Diploma1.Application.StoreModels;
using Diploma1.Application.DTO;
using Diploma1.Domain.Enums;
using Diploma1.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

public class TakeTestModel : PageModel
{
    private readonly IQuestionUseCaseService _questionUseCase;
    private readonly ITestResultStoreService _testResultStore;
    private readonly IEmployeeService _employeeService;
    private readonly IAttestationService _attestationService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ITestAttestationUseCaseService _testAttestationUseCase;

    public TakeTestModel(
        IQuestionUseCaseService questionUseCase,
        ITestResultStoreService testResultStore,
        IEmployeeService employeeService,
        IAttestationService attestationService,
        UserManager<ApplicationUser> userManager,
        ITestAttestationUseCaseService testAttestationUseCase)
    {
        _questionUseCase = questionUseCase;
        _testResultStore = testResultStore;
        _employeeService = employeeService;
        _attestationService = attestationService;
        _userManager = userManager;
        _testAttestationUseCase = testAttestationUseCase;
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
            AccessMessage = await GetRetakeLockMessageAsync(employee.Id)
                ?? "Тест недоступен: у вас нет назначенной активной аттестации.";
            return;
        }

        if (activeAttestation.Date.Date > DateTime.Today)
        {
            AccessMessage = $"Тест станет доступен с {activeAttestation.Date:dd.MM.yyyy}.";
            return;
        }

        Questions = _questionUseCase.GenerateRandomTest(10).ToList();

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
            AccessMessage = await GetRetakeLockMessageAsync(employee.Id)
                ?? "Тест недоступен: у вас нет назначенной активной аттестации.";
            return Page();
        }

        var questionsJson = TempData["Questions"] as string;
        if (questionsJson != null)
            Questions = System.Text.Json.JsonSerializer.Deserialize<List<QuestionDto>>(questionsJson) ?? new();

        var calc = _questionUseCase.CalculateResult(Questions, Answers);
        var correct = calc.Correct;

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

            var result = await _testAttestationUseCase.ApplyTestResultAsync(employee, Result.Correct, Result.Total);
            if (!result.IsSuccess)
            {
                InfoMessage = result.Error;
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

        employee ??= employees.FirstOrDefault(e => e.Role == Role.Employee);

        return employee;
    }

    private async Task<Diploma1.Application.DTO.AttestationDto?> GetActiveAttestationAsync(Guid employeeId)
    {
        var attestations = (await _attestationService.GetAllAsync())
            .Where(a => a.EmployeeId == employeeId)
            .OrderBy(a => a.Date)
            .ToList();

        var inProgress = attestations
            .Where(a => a.Status == AttestationStatus.InProgress)
            .OrderBy(a => a.Date)
            .FirstOrDefault();

        if (inProgress is not null)
            return inProgress;

        var failedForUnlock = attestations
            .Where(a => a.Status == AttestationStatus.Failed
                && a.NextAttemptDate.HasValue
                && a.NextAttemptDate.Value <= DateTime.UtcNow)
            .OrderBy(a => a.NextAttemptDate)
            .FirstOrDefault();

        if (failedForUnlock is not null)
        {
            failedForUnlock.Status = AttestationStatus.InProgress;
            failedForUnlock.NextAttemptDate = null;
            await _attestationService.UpdateAsync(failedForUnlock);
            return failedForUnlock;
        }

        return null;
    }

    private async Task<string?> GetRetakeLockMessageAsync(Guid employeeId)
    {
        var blockedRetake = (await _attestationService.GetAllAsync())
            .Where(a => a.EmployeeId == employeeId
                && a.Status == AttestationStatus.Failed
                && a.NextAttemptDate.HasValue
                && a.NextAttemptDate.Value > DateTime.UtcNow)
            .OrderBy(a => a.NextAttemptDate)
            .FirstOrDefault();

        if (blockedRetake is null)
            return null;

        return $"Тест временно заблокирован после несдачи. Автоматическая разблокировка: {blockedRetake.NextAttemptDate!.Value.ToLocalTime():dd.MM.yyyy HH:mm}.";
    }
}
