using AICleanTemplate.ArchitectureTests.Helpers;
using FluentAssertions;
using NetArchTest.Rules;

namespace AICleanTemplate.ArchitectureTests;

public class SharedKernelTests
{
    [Fact]
    public void SharedKernel_ShouldNotHaveExternalDependencies()
    {
        TestResult result = TypesIn.SharedKernel
            .ShouldNot()
            .HaveDependencyOnAny(
                "Microsoft.EntityFrameworkCore",
                "System.Data",
                "Newtonsoft.Json",
                "Microsoft.AspNetCore",
                "Dapper",
                "System.Net.Http")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            because: "Core layer should not have external dependencies to maintain domain purity");
    }
}
