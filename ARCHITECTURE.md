# Architecture Documentation

## Overview

The Greenix MCP Server follows a clean, layered architecture designed for maintainability, testability, and security.

## Architecture Diagram

```
┌─────────────────────────────────────────────┐
│          AI Assistant (Claude)              │
└───────────────┬─────────────────────────────┘
                │ MCP Protocol (JSON-RPC over stdio)
┌───────────────▼─────────────────────────────┐
│         MCP Server Foundation               │
│  - Tool Discovery & Registration            │
│  - Request Routing                          │
│  - Dependency Injection                     │
└───────────────┬─────────────────────────────┘
                │
┌───────────────▼─────────────────────────────┐
│             Tool Layer                      │
│  ┌────────────────────────────────────┐    │
│  │      CustomerTools.cs              │    │
│  │  - GetCustomerInfo                 │    │
│  │  - SearchCustomers                 │    │
│  │  - GetServiceHistory               │    │
│  └─────────────┬──────────────────────┘    │
└────────────────┼──────────────────────────────┘
                 │
┌────────────────▼──────────────────────────┐
│          Service Layer                    │
│  ┌──────────────────────────────────┐    │
│  │    ICustomerService              │    │
│  │    (Interface)                   │    │
│  └──────────────┬───────────────────┘    │
│                 │                         │
│  ┌──────────────▼───────────────────┐    │
│  │   MockCustomerService            │    │
│  │   (Demo Implementation)          │    │
│  │                                  │    │
│  │   OR                             │    │
│  │                                  │    │
│  │   RealGreenixCustomerService     │    │
│  │   (Production Implementation)    │    │
│  └──────────────────────────────────┘    │
└───────────────────────────────────────────┘
```

## Core Components

### 1. Program.cs - Server Bootstrap

**Responsibility**: Configure and start the MCP server.

```csharp
var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddSingleton<ICustomerService, MockCustomerService>();
builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();
await builder.Build().RunAsync();
```

**Key Features**:
- Uses .NET Generic Host for lifecycle management
- Registers services in DI container
- Configures MCP server with stdio transport
- Automatic tool discovery via reflection

### 2. Tool Layer

**Responsibility**: Expose business operations as MCP tools.

**Design Patterns**:
- **Attribute-based Registration**: Tools use `[McpServerTool]` for discovery
- **Dependency Injection**: Services are injected into tool methods
- **Input Validation**: All inputs validated before processing
- **Error Handling**: Exceptions caught and sanitized

**Example Tool Structure**:
```csharp
[McpServerToolType]
public class CustomerTools
{
    [McpServerTool]
    [Description("Tool description for AI")]
    public static async Task<object> GetCustomerInfo(
        [Description("Parameter description")] int customerId,
        ICustomerService customerService)
    {
        // Validate input
        if (customerId <= 0)
            return new { success = false, error = "Invalid ID" };

        // Execute business logic
        var customer = await customerService.GetCustomerByIdAsync(customerId);

        // Return sanitized result
        return new { success = true, customer = ... };
    }
}
```

### 3. Service Layer

**Responsibility**: Encapsulate business logic and data access.

**Design Patterns**:
- **Interface Segregation**: Clean interfaces for testability
- **Async/Await**: All operations are asynchronous
- **Repository Pattern**: Abstraction over data access

**Current Implementations**:
- `MockCustomerService` - In-memory data for demo/testing
- `RealCustomerService` - (To be implemented) Actual Greenix data access

### 4. Model Layer

**Responsibility**: Define data structures.

**Models**:
- `Customer` - Customer entity with contact and address info
- `ServiceHistory` - Service record with technician and cost info

## Security Architecture

### Defense in Depth

```
Layer 1: Input Validation
  - Type checking
  - Range validation
  - Required field validation

Layer 2: Business Logic
  - Authorization (future)
  - Rate limiting
  - Data sanitization

Layer 3: Error Handling
  - Generic error messages
  - No stack trace exposure
  - Logging for internal use only

Layer 4: Output Sanitization
  - Selective field exposure
  - No internal IDs
  - No system metadata
```

### Security Principles

1. **Fail Securely**: Errors return generic messages
2. **Least Privilege**: Tools only access what they need
3. **Defense in Depth**: Multiple validation layers
4. **Secure by Default**: No credentials in code
5. **Audit Trail**: (Future) All tool calls logged

## Communication Protocol

### MCP JSON-RPC over stdio

**Request Flow**:
```
AI Assistant → JSON-RPC Request → MCP Server
              ↓
         Tool Discovery
              ↓
         Parameter Validation
              ↓
         Service Execution
              ↓
         Response Serialization
              ↓
AI Assistant ← JSON-RPC Response ← MCP Server
```

**Example Request**:
```json
{
  "jsonrpc": "2.0",
  "id": 1,
  "method": "tools/call",
  "params": {
    "name": "GetCustomerInfo",
    "arguments": {
      "customerId": 1001
    }
  }
}
```

**Example Response**:
```json
{
  "jsonrpc": "2.0",
  "id": 1,
  "result": {
    "success": true,
    "customer": {
      "customerId": 1001,
      "name": "John Smith",
      "email": "john.smith@example.com",
      ...
    }
  }
}
```

## Configuration Management

### Environment-Based Configuration

- `appsettings.json` - Base configuration (committed)
- `appsettings.Development.json` - Dev settings (gitignored)
- `appsettings.Production.json` - Prod settings (gitignored)

### Configuration Hierarchy

```
Environment Variables (highest priority)
    ↓
appsettings.{Environment}.json
    ↓
appsettings.json (lowest priority)
```

## Testing Strategy

### Test Pyramid

```
        ┌─────────────┐
        │     E2E     │  ← (Future) Full MCP protocol tests
        └─────────────┘
       ┌───────────────┐
       │ Integration   │  ← Tool + Service integration tests
       └───────────────┘
      ┌─────────────────┐
      │   Unit Tests    │  ← Service logic unit tests
      └─────────────────┘
     ┌───────────────────┐
     │  Baseline Tests   │  ← Smoke tests for core functionality
     └───────────────────┘
```

### Current Test Coverage

- ✅ Baseline Tests - Core initialization and discovery
- ⏳ Unit Tests - Service layer (to be added)
- ⏳ Integration Tests - Tools + Services (to be added)
- ⏳ E2E Tests - Full MCP protocol (to be added)

## Scalability Considerations

### Current State (Demo)
- In-memory data store
- Single-threaded execution
- No caching

### Production Readiness Checklist
- [ ] Connect to actual Greenix database
- [ ] Implement connection pooling
- [ ] Add Redis caching layer
- [ ] Implement rate limiting per tool
- [ ] Add authentication/authorization
- [ ] Set up structured logging (Serilog)
- [ ] Implement health checks
- [ ] Add telemetry (Application Insights)
- [ ] Configure retry policies
- [ ] Set up circuit breakers

## Extension Points

### Adding New Tools

1. Create new class in `Tools/` directory
2. Mark with `[McpServerToolType]`
3. Add tool methods with `[McpServerTool]`
4. Register any new services in `Program.cs`

### Adding New Services

1. Define interface in `Services/`
2. Implement interface (real or mock)
3. Register in DI container (`Program.cs`)
4. Inject into tools as needed

### Integration with GreenixInternal

Two approaches:

**Approach 1: Project Reference**
```csharp
// Add reference to Greenix.DataLayer
builder.Services.AddDbContext<SystemDataContext>();
builder.Services.AddScoped<ICustomerService, GreenixCustomerService>();
```

**Approach 2: HTTP Client**
```csharp
// Call GreenixInternal APIs
builder.Services.AddHttpClient<ICustomerService, GreenixApiClient>();
```

## Technology Stack

- **.NET 10** - Latest .NET platform
- **MCP C# SDK 0.5.0-preview.1** - Official MCP implementation
- **Microsoft.Extensions.Hosting** - Generic host infrastructure
- **xUnit** - Testing framework
- **Moq** - Mocking framework (for future tests)

## Design Decisions

### Why Attribute-Based Tools?

✅ Automatic discovery - No manual registration
✅ Clear intent - Tools are self-describing
✅ Type safety - Compile-time parameter checking
✅ Dependency injection - Services automatically injected

### Why Async/Await Throughout?

✅ Scalability - Non-blocking I/O operations
✅ Responsiveness - Better resource utilization
✅ Future-proof - Prepared for distributed systems

### Why Interfaces for Services?

✅ Testability - Easy to mock in tests
✅ Flexibility - Swap implementations easily
✅ Separation of Concerns - Clear contracts

## Future Enhancements

1. **Authentication & Authorization**
   - API keys for MCP clients
   - Role-based access control
   - Audit logging

2. **Advanced Features**
   - Streaming responses for large datasets
   - Batch operations
   - Webhooks for real-time updates

3. **Observability**
   - Distributed tracing
   - Performance metrics
   - Custom dashboards

4. **Developer Experience**
   - Hot reload support
   - OpenAPI/Swagger docs
   - Postman collections

---

**Document Version**: 1.0
**Last Updated**: 2025-12-15
**Maintained By**: Greenix Development Team
