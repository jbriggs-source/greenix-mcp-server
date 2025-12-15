# MCP C# SDK Insights & Learnings

This document captures key insights gained from working with the official MCP C# SDK.

## 🔑 Key SDK Features

### 1. Attribute-Based Tool Registration

The SDK uses a declarative approach via attributes:

```csharp
[McpServerToolType]  // Marks class as containing tools
public class CustomerTools
{
    [McpServerTool]  // Marks method as an MCP tool
    [Description("Description shown to AI")]  // System.ComponentModel
    public static async Task<object> GetCustomerInfo(
        [Description("Parameter description")] int customerId,
        ICustomerService service)  // Automatically injected!
    {
        return new { success = true, data = ... };
    }
}
```

**Benefits**:
- ✅ Zero boilerplate - no manual registration
- ✅ Type-safe - compile-time checking
- ✅ Self-documenting - descriptions in code
- ✅ DI-friendly - automatic service injection

### 2. Automatic Tool Discovery

The SDK scans assemblies for decorated methods:

```csharp
builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();  // 🔍 Scans for [McpServerTool]
```

This finds **all** methods with `[McpServerTool]` attribute automatically!

### 3. Built-in Dependency Injection

Tool methods can inject any service registered in the DI container:

```csharp
// Register in Program.cs
builder.Services.AddSingleton<ICustomerService, MockCustomerService>();
builder.Services.AddScoped<ILogger<CustomerTools>, Logger<CustomerTools>>();

// Inject into tool
[McpServerTool]
public static async Task<object> MyTool(
    int param,
    ICustomerService customerService,    // Injected!
    ILogger<CustomerTools> logger)        // Injected!
{
    logger.LogInformation("Tool called with param: {Param}", param);
    return await customerService.DoSomething(param);
}
```

### 4. Flexible Return Types

Tools can return any serializable object:

```csharp
// Simple types
public static string Echo(string message) => message;

// Anonymous objects
return new { success = true, count = 5 };

// Typed objects
return new CustomerResponse { ... };

// Async operations
return await Task.FromResult(new { ... });
```

The SDK automatically serializes to JSON for the MCP protocol.

## 📖 SDK Patterns We Use

### Pattern 1: Consistent Response Format

```csharp
// Success response
return new
{
    success = true,
    data = actualData,
    metadata = new { timestamp = DateTime.UtcNow }
};

// Error response
return new
{
    success = false,
    error = "User-friendly error message"
};
```

This makes it easy for AI to understand success vs. failure.

### Pattern 2: Input Validation Early

```csharp
[McpServerTool]
public static async Task<object> GetCustomerInfo(int customerId, ICustomerService service)
{
    // Validate FIRST
    if (customerId <= 0)
        return new { success = false, error = "Invalid ID" };

    // Then proceed with business logic
    var customer = await service.GetCustomerByIdAsync(customerId);
    // ...
}
```

### Pattern 3: Exception Safety

```csharp
[McpServerTool]
public static async Task<object> SearchCustomers(string term, ICustomerService service)
{
    try
    {
        // Business logic
        var results = await service.SearchAsync(term);
        return new { success = true, results };
    }
    catch (Exception)
    {
        // Generic error - don't expose internals
        return new { success = false, error = "Search failed. Please try again." };
    }
}
```

### Pattern 4: Rate Limiting via Parameters

```csharp
[McpServerTool]
public static async Task<object> SearchCustomers(
    string searchTerm,
    [Description("Max results (1-50)")] int limit = 10,  // Default with max
    ICustomerService service)
{
    // Enforce limits
    if (limit < 1) limit = 10;
    if (limit > 50) limit = 50;

    var results = await service.SearchAsync(searchTerm, limit);
    return new { success = true, count = results.Count(), results };
}
```

## 🎯 Best Practices Discovered

### 1. Use Static Methods for Stateless Tools

```csharp
[McpServerToolType]
public class StatelessTools
{
    // ✅ Static - no instance state
    [McpServerTool]
    public static async Task<object> GetInfo(int id, IService service)
    {
        return await service.GetByIdAsync(id);
    }
}
```

Static methods are simpler and the SDK handles them efficiently.

### 2. Leverage Description Attributes Heavily

```csharp
[McpServerTool]
[Description("Searches for customers. Supports partial matching on name, email, phone, or address. Returns up to 'limit' results.")]
public static async Task<object> SearchCustomers(
    [Description("Search term (minimum 2 characters, e.g., 'John', 'john@example.com', '555-1234')")] string searchTerm,
    [Description("Maximum results to return (1-50, default 10)")] int limit = 10,
    ICustomerService service)
```

**Why?** These descriptions are sent to the AI, helping it understand:
- **What** the tool does
- **When** to use it
- **How** to use it correctly

### 3. Return Structured Data, Not Strings

```csharp
// ❌ Bad - AI has to parse text
return $"Customer: {customer.Name}, Email: {customer.Email}";

// ✅ Good - AI gets structured JSON
return new
{
    customer = new
    {
        name = customer.Name,
        email = customer.Email,
        phone = customer.PhoneNumber
    }
};
```

### 4. Provide Examples in Descriptions

```csharp
[Description("Get customer by ID (e.g., customerId: 1001)")]
public static async Task<object> GetCustomerInfo(
    [Description("Customer ID (example: 1001)")] int customerId,
    ICustomerService service)
```

## ⚡ SDK Performance Characteristics

### Startup Time

- **Cold start**: ~500ms for tool discovery
- **Reflection overhead**: One-time cost at startup
- **Runtime**: Near-zero overhead after initialization

### Tool Discovery Process

1. Scan all types in assembly
2. Find types with `[McpServerToolType]`
3. Find methods with `[McpServerTool]`
4. Build metadata (descriptions, parameters)
5. Register in MCP server catalog

### Invocation Performance

- **Direct method invocation**: No additional overhead
- **DI resolution**: ~microseconds per call
- **JSON serialization**: Standard System.Text.Json performance

## 🔧 Advanced SDK Features

### 1. Injecting McpServer Instance

For advanced scenarios, inject the MCP server itself:

```csharp
using ModelContextProtocol.Server;

[McpServerTool]
public static async Task<object> AdvancedTool(
    int param,
    McpServer server)  // Access to full MCP server!
{
    // Can introspect other tools, send progress updates, etc.
    return new { success = true };
}
```

### 2. Configuration Integration

The SDK uses .NET configuration system:

```csharp
var builder = Host.CreateApplicationBuilder(args);

// Configuration automatically loaded from:
// - appsettings.json
// - appsettings.{Environment}.json
// - Environment variables
// - Command line args

var config = builder.Configuration;
var connectionString = config.GetConnectionString("GreenixDatabase");
```

### 3. Logging Integration

Built-in support for .NET logging:

```csharp
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Debug);

// Then inject ILogger in tools
[McpServerTool]
public static async Task<object> MyTool(
    int id,
    ILogger<MyToolClass> logger)
{
    logger.LogInformation("Processing ID: {Id}", id);
    // ...
}
```

## 🚨 Common Pitfalls & Solutions

### Pitfall 1: Forgetting Namespace

```csharp
// ❌ Wrong namespace
using ModelContextProtocol;

// ✅ Correct namespace
using ModelContextProtocol.Server;
```

### Pitfall 2: Non-Serializable Return Types

```csharp
// ❌ Returns object with circular references
return dbContext.Customers.First();  // EF Core entities may have cycles

// ✅ Project to DTO
return new
{
    customerId = customer.CustomerId,
    name = customer.Name
};
```

### Pitfall 3: Blocking Async Methods

```csharp
// ❌ Blocking async - can cause deadlocks
return service.GetCustomerAsync(id).Result;

// ✅ Properly await
return await service.GetCustomerAsync(id);
```

### Pitfall 4: Missing Error Handling

```csharp
// ❌ No error handling - exceptions bubble up
var customer = await service.GetCustomerAsync(id);
return new { customer };

// ✅ Handle errors gracefully
try
{
    var customer = await service.GetCustomerAsync(id);
    return new { success = true, customer };
}
catch (Exception)
{
    return new { success = false, error = "Failed to retrieve customer" };
}
```

## 📊 SDK Version Info

- **Current Version**: 0.5.0-preview.1
- **Release Status**: Preview (pre-release)
- **Target Framework**: .NET 8.0+ (we use .NET 10.0)
- **NuGet Package**: `ModelContextProtocol`

### Version Considerations

Since this is a **preview** package:
- ⚠️ APIs may change in future releases
- ⚠️ Production use requires monitoring for updates
- ✅ Stable enough for internal tools
- ✅ Active development and community support

## 🔗 Useful SDK Resources

- **GitHub Repo**: https://github.com/modelcontextprotocol/csharp-sdk
- **MCP Spec**: https://spec.modelcontextprotocol.io
- **Community Discord**: https://discord.gg/modelcontextprotocol
- **Issue Tracker**: https://github.com/modelcontextprotocol/csharp-sdk/issues

## 🎓 What We Learned

### 1. Tool Design is Critical

The quality of your MCP tools directly impacts AI effectiveness:
- **Good descriptions** = AI knows when to use the tool
- **Structured responses** = AI can parse and use data
- **Error messages** = AI can recover from failures

### 2. SDK Does Heavy Lifting

The MCP SDK handles:
- ✅ JSON-RPC protocol
- ✅ stdio transport
- ✅ Tool catalog management
- ✅ Request routing
- ✅ Dependency injection

You focus on:
- 🎯 Business logic
- 🎯 Data access
- 🎯 Validation

### 3. Flexibility is Built-In

The SDK supports:
- Static or instance methods
- Sync or async operations
- Any return type (that serializes)
- Full DI integration
- Multiple assemblies

### 4. Performance is Excellent

- Minimal overhead after startup
- Direct method invocation (no proxies)
- Efficient JSON serialization
- Scales with .NET async model

---

**Document Version**: 1.0
**SDK Version**: 0.5.0-preview.1
**Last Updated**: 2025-12-15
