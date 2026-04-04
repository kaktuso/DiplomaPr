using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Diploma1.Web.TagHelpers;

/// <summary>
/// Tag Helper для отображения бейджа статуса аттестации.
/// Использование: &lt;attestation-status status="InProgress" /&gt;
/// </summary>
[HtmlTargetElement("attestation-status", Attributes = "status")]
public sealed class AttestationStatusTagHelper : TagHelper
{
    [HtmlAttributeName("status")]
    public string Status { get; set; } = "";

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "span";
        output.Attributes.SetAttribute("class", $"badge {GetBadgeClass()}");
        output.Content.SetContent(GetDisplayName());
    }

    private string GetBadgeClass() => Status switch
    {
        "NotStarted" => "bg-secondary",
        "InProgress" => "bg-primary",
        "Passed" => "bg-success",
        "Failed" => "bg-danger",
        "Expired" => "bg-warning text-dark",
        _ => "bg-secondary"
    };

    private string GetDisplayName() => Status switch
    {
        "NotStarted" => "Не начата",
        "InProgress" => "В процессе",
        "Passed" => "Пройдена",
        "Failed" => "Не пройдена",
        "Expired" => "Истекла",
        _ => Status
    };
}

/// <summary>
/// Tag Helper для отображения бейджа роли пользователя.
/// Использование: &lt;role-badge role="Administrator" /&gt;
/// </summary>
[HtmlTargetElement("role-badge", Attributes = "role")]
public sealed class RoleBadgeTagHelper : TagHelper
{
    [HtmlAttributeName("role")]
    public string Role { get; set; } = "";

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "span";
        output.Attributes.SetAttribute("class", $"badge {GetBadgeClass()}");
        output.Content.SetContent(GetDisplayName());
    }

    private string GetBadgeClass() => Role switch
    {
        "Administrator" => "bg-danger",
        "SafetyEngineer" => "bg-primary",
        "Doctor" => "bg-info",
        "Employee" => "bg-secondary",
        _ => "bg-light text-dark"
    };

    private string GetDisplayName() => Role switch
    {
        "Administrator" => "Администратор",
        "SafetyEngineer" => "Инженер ОТ",
        "Doctor" => "Врач",
        "Employee" => "Сотрудник",
        _ => Role
    };
}

/// <summary>
/// Tag Helper для отображения индикатора прогресса.
/// Использование: &lt;progress-bar value="75" max="100" color="success" /&gt;
/// </summary>
[HtmlTargetElement("progress-bar", Attributes = "value")]
public sealed class ProgressBarTagHelper : TagHelper
{
    [HtmlAttributeName("value")]
    public double Value { get; set; }

    [HtmlAttributeName("max")]
    public double Max { get; set; } = 100;

    [HtmlAttributeName("color")]
    public string Color { get; set; } = "primary";

    [HtmlAttributeName("show-label")]
    public bool ShowLabel { get; set; } = true;

    [HtmlAttributeName("height")]
    public int Height { get; set; } = 20;

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        var percentage = Max > 0 ? Math.Round(Value / Max * 100, 1) : 0;
        percentage = Math.Clamp(percentage, 0, 100);

        output.TagName = "div";
        output.Attributes.SetAttribute("class", "progress");
        output.Attributes.SetAttribute("style", $"height: {Height}px;");

        var label = ShowLabel ? $"{percentage}%" : "";
        output.Content.SetHtmlContent(
            $"<div class=\"progress-bar bg-{Color}\" role=\"progressbar\" " +
            $"style=\"width: {percentage}%\" " +
            $"aria-valuenow=\"{Value}\" aria-valuemin=\"0\" aria-valuemax=\"{Max}\">" +
            $"{label}</div>");
    }
}

/// <summary>
/// Tag Helper для отображения временного отрезка в человекочитаемом формате.
/// Использование: &lt;time-ago date="@Model.CreatedAt" /&gt;
/// </summary>
[HtmlTargetElement("time-ago", Attributes = "date")]
public sealed class TimeAgoTagHelper : TagHelper
{
    [HtmlAttributeName("date")]
    public DateTime Date { get; set; }

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "span";
        output.Attributes.SetAttribute("title", Date.ToString("dd.MM.yyyy HH:mm:ss"));
        output.Content.SetContent(FormatTimeAgo(Date));
    }

    private static string FormatTimeAgo(DateTime date)
    {
        var diff = DateTime.Now - date;

        if (diff.TotalSeconds < 60)
            return "только что";
        if (diff.TotalMinutes < 60)
            return $"{(int)diff.TotalMinutes} мин. назад";
        if (diff.TotalHours < 24)
            return $"{(int)diff.TotalHours} ч. назад";
        if (diff.TotalDays < 7)
            return $"{(int)diff.TotalDays} дн. назад";
        if (diff.TotalDays < 30)
            return $"{(int)(diff.TotalDays / 7)} нед. назад";
        if (diff.TotalDays < 365)
            return $"{(int)(diff.TotalDays / 30)} мес. назад";

        return date.ToString("dd.MM.yyyy");
    }
}

/// <summary>
/// Tag Helper для условного отображения контента на основе роли.
/// Использование: &lt;authorize-role roles="Administrator,SafetyEngineer"&gt;...&lt;/authorize-role&gt;
/// </summary>
[HtmlTargetElement("authorize-role", Attributes = "roles")]
public sealed class AuthorizeRoleTagHelper : TagHelper
{
    [HtmlAttributeName("roles")]
    public string Roles { get; set; } = "";

    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuthorizeRoleTagHelper(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = null; // Не рендерить обёртку

        var user = _httpContextAccessor.HttpContext?.User;
        if (user?.Identity?.IsAuthenticated != true)
        {
            output.SuppressOutput();
            return;
        }

        var allowedRoles = Roles.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var hasRole = allowedRoles.Any(role => user.IsInRole(role));

        if (!hasRole)
        {
            output.SuppressOutput();
        }
    }
}

/// <summary>
/// Tag Helper для отображения пустого состояния ("нет данных").
/// Использование: &lt;empty-state icon="inbox" message="Нет записей" show="@(items.Count == 0)" /&gt;
/// </summary>
[HtmlTargetElement("empty-state", Attributes = "show")]
public sealed class EmptyStateTagHelper : TagHelper
{
    [HtmlAttributeName("show")]
    public bool Show { get; set; }

    [HtmlAttributeName("icon")]
    public string Icon { get; set; } = "inbox";

    [HtmlAttributeName("message")]
    public string Message { get; set; } = "Нет данных для отображения.";

    [HtmlAttributeName("sub-message")]
    public string? SubMessage { get; set; }

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        if (!Show)
        {
            output.SuppressOutput();
            return;
        }

        output.TagName = "div";
        output.Attributes.SetAttribute("class", "text-center py-5");

        var html = $"<i class=\"bi bi-{Icon} display-4 text-muted\"></i>" +
                   $"<p class=\"mt-3 text-muted\">{Message}</p>";

        if (!string.IsNullOrWhiteSpace(SubMessage))
        {
            html += $"<p class=\"small text-muted\">{SubMessage}</p>";
        }

        output.Content.SetHtmlContent(html);
    }
}

/// <summary>
/// Tag Helper для отображения иконки с подсказкой.
/// Использование: &lt;tooltip-icon icon="info-circle" text="Подсказка" /&gt;
/// </summary>
[HtmlTargetElement("tooltip-icon", Attributes = "text")]
public sealed class TooltipIconTagHelper : TagHelper
{
    [HtmlAttributeName("icon")]
    public string Icon { get; set; } = "info-circle";

    [HtmlAttributeName("text")]
    public string Text { get; set; } = "";

    [HtmlAttributeName("color")]
    public string Color { get; set; } = "muted";

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "i";
        output.Attributes.SetAttribute("class", $"bi bi-{Icon} text-{Color}");
        output.Attributes.SetAttribute("data-bs-toggle", "tooltip");
        output.Attributes.SetAttribute("data-bs-placement", "top");
        output.Attributes.SetAttribute("title", Text);
    }
}
