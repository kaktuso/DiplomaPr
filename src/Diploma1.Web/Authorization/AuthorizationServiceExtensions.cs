using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace Diploma1.Web.Authorization;

/// <summary>
/// Расширения для регистрации политик авторизации и обработчиков.
/// </summary>
public static class AuthorizationServiceExtensions
{
    /// <summary>
    /// Регистрирует все обработчики авторизации в контейнере DI.
    /// </summary>
    public static IServiceCollection AddCustomAuthorizationHandlers(this IServiceCollection services)
    {
        services.AddSingleton<IAuthorizationHandler, HasAnyRoleHandler>();
        services.AddSingleton<IAuthorizationHandler, ResourceOwnerOrAdminHandler>();
        services.AddSingleton<IAuthorizationHandler, CanCreateMonitoringRecordHandler>();
        services.AddSingleton<IAuthorizationHandler, CanConfirmParticipationHandler>();

        return services;
    }

    /// <summary>
    /// Регистрирует все политики авторизации.
    /// </summary>
    public static AuthorizationOptions AddCustomPolicies(this AuthorizationOptions options)
    {
        options.AddPolicy(PolicyNames.AdminOnly, policy =>
            policy.AddRequirements(new HasAnyRoleRequirement("Administrator")));

        options.AddPolicy(PolicyNames.EngineerOrAdmin, policy =>
            policy.AddRequirements(new HasAnyRoleRequirement("Administrator", "SafetyEngineer")));

        options.AddPolicy(PolicyNames.DoctorOrAdmin, policy =>
            policy.AddRequirements(new HasAnyRoleRequirement("Administrator", "Doctor")));

        options.AddPolicy(PolicyNames.ManagementStaff, policy =>
            policy.AddRequirements(new HasAnyRoleRequirement("Administrator", "SafetyEngineer", "Doctor")));

        options.AddPolicy(PolicyNames.CanViewStatistics, policy =>
            policy.AddRequirements(new HasAnyRoleRequirement("Administrator", "SafetyEngineer")));

        options.AddPolicy(PolicyNames.CanManageAttestations, policy =>
            policy.AddRequirements(new HasAnyRoleRequirement("Administrator", "SafetyEngineer")));

        options.AddPolicy(PolicyNames.CanManageBriefings, policy =>
            policy.AddRequirements(new HasAnyRoleRequirement("Administrator", "SafetyEngineer")));

        options.AddPolicy(PolicyNames.CanManageMedicalCommissions, policy =>
            policy.AddRequirements(new HasAnyRoleRequirement("Administrator", "SafetyEngineer", "Doctor")));

        options.AddPolicy(PolicyNames.CanManagePpeInventory, policy =>
            policy.AddRequirements(new HasAnyRoleRequirement("Administrator", "SafetyEngineer")));

        options.AddPolicy(PolicyNames.CanViewAuditLog, policy =>
            policy.AddRequirements(new HasAnyRoleRequirement("Administrator")));

        options.AddPolicy(PolicyNames.CanUploadDocuments, policy =>
            policy.AddRequirements(new HasAnyRoleRequirement("Administrator", "SafetyEngineer")));

        options.AddPolicy(PolicyNames.CanManageQuestions, policy =>
            policy.AddRequirements(new HasAnyRoleRequirement("Administrator", "SafetyEngineer")));

        return options;
    }
}
