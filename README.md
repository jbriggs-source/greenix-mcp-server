# Greenix MCP Server

An MCP (Model Context Protocol) server that provides AI assistants with tools to interact with Greenix systems. Built with .NET 10 and the official MCP C# SDK.

## 📋 Overview

This MCP server exposes Greenix customer data and service operations as tools that can be used by AI assistants like Claude. It enables natural language interactions with your Greenix systems.

### Available Tools

- **GetCustomerInfo** - Retrieve detailed customer information by ID
- **SearchCustomers** - Search for customers by name, email, phone, or address
- **GetServiceHistory** - Get service history for a specific customer

## 🚀 Quick Start

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- An MCP-compatible AI assistant (like Claude Desktop)

### Installation

1. Clone the repository:
```bash
git clone https://github.com/jbriggs-source/greenix-mcp-server.git
cd greenix-mcp-server
```

2. Build the project:
```bash
dotnet build
```

3. Run the server:
```bash
dotnet run --project Greenix.McpServer
```

### Configuration

The server uses `appsettings.json` for configuration. For production, create `appsettings.Production.json`:

```json
{
  "ConnectionStrings": {
    "GreenixDatabase": "YOUR_CONNECTION_STRING_HERE"
  }
}
```

**⚠️ Never commit production connection strings to version control!**

## 🔧 Development

### Project Structure

```
Greenix.McpServer/
├── Models/              # Data models (Customer, ServiceHistory)
├── Services/            # Service interfaces and implementations
│   ├── ICustomerService.cs
│   └── MockCustomerService.cs
├── Tools/               # MCP tool implementations
│   └── CustomerTools.cs
├── Program.cs           # MCP server configuration
└── appsettings.json     # Configuration

Greenix.McpServer.Tests/
└── McpServerBaselineTests.cs
```

### Running Tests

```bash
dotnet test
```

### Creating New Tools

To add a new MCP tool:

1. Create a new class in the `Tools/` directory
2. Mark the class with `[McpServerToolType]`
3. Create static methods with `[McpServerTool]` attribute
4. Add XML documentation and `[Description]` attributes

Example:

```csharp
using ModelContextProtocol.Server;
using System.ComponentModel;

[McpServerToolType]
public class MyTools
{
    [McpServerTool]
    [Description("Description of what this tool does")]
    public static async Task<object> MyTool(
        [Description("Parameter description")] string param,
        IMyService service)
    {
        // Implementation
        return new { success = true, data = "result" };
    }
}
```

## 🔐 Security

This server implements several security best practices:

- **Input Validation**: All tool parameters are validated
- **Error Sanitization**: Generic error messages prevent information disclosure
- **Rate Limiting**: Result limits prevent resource abuse
- **No Credential Exposure**: Connection strings are externalized
- **Output Sanitization**: Only necessary data is returned to the AI

## 📖 Integration with Greenix Internal

This is a **standalone** MCP server that can be integrated with the main Greenix codebase:

### Option 1: Add as Project Reference (Monorepo)

```bash
cd /Users/jbriggs/GreenixInternal
cp -r /Users/jbriggs/greenix-mcp-server/Greenix.McpServer .
dotnet sln add Greenix.McpServer/Greenix.McpServer.csproj
```

Then reference actual Greenix services:

```csharp
// In Program.cs, replace mock service:
builder.Services.AddScoped<ICustomerService, RealGreenixCustomerService>();
```

### Option 2: Keep Separate (Microservice)

Run as a standalone service and reference Greenix assemblies via NuGet packages or DLL references.

## 🧪 Testing with Claude Desktop

Add to your Claude Desktop MCP configuration (`~/Library/Application Support/Claude/claude_desktop_config.json` on macOS):

```json
{
  "mcpServers": {
    "greenix": {
      "command": "dotnet",
      "args": [
        "run",
        "--project",
        "/Users/jbriggs/greenix-mcp-server/Greenix.McpServer"
      ]
    }
  }
}
```

Restart Claude Desktop, and you'll see the Greenix tools available!

## 📚 Learn More

- [MCP Documentation](https://modelcontextprotocol.io)
- [MCP C# SDK](https://github.com/modelcontextprotocol/csharp-sdk)
- [.NET 10 Documentation](https://learn.microsoft.com/en-us/dotnet/)

## 📄 License

This is internal Greenix software. All rights reserved.

## 🤝 Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md) for development workflow and guidelines.

## ✨ Authors

- Built using Claude Code and the MCP C# SDK
- Greenix Development Team
