using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ModelContextProtocol;
using System.Net.Http.Headers;
using DotNetEnv; // <-- add this

var builder = Host.CreateEmptyApplicationBuilder(settings: null);

Env.Load(); // Looks for a file named ".env"

// Configure MCP server with STDIO transport and auto-discovered tools
builder.Services.AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();


builder.Services.AddSingleton<ProductRepository>();

var app = builder.Build();

await app.RunAsync();
