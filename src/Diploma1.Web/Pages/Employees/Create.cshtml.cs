using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Diploma1.Application.Interfaces;
using Diploma1.Application.DTO;
using Diploma1.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

public class CreateEmployeeModel : PageModel
{
    private readonly IEmployeeService _employeeService;
    private readonly IDepartmentService _departmentService;
    private readonly IWorkplaceService _workplaceService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly IConfiguration _configuration;

    public CreateEmployeeModel(
        IEmployeeService employeeService,
        IDepartmentService departmentService,
        IWorkplaceService workplaceService,
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager,
        IConfiguration configuration)
    {
        _employeeService = employeeService;
        _departmentService = departmentService;
        _workplaceService = workplaceService;
        _userManager = userManager;
        _roleManager = roleManager;
        _configuration = configuration;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();
    public List<DepartmentDto> Departments { get; set; } = new();
    public List<WorkplaceDto> Workplaces { get; set; } = new();

    public class InputModel
    {
        [Required]
        [RegularExpression(@"^[^\d]+$", ErrorMessage = "Имя не должно содержать цифры")]
        public string FirstName { get; set; } = "";

        [Required]
        [RegularExpression(@"^[^\d]+$", ErrorMessage = "Фамилия не должна содержать цифры")]
        public string LastName { get; set; } = "";

        [RegularExpression(@"^[^\d]*$", ErrorMessage = "Отчество не должно содержать цифры")]
        public string? MiddleName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";

        public string Login { get; set; } = "";
        public string Password { get; set; } = "";

        [Required]
        public string Position { get; set; } = "";

        [Required(ErrorMessage = "Выберите отдел")]
        public Guid? DepartmentId { get; set; }

        [Required(ErrorMessage = "Выберите рабочее место")]
        public Guid? WorkplaceId { get; set; }

        [Required]
        public string Role { get; set; } = "Employee";
    }

    public async Task OnGetAsync()
    {
        Departments = (await _departmentService.GetAllAsync()).ToList();
        Workplaces = (await _workplaceService.GetAllAsync()).ToList();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await OnGetAsync();
            return Page();
        }

        var allEmployees = (await _employeeService.GetAllAsync()).ToList();
        if (allEmployees.Any(x => string.Equals(x.Email, Input.Email, StringComparison.OrdinalIgnoreCase)))
        {
            ModelState.AddModelError("Input.Email", "Пользователь с таким email уже существует.");
            await OnGetAsync();
            return Page();
        }

        if (!string.IsNullOrWhiteSpace(Input.Login))
        {
            var existingLoginUser = await _userManager.FindByNameAsync(Input.Login);
            if (existingLoginUser is not null)
            {
                ModelState.AddModelError("Input.Login", "Этот логин уже занят.");
                await OnGetAsync();
                return Page();
            }
        }

        var departments = (await _departmentService.GetAllAsync()).ToList();
        var workplaces = (await _workplaceService.GetAllAsync()).ToList();

        if (!Input.DepartmentId.HasValue || departments.All(d => d.Id != Input.DepartmentId.Value))
        {
            ModelState.AddModelError("Input.DepartmentId", "Отдел не найден.");
            await OnGetAsync();
            return Page();
        }

        if (!Input.WorkplaceId.HasValue || workplaces.All(w => w.Id != Input.WorkplaceId.Value))
        {
            ModelState.AddModelError("Input.WorkplaceId", "Рабочее место не найдено.");
            await OnGetAsync();
            return Page();
        }

        var selectedWorkplace = workplaces.First(w => w.Id == Input.WorkplaceId.Value);
        if (selectedWorkplace.DepartmentId != Input.DepartmentId.Value)
        {
            ModelState.AddModelError("Input.WorkplaceId", "Рабочее место не относится к выбранному отделу.");
            await OnGetAsync();
            return Page();
        }

        if (allEmployees.Any(x => x.WorkplaceId == Input.WorkplaceId.Value))
        {
            ModelState.AddModelError("Input.WorkplaceId", "Это рабочее место уже занято.");
            await OnGetAsync();
            return Page();
        }

        var dto = new EmployeeDto
        {
            FirstName = Input.FirstName,
            LastName = Input.LastName,
            MiddleName = Input.MiddleName,
            Email = Input.Email,
            Position = Input.Position,
            DepartmentId = Input.DepartmentId.Value,
            WorkplaceId = Input.WorkplaceId.Value,
            Role = Enum.Parse<Diploma1.Domain.Enums.Role>(Input.Role)
        };

        await _employeeService.CreateAsync(dto);

        await EnsureIdentityUserAsync(Input.Email, Input.Role, Input.Password, Input.Login);

        return RedirectToPage("/Employees/Index");
    }

    private async Task EnsureIdentityUserAsync(string email, string role, string? password, string? login)
    {
        var existingByEmail = await FindIdentityUserSafeAsync(email);
        var user = existingByEmail
            ?? await _userManager.FindByNameAsync(email)
            ?? (!string.IsNullOrWhiteSpace(login) ? await _userManager.FindByNameAsync(login) : null);

        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = string.IsNullOrWhiteSpace(login) ? email : login,
                Email = email,
                EmailConfirmed = true
            };

            var defaultPassword = string.IsNullOrWhiteSpace(password)
                ? (_configuration["Identity:DefaultUserPassword"] ?? "TempUser123!")
                : password;
            var createResult = await _userManager.CreateAsync(user, defaultPassword);
            if (!createResult.Succeeded)
                return;
        }
        else if (!string.IsNullOrWhiteSpace(login) && !string.Equals(user.UserName, login, StringComparison.OrdinalIgnoreCase))
        {
            user.UserName = login;
            await _userManager.UpdateAsync(user);
        }
        else if (!string.IsNullOrWhiteSpace(password))
        {
            if (await _userManager.HasPasswordAsync(user))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                await _userManager.ResetPasswordAsync(user, token, password);
            }
            else
            {
                await _userManager.AddPasswordAsync(user, password);
            }
        }

        if (!await _roleManager.RoleExistsAsync(role))
        {
            await _roleManager.CreateAsync(new ApplicationRole { Name = role });
        }

        var currentRoles = await _userManager.GetRolesAsync(user);
        if (currentRoles.Any() && !currentRoles.Contains(role))
        {
            await _userManager.RemoveFromRolesAsync(user, currentRoles);
        }

        if (!await _userManager.IsInRoleAsync(user, role))
        {
            await _userManager.AddToRoleAsync(user, role);
        }
    }

    private async Task<ApplicationUser?> FindIdentityUserSafeAsync(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return null;

        var normalized = _userManager.NormalizeEmail(email);
        return await _userManager.Users
            .Where(u => u.NormalizedEmail == normalized)
            .OrderBy(u => u.Id)
            .FirstOrDefaultAsync();
    }
}
