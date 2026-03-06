using Diploma1.Web.Services;
using Diploma1.Application.Interfaces;
using Diploma1.Domain.Enums;
using Diploma1.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

public class CertificatesIndexModel : PageModel
{
    private readonly CertificateStoreService _store;
    private readonly IEmployeeService _employeeService;
    private readonly NotificationService _notificationService;
    private readonly UserManager<ApplicationUser> _userManager;

    public CertificatesIndexModel(CertificateStoreService store, IEmployeeService employeeService, NotificationService notificationService, UserManager<ApplicationUser> userManager)
    {
        _store = store;
        _employeeService = employeeService;
        _notificationService = notificationService;
        _userManager = userManager;
    }

    [BindProperty]
    public CertificateInput Input { get; set; } = new();

    [BindProperty]
    public IFormFile? Upload { get; set; }

    public IReadOnlyList<CertificateItem> Items { get; set; } = Array.Empty<CertificateItem>();

    public class CertificateInput
    {
        [Required]
        public string Title { get; set; } = string.Empty;
        [Required]
        public string Comment { get; set; } = string.Empty;
        public DateTime? ExpiryDate { get; set; }
    }

    public void OnGet()
    {
        Items = _store.GetAll();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (User.IsInRole("Administrator") || User.IsInRole("SafetyEngineer"))
            return Forbid();

        if (!ModelState.IsValid)
        {
            Items = _store.GetAll();
            return Page();
        }

        byte[] content = Array.Empty<byte>();
        var fileName = string.Empty;
        var contentType = string.Empty;
        if (Upload is { Length: > 0 })
        {
            await using var ms = new MemoryStream();
            await Upload.CopyToAsync(ms);
            content = ms.ToArray();
            fileName = Upload.FileName;
            contentType = Upload.ContentType;
        }

        _store.Add(new CertificateItem
        {
            EmployeeUserName = User.Identity?.Name ?? "unknown",
            EmployeeEmail = (await _userManager.GetUserAsync(User))?.Email ?? string.Empty,
            Title = Input.Title,
            Comment = Input.Comment,
            Status = "Отправлено",
            ExpiryDate = Input.ExpiryDate,
            FileContent = content,
            FileName = fileName,
            ContentType = contentType
        });

        var engineers = (await _employeeService.GetAllAsync())
            .Where(x => x.Role == Role.SafetyEngineer || x.Role == Role.Administrator)
            .Select(x => x.Email)
            .Distinct()
            .ToList();

        foreach (var email in engineers)
        {
            await _notificationService.SendAsync(email, "Новая справка", $"Пользователь {User.Identity?.Name} отправил новую справку: {Input.Title}");
        }

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostApproveAsync(Guid id)
    {
        if (!(User.IsInRole("Administrator") || User.IsInRole("SafetyEngineer")))
            return Forbid();

        if (_store.SetStatus(id, "Подтверждена"))
        {
            var item = _store.GetAll().FirstOrDefault(x => x.Id == id);
            if (item is not null)
            {
                var to = item.EmployeeEmail;
                await _notificationService.SendAsync(to, "Справка подтверждена", $"Ваша справка '{item.Title}' подтверждена инженером.");
            }
        }

        return RedirectToPage();
    }

    public IActionResult OnGetDownload(Guid id)
    {
        var item = _store.GetAll().FirstOrDefault(x => x.Id == id);
        if (item is null || item.FileContent.Length == 0)
            return NotFound();

        return File(item.FileContent, string.IsNullOrWhiteSpace(item.ContentType) ? "application/octet-stream" : item.ContentType, item.FileName);
    }
}
