# General Guidelines

- Testing strategy: Aim for 'testing diamond': a lot of 'System Tests', smaller amount of unit tests.

## Libraries

- Use XUnit for testing.
- Use NSubstitute for mocking.

# System Tests

- System tests mean tests that exercise the system through REST API, and/or other similar APIs.
- System tests reside in a single test project.
- System tests use real databse.
- Some mocking may be required, but should be avoided where possible
  - Examples of things that should be mocked: Email sending, LLM usage.
- If there are background services, these should not be running during the system tests. Background services' logic should be callable from the tests, simulating the background service being executed.
- System tests should aim to seed data through the external APIs
- Each test should start from an empty state. The test case is responsible for setting up the state (for example, adding data to database)

## Naming conventions

Format: `EndpointAndVerb_Scenario_ExpectedOutcome`

Examples:
- For endpoint `POST /api/jobs` :  `PostJobs_WithMissingTitle_ReturnsBadRequest()`
- For endpoint `GET /api/jobs/{id}` : `GetJobById_JobExists_ReturnsOkWithJobPayload()`
- For endpoint `DELETE /api/users/{id}` : `DeleteUser_UserIsReferencedByOrders_ReturnsConflict()`


# Unit tests

## What to unit test?

As test diamond is our goal, we aim to only unit test strategically:
- Business logic (in Domain project) should be extensively unit tested - especially Aggregate Roots
- Complex logic where good coverage 

## Naming Conventions

Format: `MethodToTest_Scenario_ExpectedOutcome`

Examples:
- For method `public bool IsPremium(User user)` : `IsPremium_UserHasRecentPurchase_ReturnsTrue()`
- For method `public void DeactivateUser(int userId)` : `DeactivateUser_UserNotFound_ThrowsUserNotFoundException()`


# Test Coding Practices

## General
- Use in-line comments for Arrange, Act, and Assert in each test case.

## Test Object Builders

The project uses the Builder pattern for creating test data with sensible defaults and fluent customization:

```csharp
// Simple with defaults
var jobPosting = new JobPostingBuilder().Build();

// Customized 
var jobPosting = new JobPostingBuilder()
    .WithListingItem(new JobListingItemBuilder()
        .WithTitle("Senior Software Engineer")
        .WithJobPostingSite("LinkedIn")
        .Build())
    .Build();
```

**Always use test object builders for creating test data.** This is the primary pattern for all test data creation - not a special case, but the standard approach.

Do not create helper methods like:
```csharp
var user = CreateValidUser("John", "Doe");
```

Always use builders instead:
```csharp
var user = new UserBuilder().WithFirstName("John").WithLastName("Doe").Build();
```

**Key principle: Only specify properties that are relevant to your test.** ("Assert only what you arrange"), if first name is asserted but last name is not, omit the irrelevant data (builder should use valid defaults):
```csharp
var user = new UserBuilder().WithFirstName("John").Build();
```

**Use builders for nested objects too.** When objects contain complex nested structures, use builders at every level:
```csharp
// Good - builders all the way down
.WithComplexProperty(
    new ComplexObjectBuilder().WithRelevantField("value").Build(),
    new ComplexObjectBuilder().WithDifferentField("other").Build()
)

// Avoid - mixing builders with manual construction
.WithComplexProperty(
    ("manual", new[] { "construction" }),
    ("makes", new[] { "tests", "harder", "to", "read" })
)
```