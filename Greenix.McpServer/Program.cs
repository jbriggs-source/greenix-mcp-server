using Greenix.McpServer.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ModelContextProtocol;

// Build and configure the MCP server host
var builder = Host.CreateApplicationBuilder(args);

// Register services for dependency injection
builder.Services.AddSingleton<ICustomerService, MockCustomerService>();

// Configure MCP server with stdio transport and automatic tool discovery
builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();  // Automatically discovers all [McpServerTool] decorated methods

// Build and run the host
var host = builder.Build();

await host.RunAsync();
