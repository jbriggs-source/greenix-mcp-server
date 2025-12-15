# Contributing to Greenix MCP Server

Thank you for your interest in contributing! This document provides guidelines and best practices for development.

## 🔄 Development Workflow

### 1. Branch Strategy

We use a feature branch workflow:

```bash
# Create a new feature branch from master
git checkout master
git pull origin master
git checkout -b feature/your-feature-name

# Make changes...

# Commit with descriptive messages
git add .
git commit -m "Add GetTicketInfo tool with validation"

# Push and create PR
git push -u origin feature/your-feature-name
gh pr create --title "Add GetTicketInfo tool" --body "Description of changes"
```

### Branch Naming Conventions

- `feature/` - New features or enhancements
- `fix/` - Bug fixes
- `docs/` - Documentation updates
- `refactor/` - Code refactoring
- `test/` - Test additions or updates

### 2. Zero-Regression Policy

**CRITICAL**: We maintain a strict zero-regression policy.

#### Before Making Changes

1. **Run baseline tests**:
   ```bash
   dotnet test
   ```
   All tests must pass ✅

2. **Create new tests** for your changes:
   ```csharp
   [Fact]
   public async Task GetTicketInfo_ShouldReturnTicket_WhenValidId()
   {
       // Arrange
       var service = new MockTicketService();

       // Act
       var result = await TicketTools.GetTicketInfo(123, service);

       // Assert
       Assert.True(result.success);
   }
   ```

3. **Make your changes**

4. **Run ALL tests again**:
   ```bash
   dotnet test --verbosity detailed
   ```
   All tests must still pass ✅

## 📋 Code Standards

### C# Style Guide

Follow [Microsoft's C# Coding Conventions](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions):

```csharp
// ✅ Good
public class CustomerTools
{
    public static async Task<object> GetCustomerInfo(int customerId, ICustomerService service)
    {
        if (customerId <= 0)
        {
            return new { success = false, error = "Invalid ID" };
        }

        return await service.GetCustomerByIdAsync(customerId);
    }
}

// ❌ Bad
public class customerTools {
    public static async Task<object> getcustomerinfo(int customerID, ICustomerService svc) {
        if(customerID<=0) return new{success=false,error="Invalid ID"};
        return await svc.GetCustomerByIdAsync(customerID);
    }
}
```

### Documentation Requirements

All public APIs must have XML documentation:

```csharp
/// <summary>
/// Retrieves customer information by ID.
/// </summary>
/// <param name="customerId">The unique customer identifier.</param>
/// <param name="service">The customer service implementation.</param>
/// <returns>Customer details or error message.</returns>
[McpServerTool]
[Description("Get detailed customer information by ID")]
public static async Task<object> GetCustomerInfo(
    [Description("Customer ID to look up")] int customerId,
    ICustomerService service)
{
    // Implementation
}
```

### MCP Tool Best Practices

#### ✅ DO

- **Validate all inputs**:
  ```csharp
  if (customerId <= 0)
      return new { success = false, error = "Invalid customer ID" };
  ```

- **Use descriptive parameter names**:
  ```csharp
  [Description("Maximum number of results (1-100)")] int limit
  ```

- **Return consistent response format**:
  ```csharp
  return new
  {
      success = true,
      data = result,
      count = items.Count
  };
  ```

- **Handle errors gracefully**:
  ```csharp
  try
  {
      // Logic
  }
  catch (Exception)
  {
      return new
      {
          success = false,
          error = "An error occurred. Please try again."
      };
  }
  ```

#### ❌ DON'T

- **Don't expose stack traces**:
  ```csharp
  // ❌ Bad
  catch (Exception ex)
  {
      return new { error = ex.ToString() };  // Exposes internals!
  }
  ```

- **Don't hardcode credentials**:
  ```csharp
  // ❌ Bad
  var connectionString = "Server=prod;User=admin;Password=secret123";

  // ✅ Good
  var connectionString = configuration.GetConnectionString("GreenixDatabase");
  ```

- **Don't return internal system data**:
  ```csharp
  // ❌ Bad
  return new { customer, _internalId, _systemFlags };

  // ✅ Good
  return new { customer };
  ```

## 🔐 Security Requirements

### Input Validation Checklist

For every tool parameter:

- [ ] Type validation (built-in with C# types)
- [ ] Range validation (e.g., `> 0`, `<= 100`)
- [ ] Length validation (for strings)
- [ ] Format validation (for emails, phones, etc.)
- [ ] SQL injection prevention (use parameterized queries)

### Output Sanitization Checklist

Before returning data:

- [ ] Remove internal IDs not needed by AI
- [ ] Remove system metadata
- [ ] Remove sensitive fields (SSN, credit cards, etc.)
- [ ] Format dates consistently (`yyyy-MM-dd`)
- [ ] Round monetary values appropriately

## 🧪 Testing Guidelines

### Test File Organization

```
Greenix.McpServer.Tests/
├── McpServerBaselineTests.cs      # Smoke tests
├── Services/
│   ├── CustomerServiceTests.cs    # Service unit tests
│   └── TicketServiceTests.cs
└── Tools/
    ├── CustomerToolsTests.cs      # Tool integration tests
    └── TicketToolsTests.cs
```

### Writing Good Tests

```csharp
public class CustomerToolsTests
{
    [Fact]
    public async Task GetCustomerInfo_ReturnsError_WhenCustomerIdIsZero()
    {
        // Arrange
        var mockService = new Mock<ICustomerService>();

        // Act
        var result = await CustomerTools.GetCustomerInfo(0, mockService.Object);

        // Assert
        var data = Assert.IsType<object>(result);
        // Additional assertions...
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-100)]
    [InlineData(0)]
    public async Task GetCustomerInfo_ReturnsError_WhenCustomerIdIsInvalid(int invalidId)
    {
        // Test multiple invalid values
    }
}
```

## 📦 Pull Request Process

### PR Checklist

Before submitting a PR, ensure:

- [ ] Code builds without warnings: `dotnet build`
- [ ] All tests pass: `dotnet test`
- [ ] New tests added for new functionality
- [ ] XML documentation added for public APIs
- [ ] No hardcoded credentials or secrets
- [ ] No console output or debug statements
- [ ] ARCHITECTURE.md updated if adding major components
- [ ] README.md updated if adding new tools

### PR Template

```markdown
## Description
Brief description of changes

## Type of Change
- [ ] New tool
- [ ] Bug fix
- [ ] Enhancement
- [ ] Documentation
- [ ] Refactoring

## Testing
- [ ] Baseline tests pass
- [ ] New tests added and passing
- [ ] Manual testing completed

## Security Considerations
- [ ] Input validation implemented
- [ ] Error messages sanitized
- [ ] No sensitive data exposure

## Checklist
- [ ] Code follows style guidelines
- [ ] XML documentation added
- [ ] Tests pass
- [ ] No hardcoded credentials
```

### Code Review Process

1. **Automated Checks** (future):
   - Build validation
   - Test execution
   - Code coverage
   - Security scanning

2. **Manual Review**:
   - Code quality
   - Security implications
   - Test coverage
   - Documentation

3. **Approval**: Requires 1 reviewer approval

4. **Merge**: Squash and merge to keep history clean

## 🐛 Bug Reports

### Template

```markdown
**Describe the bug**
Clear description of the issue

**To Reproduce**
Steps to reproduce:
1. Call tool with params...
2. See error...

**Expected behavior**
What should happen

**Actual behavior**
What actually happens

**Environment**
- .NET Version: 10.0.x
- MCP SDK Version: 0.5.0-preview.1
- OS: macOS/Windows/Linux

**Logs**
```
[Paste relevant logs]
```

**Additional context**
Any other relevant information
```

## 💡 Feature Requests

### Template

```markdown
**Feature Description**
What tool or capability are you proposing?

**Use Case**
Why is this needed? What problem does it solve?

**Proposed Implementation**
How should this work? API design?

**Alternatives Considered**
What other approaches were considered?

**Additional Context**
Any other relevant information
```

## 🔍 Code of Conduct

- **Be respectful** in all interactions
- **Focus on the code**, not the person
- **Provide constructive feedback**
- **Accept constructive criticism**
- **Collaborate openly**

## 📚 Resources

- [MCP Documentation](https://modelcontextprotocol.io)
- [MCP C# SDK Repo](https://github.com/modelcontextprotocol/csharp-sdk)
- [.NET Documentation](https://learn.microsoft.com/en-us/dotnet/)
- [C# Coding Conventions](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions)

## ❓ Questions?

- Open a GitHub Issue with the `question` label
- Reach out to the Greenix Development Team

---

Happy coding! 🚀
