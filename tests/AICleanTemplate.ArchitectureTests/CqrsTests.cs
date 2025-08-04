using AICleanTemplate.ArchitectureTests.Helpers;
using FluentAssertions;
using NetArchTest.Rules;

namespace AICleanTemplate.ArchitectureTests;

public class CqrsTests
{
    [Fact]
    public void CommandHandlers_ShouldResideInApplicationNamespace()
    {
        TestResult result = TypesNotIn.ApplicationLayer
            .ShouldNot()
            .HaveNameEndingWith("CommandHandler")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            because: "Command handlers should be in the Application layer");
    }

    [Fact]
    public void QueryHandlers_ShouldResideInApplicationNamespace()
    {
        TestResult result = TypesNotIn.ApplicationLayer
            .ShouldNot()
            .HaveNameEndingWith("QueryHandler")
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            because: "Query handlers should be in the Application layer");
    }

    [Fact]
    public void Commands_ShouldBeImmutable()
    {
        TestResult result = TypesIn.ApplicationLayer
            .That()
            .HaveNameEndingWith("Command")
            .Should()
            .BeImmutable()
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            because: "Commands should be immutable");
    }

    [Fact]
    public void Queries_ShouldBeImmutable()
    {
        TestResult result = TypesIn.ApplicationLayer
            .That()
            .HaveNameEndingWith("Query")
            .Should()
            .BeImmutable()
            .GetResult();

        result.IsSuccessful.Should().BeTrue(
            because: "Queries should be immutable");
    }
}
