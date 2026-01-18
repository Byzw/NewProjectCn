using MigrationService;
using Dapper;
using Microsoft.Data.SqlClient;
using NewProjectEIP;

IHost host = Host.CreateDefaultBuilder(args)
    .UseWindowsService(options =>
    {
        options.ServiceName = "Seasight Davits EIP Migration";
    })
    .ConfigureServices((context, services) =>
    {
        services.AddSingleton(new CommandLineArgs { Args = args });
        services.AddHostedService<Worker>();
        services.AddTransient<IFileService, FileService>();
        services.AddSingleton<IEmailService, EmailService>();
        services.AddSingleton<IParameterService, ParameterService>();
        services.AddDapperHelper<SqlConnection>(context.Configuration.GetSection(nameof(DapperHelperOptions)));
    })
    .Build();

await host.RunAsync();

public class CommandLineArgs
{
    public string[] Args { get; set; } = Array.Empty<string>();
}