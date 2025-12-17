using EquityToolsBackground.Entities;
using EquityToolsBackground.Logger;
using EquityToolsBackground.Models;
using EquityToolsBackground.Services;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace EquityToolsBackground.Jobs
{
    class AFB120Job : BackgroundService
    {
        //private readonly TimeSpan _period;
        private TimeSpan _period;
        //private readonly ILogger<SendSMSJob> _logger;
        private readonly IServiceScopeFactory _factory;
        //private readonly IAFB120BatchService _batchService;
        //private readonly AppSettings _appSettings;
        private readonly IServiceProvider _serviceProvider;
        private int _executionCount = 0;

        public bool IsEnabled { get; set; } = true;

        public AFB120Job(
            IOptions<AppSettings> appSettings,
            IServiceScopeFactory factory, 
            IServiceProvider serviceProvider)
        {
            //_appSettings = appSettings.Value;
            _factory = factory;
            _serviceProvider = serviceProvider;
            //_period = TimeSpan.FromMinutes(intervalRunJob);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            string intervalRunJobConfigName = "AFB120RunningJobIntervalMinute";
            string runJobConfigName = "AFB120JobRunning";
            bool runJob = false;
            int intervalRunJob = 120;

            Config? runJobConfig = null;
            Config? intervalRunJobConfig = null;

            IConfigService configService;
            using (var scope = _serviceProvider.CreateScope())
            {
                configService = scope.ServiceProvider.GetRequiredService<IConfigService>();
                runJobConfig = await configService.Get(runJobConfigName);
                intervalRunJobConfig = await configService.Get(intervalRunJobConfigName);

                if (runJobConfig == null)
                {
                    runJobConfig = new Config();
                    runJobConfig.Value = runJob.ToString();
                    runJobConfig.Name = runJobConfigName;
                    runJobConfig.Description = "Run AFB 120 Job";
                    runJobConfig.Value2 = DateTime.UtcNow.ToString();
                    runJobConfig.IsConfigurable = true;
                    runJobConfig.ValueType = "bool";
                    await configService.Create(runJobConfig);
                }
                else
                {
                    try
                    {
                        runJob = bool.Parse(runJobConfig.Value ?? "");
                    }
                    catch (Exception) { }
                }

                if (intervalRunJobConfig == null)
                {
                    intervalRunJobConfig = new Config();
                    intervalRunJobConfig.Value = intervalRunJob.ToString();
                    intervalRunJobConfig.Name = intervalRunJobConfigName;
                    intervalRunJobConfig.Description = "Interval of AFB 120 Job running";
                    intervalRunJobConfig.Value2 = DateTime.UtcNow.ToString();
                    intervalRunJobConfig.IsConfigurable = true;
                    intervalRunJobConfig.ValueType = "int";
                    await configService.Create(intervalRunJobConfig);
                }
                else
                {
                    try
                    {
                        intervalRunJob = int.Parse(intervalRunJobConfig.Value ?? "");
                    }
                    catch (Exception) { }
                }
            }

            runJob = bool.Parse(runJobConfig.Value ?? "false");
            intervalRunJob = int.Parse(intervalRunJobConfig.Value ?? "120");

            _period = TimeSpan.FromMinutes(intervalRunJob);
            using PeriodicTimer timer = new PeriodicTimer(_period);

            if (runJob) Log.Info($"AFB120Job: The job will run in {intervalRunJob} minutes");
            while (!stoppingToken.IsCancellationRequested && await timer.WaitForNextTickAsync(stoppingToken) && runJob)
            {
                Log.Info($"AFB120Job.ExecuteAsync: in the while");
                AFB120Batch batch = new AFB120Batch();
                AFB120Batch? batchSevad = null;
                batch.CreatedWhen = DateTime.UtcNow;
                batch.BatchStatus = AFBBatchStatus.Running;
                using (var scope = _serviceProvider.CreateScope())
                {
                    var batchService = scope.ServiceProvider.GetRequiredService<IAFB120BatchService>();
                    batchSevad = await batchService.Create(batch);
                }
                try
                {
                    if (IsEnabled)
                    {
                        await using AsyncServiceScope asyncScope = _factory.CreateAsyncScope();
                        JobsService jobsService = asyncScope.ServiceProvider.GetRequiredService<JobsService>();
                        Log.Info("Executed PeriodicHostedService AFB120Job - Before JobService");
                        batchSevad = await jobsService.AFB120Process(batchSevad ?? batch);
                        Log.Info("Executed PeriodicHostedService AFB120Job - After JobService");
                        _executionCount++;
                        Log.Info(
                            $"Executed PeriodicHostedService AFB120Job - Count: {_executionCount}");
                        if(batchSevad.Comment.IsNullOrEmpty()) batchSevad.Comment = $"Executed PeriodicHostedService AFB120Job - Count: {_executionCount}";
                        else Log.Info(
                            $"Executed PeriodicHostedService AFB120Job - Count: {_executionCount} - Error: {batchSevad.Comment}");
                    }
                    else
                    {
                        Log.Info(
                            "Skipped PeriodicHostedService AFB120Job");
                        batchSevad.Comment = $"Skipped PeriodicHostedService AFB120Job";
                        batchSevad.BatchStatus = AFBBatchStatus.Failed;
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(
                        $"Failed to execute PeriodicHostedService AFB120Job with exception message {ex.Message}. Good luck next round!");
                    batchSevad.Comment = $"Failed to execute PeriodicHostedService AFB120Job with exception message {ex.Message}. Good luck next round!";
                    batchSevad.BatchStatus = AFBBatchStatus.Failed;
                }
                batchSevad.EndWhen = DateTime.UtcNow;
                using (var scope = _serviceProvider.CreateScope())
                {
                    var batchService = scope.ServiceProvider.GetRequiredService<IAFB120BatchService>();
                    await batchService.Update(batchSevad);
                }
            }
        }
    }

}
