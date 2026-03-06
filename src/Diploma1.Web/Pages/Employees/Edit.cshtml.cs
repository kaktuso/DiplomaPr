using Diploma1.Application.DTO;
using Diploma1.Application.Interfaces;
using Diploma1.Domain.Enums;
using Diploma1.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class EditEmployeeModel : PageModel
{
    private readonly IEmployeeService _employeeService;
    private readonly IDepartmentService _departmentService;
    private readonly IWorkplaceService _workplaceService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly IConfiguration _configuration;

    public EditEmployeeModel(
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
    public EmployeeInput Input { get; set; } = new();

    public List<DepartmentDto> Departments { get; set; } = new();
    public List<WorkplaceDto> Workplaces { get; set; } = new();

    public class EmployeeInput
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? MiddleName { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public Guid DepartmentId { get; set; }
        public Guid WorkplaceId { get; set; }
        public string Role { get; set; } = "Employee";
        public string Login { get; set; } = string.Empty;
        public string? NewPassword { get; set; }
        public string OriginalEmail { get; set; } = string.Empty;
    }

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        if (!User.IsInRole("Administrator"))
            return Forbid();

        var e = await _employeeService.GetByIdAsync(id);
        if (e is null) return RedirectToPage("/Employees/Index");

        Departments = (await _departmentService.GetAllAsync()).ToList();
        Workplaces = (await _workplaceService.GetAllAsync()).ToList();

        Input = new EmployeeInput
        {
            Id = e.Id,
            FirstName = e.FirstName,
            LastName = e.LastName,
            MiddleName = e.MiddleName,
            Email = e.Email,
            Position = e.Position,
            DepartmentId = e.DepartmentId,
            WorkplaceId = e.WorkplaceId,
            Role = e.Role.ToString(),
            Login = e.Email,
            OriginalEmail = e.Email
        };

        var identityUser = await FindIdentityUserSafeAsync(e.Email);
        if (identityUser is not null)
        {
            Input.Login = identityUser.UserName ?? e.Email;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!User.IsInRole("Administrator"))
            return Forbid();

        var oldEmployee = await _employeeService.GetByIdAsync(Input.Id);
        var oldEmail = oldEmployee?.Email ?? Input.OriginalEmail;

        var dto = new EmployeeDto
        {
            Id = Input.Id,
            FirstName = Input.FirstName,
            LastName = Input.LastName,
            MiddleName = Input.MiddleName,
            Email = Input.Email,
            Position = Input.Position,
            DepartmentId = Input.DepartmentId,
            WorkplaceId = Input.WorkplaceId,
            Role = Enum.Parse<Role>(Input.Role)
        };

        await _employeeService.UpdateAsync(dto);
        await SyncIdentityAsync(oldEmail, Input.Email, Input.Login, Input.NewPassword, Input.Role);

        return RedirectToPage("/Employees/Index");
    }

    private async Task SyncIdentityAsync(string oldEmail, string newEmail, string login, string? newPassword, string role)
    {
        var user = await FindIdentityUserSafeAsync(oldEmail)
            ?? await FindIdentityUserSafeAsync(newEmail)
            ?? await _userManager.FindByNameAsync(login)
            ?? await _userManager.FindByNameAsync(oldEmail);

        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = string.IsNullOrWhiteSpace(login) ? newEmail : login,
                Email = newEmail,
                EmailConfirmed = true
            };

            var password = string.IsNullOrWhiteSpace(newPassword)
                ? (_configuration["Identity:DefaultUserPassword"] ?? "TempUser123!")
                : newPassword;

            var createResult = await _userManager.CreateAsync(user, password);
            if (!createResult.Succeeded)
                return;
        }
        else
        {
            user.Email = newEmail;
            user.UserName = string.IsNullOrWhiteSpace(login) ? newEmail : login;
            await _userManager.UpdateAsync(user);

            if (!string.IsNullOrWhiteSpace(newPassword))
            {
                if (await _userManager.HasPasswordAsync(user))
                {
                    var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                    await _userManager.ResetPasswordAsync(user, token, newPassword);
                }
                else
                {
                    await _userManager.AddPasswordAsync(user, newPassword);
                }
            }
        }

        if (!await _roleManager.RoleExistsAsync(role))
            await _roleManager.CreateAsync(new ApplicationRole { Name = role });

        var currentRoles = await _userManager.GetRolesAsync(user);
        if (currentRoles.Any() && !currentRoles.Contains(role))
            await _userManager.RemoveFromRolesAsync(user, currentRoles);

        if (!await _userManager.IsInRoleAsync(user, role))
            await _userManager.AddToRoleAsync(user, role);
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
