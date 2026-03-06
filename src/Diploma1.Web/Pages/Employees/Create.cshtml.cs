using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Diploma1.Application.Interfaces;
using Diploma1.Application.DTO;
using Diploma1.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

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
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string? MiddleName { get; set; }
        public string Email { get; set; } = "";
        public string Login { get; set; } = "";
        public string Password { get; set; } = "";
        public string Position { get; set; } = "";
        public Guid? DepartmentId { get; set; }
        public Guid? WorkplaceId { get; set; }
        public string Role { get; set; } = "Employee";
    }

    public async Task OnGetAsync()
    {
        Departments = (await _departmentService.GetAllAsync()).ToList();
        Workplaces = (await _workplaceService.GetAllAsync()).ToList();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(Input.Email))
        {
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
            DepartmentId = Input.DepartmentId ?? Guid.Empty,
            WorkplaceId = Input.WorkplaceId ?? Guid.Empty,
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
