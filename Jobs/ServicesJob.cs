using EquityToolsBackground.Entities;
using EquityToolsBackground.Logger;
using EquityToolsBackground.Models;
using EquityToolsBackground.Services;
using Microsoft.Extensions.Options;
using Renci.SshNet.Messages;
using System.Net.NetworkInformation;

//using System.Net.NetworkInformation;
//using System.ServiceProcess;

namespace EquityToolsBackground.Jobs
{
    class ServicesJob : BackgroundService
    {
        //private readonly TimeSpan _period;
        private TimeSpan _period;
        //private readonly ILogger<SendSMSJob> _logger;
        private readonly IServiceScopeFactory _factory;
        //private readonly IServicesBatchService _batchService;
        //private readonly AppSettings _appSettings;
        private readonly IServiceProvider _serviceProvider;
        private int _executionCount = 0;
        public bool IsEnabled { get; set; } = true;

        public ServicesJob(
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
            string intervalRunJobConfigName = "ServicesRunningJobIntervalMinute";
            string runJobConfigName = "ServicesJobRunning";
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
                    runJobConfig.Description = "Run Services check status Job";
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
                    intervalRunJobConfig.Description = "Interval of Services check status Job running";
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

            if (runJob) Log.Info($"ServicesJob: The job will run in {intervalRunJob} minutes");
            while (!stoppingToken.IsCancellationRequested && await timer.WaitForNextTickAsync(stoppingToken) && runJob)
            {
                Log.Info($"ServicesJob.ExecuteAsync: in the while");
                //ServicesBatch batch = new ServicesBatch();
                //ServicesBatch? batchSevad = null;
                //batch.CreatedWhen = DateTime.UtcNow;
                //batch.BatchStatus = AFBBatchStatus.Running;
                //using (var scope = _serviceProvider.CreateScope())
                //{
                //    var batchService = scope.ServiceProvider.GetRequiredService<IServicesBatchService>();
                //    batchSevad = await batchService.Create(batch);
                //}
                //try
                //{
                //    if (IsEnabled)
                //    {
                //        await using AsyncServiceScope asyncScope = _factory.CreateAsyncScope();
                //        JobsService jobsService = asyncScope.ServiceProvider.GetRequiredService<JobsService>();
                //        Log.Info("Executed PeriodicHostedService ServicesJob - Before JobService");
                //        batchSevad = await jobsService.ServicesProcess(batchSevad ?? batch);
                //        Log.Info("Executed PeriodicHostedService ServicesJob - After JobService");
                //        _executionCount++;
                //        Log.Info(
                //            $"Executed PeriodicHostedService ServicesJob - Count: {_executionCount}");
                //        if(batchSevad.Comment.IsNullOrEmpty()) batchSevad.Comment = $"Executed PeriodicHostedService ServicesJob - Count: {_executionCount}";
                //        else Log.Info(
                //            $"Executed PeriodicHostedService ServicesJob - Count: {_executionCount} - Error: {batchSevad.Comment}");
                //    }
                //    else
                //    {
                //        Log.Info(
                //            "Skipped PeriodicHostedService ServicesJob");
                //        batchSevad.Comment = $"Skipped PeriodicHostedService ServicesJob";
                //        batchSevad.BatchStatus = AFBBatchStatus.Failed;
                //    }
                //}
                //catch (Exception ex)
                //{
                //    Log.Error(
                //        $"Failed to execute PeriodicHostedService ServicesJob with exception message {ex.Message}. Good luck next round!");
                //    batchSevad.Comment = $"Failed to execute PeriodicHostedService ServicesJob with exception message {ex.Message}. Good luck next round!";
                //    batchSevad.BatchStatus = AFBBatchStatus.Failed;
                //}
                //batchSevad.EndWhen = DateTime.UtcNow;
                //using (var scope = _serviceProvider.CreateScope())
                //{
                //    var batchService = scope.ServiceProvider.GetRequiredService<IServicesBatchService>();
                //    await batchService.Update(batchSevad);
                //}

                
            }
        }
    
            
    
    }

}
