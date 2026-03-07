using NetArchTest.Rules;
using Xunit;

namespace Diploma1.ArchitectureTests;

public class LayerDependencyTests
{
    private static string BuildMessage(IEnumerable<string>? failingTypeNames)
        => failingTypeNames is null ? string.Empty : string.Join(Environment.NewLine, failingTypeNames);

    [Fact]
    public void Domain_Should_Not_Depend_On_Application_Infrastructure_Web()
    {
        var result = Types.InAssembly(typeof(Diploma1.Domain.Entities.Employee).Assembly)
            .ShouldNot()
            .HaveDependencyOnAny("Diploma1.Application", "Diploma1.Infrastructure", "Diploma1.Web")
            .GetResult();

        Assert.True(result.IsSuccessful, BuildMessage(result.FailingTypeNames));
    }

    [Fact]
    public void Application_Should_Not_Depend_On_Infrastructure_Or_Web()
    {
        var result = Types.InAssembly(typeof(Diploma1.Application.DTO.EmployeeDto).Assembly)
            .ShouldNot()
            .HaveDependencyOnAny("Diploma1.Infrastructure", "Diploma1.Web")
            .GetResult();

        Assert.True(result.IsSuccessful, BuildMessage(result.FailingTypeNames));
    }

    [Fact]
    public void Infrastructure_Should_Not_Depend_On_Web()
    {
        var result = Types.InAssembly(typeof(Diploma1.Infrastructure.Persistence.AppDbContext).Assembly)
            .ShouldNot()
            .HaveDependencyOn("Diploma1.Web")
            .GetResult();

        Assert.True(result.IsSuccessful, BuildMessage(result.FailingTypeNames));
    }
}
