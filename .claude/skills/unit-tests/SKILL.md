---
name: unit-tests
description: Use this skill when asked to write, add, or fix unit tests for this project.
allowed-tools: Read, Grep, Bash, Glob
---


#### Test Project Setup

- Framework: **xUnit**
- Mocking: **Moq**
- HTTP controller testing: **Microsoft.AspNetCore.Mvc.Testing** (`WebApplicationFactory`)
- Test project name: `ExpenseTracker.Api.Tests` (sibling folder)
- Target framework: match `ExpenseTracker.Api.csproj` (currently .NET 10)

Minimal `.csproj` for the test project:
```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
    <IsPackable>false</IsPackable>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.*" />
    <PackageReference Include="xunit" Version="2.*" />
    <PackageReference Include="xunit.runner.visualstudio" Version="2.*" />
    <PackageReference Include="Moq" Version="4.*" />
    <PackageReference Include="Microsoft.AspNetCore.Mvc.Testing" Version="10.*" />
  </ItemGroup>
  <ItemGroup>
    <ProjectReference Include="..\ExpenseTracker.Api\ExpenseTracker.Api.csproj" />
  </ItemGroup>
</Project>
```

#### Test Naming

Use the pattern: `MethodName_Scenario_ExpectedResult`

```csharp
// Good
GetById_ExistingId_ReturnsOkWithExpense()
GetById_UnknownId_ReturnsNotFound()
Create_ValidRequest_ReturnsCreatedWithExpense()
Delete_ExistingId_ReturnsNoContent()
```

#### Controller Tests

Mock `IExpenseRepository` with Moq. Test HTTP status codes and response bodies.

```csharp
public class ExpensesControllerTests
{
    private readonly Mock<IExpenseRepository> _repo = new();
    private readonly ExpensesController _sut;

    public ExpensesControllerTests()
    {
        _sut = new ExpensesController(_repo.Object);
    }

    [Fact]
    public void GetById_ExistingId_ReturnsOkWithExpense()
    {
        var expense = new Expense { Name = "Coffee", Amount = 5m, Date = DateOnly.FromDateTime(DateTime.Today) };
        _repo.Setup(r => r.GetById(expense.Id)).Returns(expense);

        var result = _sut.GetById(expense.Id);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(expense, ok.Value);
    }

    [Fact]
    public void GetById_UnknownId_ReturnsNotFound()
    {
        _repo.Setup(r => r.GetById(It.IsAny<Guid>())).Returns((Expense?)null);

        var result = _sut.GetById(Guid.NewGuid());

        Assert.IsType<NotFoundResult>(result);
    }
}
```

#### Repository Tests

Test `InMemoryExpenseRepository` directly — no mocks needed.

```csharp
public class InMemoryExpenseRepositoryTests
{
    private readonly InMemoryExpenseRepository _sut = new();

    [Fact]
    public void Add_NewExpense_CanBeRetrievedById()
    {
        var expense = new Expense { Name = "Lunch", Amount = 12m, Date = DateOnly.FromDateTime(DateTime.Today) };

        _sut.Add(expense);

        Assert.Equal(expense, _sut.GetById(expense.Id));
    }

    [Fact]
    public void GetAll_ReturnsExpensesOrderedByDateDescending()
    {
        var old = new Expense { Name = "Old", Amount = 1m, Date = new DateOnly(2024, 1, 1) };
        var recent = new Expense { Name = "Recent", Amount = 2m, Date = new DateOnly(2025, 6, 1) };
        _sut.Add(old);
        _sut.Add(recent);

        var result = _sut.GetAll().ToList();

        Assert.Equal(recent.Id, result[0].Id);
    }
}
```

#### What to Cover

| Layer | Focus |
|-------|-------|
| `InMemoryExpenseRepository` | CRUD operations, filtering, date ordering, category grouping |
| `ExpensesController` | Status codes (200/201/204/404), response body shape, `CreatedAtAction` location header |
| `ExpenseAnalyticsController` | Summary calculation, category filter, date-range filter |
| `ApiKeyMiddleware` | Missing key → 401, wrong key → 401, correct key → passes through |

#### Conventions

- One test class per production class, in the same namespace with `Tests` suffix.
- Use `[Fact]` for single-case tests, `[Theory]` + `[InlineData]` for parameterised cases.
- Arrange / Act / Assert — one blank line between sections, no comments needed.
- Keep tests independent: never share mutable state between test methods.
- Assert the minimum required to prove the behaviour — avoid asserting internal implementation details.
