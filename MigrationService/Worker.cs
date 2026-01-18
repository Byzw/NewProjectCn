using Dapper;
using NewProjectEIP;

namespace MigrationService
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> logger;
        private readonly IConfiguration configuration;
        private readonly CommandLineArgs commandLineArgs;
        private IDapperHelper dapper;
        private readonly IParameterService parameterService;
        private readonly IEmailService Email;

        public Worker(ILogger<Worker> _logger, IConfiguration _config, CommandLineArgs _commandLineArgs, IDapperHelper _dapper, IParameterService _parameterService, IEmailService _email)
        {
            logger = _logger;
            configuration = _config;
            commandLineArgs = _commandLineArgs;
            dapper = _dapper;
            parameterService = _parameterService;
            Email = _email;

        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    if (commandLineArgs.Args[0] == "1")
                    {
                        try
                        {
                        }
                        catch (Exception ex)
                        {
                            LogErr(logger, "#1錯誤: " + ex.Message);
                        }
                        LogMsg(logger, $"------------ 運行模式: {commandLineArgs.Args[0]} 結束 ------------");
                        Environment.Exit(1);
                    }
                    // 999: 內部測試用不公開
                    else if (commandLineArgs.Args[0] == "999")
                    {
                        try
                        {

                        }
                        catch (Exception) { throw; }
                        Environment.Exit(1);
                    }
                    else
                    {
                        LogErr(logger, "錯誤，無此運行模式");
                        Environment.Exit(1);
                    }
                }
                catch (Exception ex)
                {
                    LogErr(logger, "錯誤: " + ex.Message);
                }
                await Task.Delay(Convert.ToInt32(configuration["Options:IntervalWait"]), stoppingToken);
            }
        }

        public static void LogMsg(ILogger logger, string msg)
        {
            logger.LogInformation("[{time}] {msg}", DateTimeOffset.Now, msg);
        }

        public static void LogErr(ILogger logger, string msg)
        {
            logger.LogWarning("[{time}] {msg}", DateTimeOffset.Now, msg);
        }
    }
}