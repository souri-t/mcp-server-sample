using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;

var builder = Host.CreateEmptyApplicationBuilder(null);

builder.Services
    .AddMcpServer() // MCPサーバーを追加
    .WithStdioServerTransport() // 標準入出力を通じて通信を行うように設定
    .WithToolsFromAssembly(); // アセンブリからMCPツールを読み込む

var app = builder.Build();

await app.RunAsync();
