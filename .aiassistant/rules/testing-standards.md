---
applyTo: "Tests/**"
---
# Testing Standards

## Testing Philosophy

**Sociable Tests Over Solitary**: We prefer testing real collaborations. Use real database contexts (`SqliteInMemoryDatabase`), real mappers, and real validation. Only mock external boundaries (HTTP clients, authorizers, handlers in integration tests).

**Coverage**: Assume all code paths should be tested. We don't aim for 100% coverage, but focus on behavior verification over implementation details.

---

## Testing Stack

- **Test Framework**: xUnit with `[Fact]` and `[Theory]`
- **Assertions**: Awesome Assertions, which is a fork of FluentAssertions
- **Mocking**: NSubstitute (only for external dependencies)
- **Test Data**: Bogus via custom `EntityFakerFactory` and `DtoFakerFactory`
- **Database**: `SqliteInMemoryDatabase` for handler tests
- **HTTP**: Flurl for integration tests

---

## Structure & Organization

Tests mirror feature structure: `Tests/Features/{Feature}/V{N}/` with controller tests at root, handler/validator/mapper tests in `Commands/` or `Queries/` subfolders.

---

## Test Data & Fakers

**Prefer fakers over manual construction** for complex objects:

```csharp
// Good - using faker factory
private static EntityFakerFactory Fakes => new();

var items = Fakes.CustomExerciseFaker()
    .WithTenantId(tenantId)
    .Generate(10);

// Also acceptable - explicit values when testing specific scenarios
var request = new CreateRequest
{
    Id = Guid.NewGuid(),
    Name = "Specific Test Value",
};
```

**Faker patterns**: Use `EntityFakerFactory` for entities, `DtoFakerFactory` for DTOs. Fakers provide realistic randomized data and fluent builder methods like `.WithTenantId()`.

---

## Mocking with NSubstitute

**Only mock external boundaries** - handlers in controller tests, authorizers, external services:

```csharp
// Returns simple value
GetService<IPractitionerAuthorizer>()
    .HasPermissionAsync(tenantId, UserAccessType.Write)
    .Returns(AuthorizationResult.Authorized());

// Returns task
GetService<IRequestHandler<Command>>()
    .Handle(Arg.Any<Command>(), Arg.Any<CancellationToken>())
    .Returns(Task.CompletedTask);

// Throws exception
GetService<IRequestHandler<Command>>()
    .Handle(Arg.Any<Command>(), Arg.Any<CancellationToken>())
    .Throws(new ConflictEntityException("Message"));
```

---

## Controller Tests (Integration)

**Key Pattern**: Mock dependencies via `ConfigureTestServices`, prefer integration-style tests for simpler scenarios, mock for complex scenarios or when testing specific status codes.

```csharp
public class FeatureControllerTests : ApiFactory<ControllerStartup>
{
    public FeatureControllerTests(ITestOutputHelper? testOutputHelper) 
        : base(testOutputHelper, TimeProvider.System) { }

    protected override void ConfigureTestServices(IServiceCollection services)
    {
        services.AddValdFluentValidation();
        services.AddValdMediatR();
        services.AddOrReplaceWithMock<IRequestHandler<Command>>();
    }

    public class OperationName(ITestOutputHelper? testOutputHelper) 
        : FeatureControllerTests(testOutputHelper)
    {
        [Ticket("12345")]
        [Fact]
        public async Task UserDoesntHaveAccessToTenant_Returns403Forbidden()
        {
            GetService<IPractitionerAuthorizer>()
                .HasPermissionAsync(tenantId, UserAccessType.Write)
                .Returns(AuthorizationResult.NotAuthorized("DENIED"));
            
            var response = await CreateAuthenticatedClient()
                .Request("/v1/resource")
                .AllowAnyHttpStatus()  // REQUIRED
                .PostJsonAsync(request);
            
            response.StatusCode.ShouldBe(StatusCodes.Status403Forbidden);
        }
    }
}
```

**Coverage Required**: One test per potential status code (401, 400, 403, 404, 409, 2xx).

---

## Handler Tests (Unit)

**Key Pattern**: Use `SqliteInMemoryDatabase` with real DbContex **avoid mocking the database**.

```csharp
public class ListHandlerTests
{
    private readonly ListHandler _handler;
    private readonly DataContext _setupContext;

    public ListHandlerTests()
    {
        var database = new SqliteInMemoryDatabase();
        var mapper = new MapperConfiguration(cfg => cfg.AddProfile<ListMapper>()).CreateMapper();
        
        _setupContext = database.GetContext<DataContext>();
        _handler = new ListHandler(database.GetContext<DataContext>(), mapper);
    }

    private static EntityFakerFactory Fakes => new();

    [Ticket("12345")]
    [Fact]
    public async Task When_DataExists_Returns_Items()
    {
        var items = Fakes.ItemFaker().WithTenantId(tenantId).Generate(10);
        _setupContext.Items.AddRange(items);
        await _setupContext.SaveChangesAsync();

        var result = await _handler.Handle(query, CancellationToken.None);

        result.Items.Length.ShouldBe(10);
    }
}
```

---

## Validator Tests

Use `FluentValidation.TestHelper`:

```csharp
public class CreateValidatorTests
{
    private readonly CreateValidator _validator = new();

    [Ticket("12345")]
    [Fact]
    public void When_NameIsEmpty_Should_HaveValidationError()
    {
        var result = _validator.TestValidate(new CreateCommand { Name = "" });
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }
}
```

---

## Mapper Tests

```csharp
public class OperationMapperTests
{
    [Ticket("12345")]
    [Fact]
    public void ConfigurationIsValid() =>
        new MapperConfiguration(c => c.AddProfile<OperationMapper>())
            .AssertConfigurationIsValid();
}
```

---

## Required Standards

| Rule | Detail                                                                                             |
|------|----------------------------------------------------------------------------------------------------|
| **Naming** | Strong preference to Given_When_Then patterns and similar variants, clear test objective is a must |
| **Ticket Attribute** | `[Ticket("xxxxx")]` on every test method                                                           |
| **Assertions** | Use Awesome Assertions                                                                             |
| **HTTP Tests** | Always use `.AllowAnyHttpStatus()`                                                                 |
| **Nested Classes** | Use primary constructor syntax for controller test operations                                      |

---

## Anti-Patterns

❌ Mocking the database in handler tests  
❌ Missing `AllowAnyHttpStatus()` in controller tests  
❌ Missing `[Ticket]` attribute  
❌ Using `Assert.*` instead of Awesome Assertions

---
