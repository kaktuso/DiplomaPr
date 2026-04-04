using Microsoft.AspNetCore.Authorization;

namespace Diploma1.Web.Authorization;

/// <summary>
/// Названия политик авторизации.
/// </summary>
public static class PolicyNames
{
    /// <summary>
    /// Доступ только для администраторов.
    /// </summary>
    public const string AdminOnly = "AdminOnly";

    /// <summary>
    /// Доступ для инженеров по ОТ и администраторов.
    /// </summary>
    public const string EngineerOrAdmin = "EngineerOrAdmin";

    /// <summary>
    /// Доступ для врачей и администраторов.
    /// </summary>
    public const string DoctorOrAdmin = "DoctorOrAdmin";

    /// <summary>
    /// Доступ для инженеров, врачей и администраторов (управляющий персонал).
    /// </summary>
    public const string ManagementStaff = "ManagementStaff";

    /// <summary>
    /// Доступ для просмотра статистики и отчётов.
    /// </summary>
    public const string CanViewStatistics = "CanViewStatistics";

    /// <summary>
    /// Доступ для управления аттестациями.
    /// </summary>
    public const string CanManageAttestations = "CanManageAttestations";

    /// <summary>
    /// Доступ для управления инструктажами.
    /// </summary>
    public const string CanManageBriefings = "CanManageBriefings";

    /// <summary>
    /// Доступ для управления медкомиссиями.
    /// </summary>
    public const string CanManageMedicalCommissions = "CanManageMedicalCommissions";

    /// <summary>
    /// Доступ для управления инвентаризациями СИЗ.
    /// </summary>
    public const string CanManagePpeInventory = "CanManagePpeInventory";

    /// <summary>
    /// Доступ для просмотра журнала аудита.
    /// </summary>
    public const string CanViewAuditLog = "CanViewAuditLog";

    /// <summary>
    /// Доступ для загрузки нормативных документов.
    /// </summary>
    public const string CanUploadDocuments = "CanUploadDocuments";

    /// <summary>
    /// Доступ для управления вопросами тестирования.
    /// </summary>
    public const string CanManageQuestions = "CanManageQuestions";
}

/// <summary>
/// Требование авторизации: пользователь должен иметь одну из указанных ролей.
/// </summary>
public sealed class HasAnyRoleRequirement : IAuthorizationRequirement
{
    public IReadOnlyList<string> AllowedRoles { get; }

    public HasAnyRoleRequirement(params string[] allowedRoles)
    {
        AllowedRoles = allowedRoles;
    }
}

/// <summary>
/// Обработчик требования HasAnyRoleRequirement.
/// </summary>
public sealed class HasAnyRoleHandler : AuthorizationHandler<HasAnyRoleRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        HasAnyRoleRequirement requirement)
    {
        if (context.User.Identity?.IsAuthenticated != true)
        {
            return Task.CompletedTask;
        }

        foreach (var role in requirement.AllowedRoles)
        {
            if (context.User.IsInRole(role))
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }
        }

        return Task.CompletedTask;
    }
}

/// <summary>
/// Требование авторизации: пользователь должен быть владельцем ресурса ИЛИ иметь административную роль.
/// </summary>
public sealed class ResourceOwnerOrAdminRequirement : IAuthorizationRequirement
{
    /// <summary>
    /// Claim-тип, содержащий email пользователя (для сравнения с владельцем ресурса).
    /// </summary>
    public string EmailClaimType { get; }

    public ResourceOwnerOrAdminRequirement(string emailClaimType = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress")
    {
        EmailClaimType = emailClaimType;
    }
}

/// <summary>
/// Контекст ресурса для проверки владения.
/// </summary>
public sealed class OwnedResource
{
    /// <summary>
    /// Email владельца ресурса.
    /// </summary>
    public string OwnerEmail { get; }

    public OwnedResource(string ownerEmail)
    {
        OwnerEmail = ownerEmail;
    }
}

/// <summary>
/// Обработчик требования ResourceOwnerOrAdminRequirement.
/// </summary>
public sealed class ResourceOwnerOrAdminHandler : AuthorizationHandler<ResourceOwnerOrAdminRequirement, OwnedResource>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        ResourceOwnerOrAdminRequirement requirement,
        OwnedResource resource)
    {
        if (context.User.Identity?.IsAuthenticated != true)
            return Task.CompletedTask;

        // Администраторы имеют доступ ко всем ресурсам
        if (context.User.IsInRole("Administrator"))
        {
            context.Succeed(requirement);
            return Task.CompletedTask;
        }

        // Проверяем, является ли пользователь владельцем ресурса
        var userEmail = context.User.FindFirst(requirement.EmailClaimType)?.Value;

        if (!string.IsNullOrWhiteSpace(userEmail) &&
            string.Equals(userEmail, resource.OwnerEmail, StringComparison.OrdinalIgnoreCase))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}

/// <summary>
/// Требование: пользователь имеет доступ к мониторингу (может создавать записи).
/// </summary>
public sealed class CanCreateMonitoringRecordRequirement : IAuthorizationRequirement
{
}

/// <summary>
/// Обработчик: любой аутентифицированный пользователь может создавать записи мониторинга.
/// </summary>
public sealed class CanCreateMonitoringRecordHandler : AuthorizationHandler<CanCreateMonitoringRecordRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        CanCreateMonitoringRecordRequirement requirement)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}

/// <summary>
/// Требование: пользователь может подтверждать участие в инструктажах/инвентаризациях.
/// </summary>
public sealed class CanConfirmParticipationRequirement : IAuthorizationRequirement
{
}

/// <summary>
/// Обработчик: любой аутентифицированный пользователь может подтверждать участие.
/// </summary>
public sealed class CanConfirmParticipationHandler : AuthorizationHandler<CanConfirmParticipationRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        CanConfirmParticipationRequirement requirement)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
