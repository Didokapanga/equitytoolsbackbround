using EquityToolsBackground.Logger;
using EquityToolsBackground.Models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using EquityToolsBackground.Services;

namespace EquityToolsBackground.Jobs
{
    class ATMBalanceJob : BackgroundService
    {
        private readonly TimeSpan _period;
        //private readonly ILogger<SendSMSJob> _logger;
        private readonly IServiceScopeFactory _factory;
        //private readonly IATMBalanceBatchService _batchService;
        private readonly AppSettings _appSettings;
        private readonly IServiceProvider _serviceProvider;
        private int _executionCount = 0;
        public bool IsEnabled { get; set; } = true;

        public ATMBalanceJob(
            IOptions<AppSettings> appSettings,
            IServiceScopeFactory factory,
            IServiceProvider serviceProvider)
        {
            _appSettings = appSettings.Value;
            _period = TimeSpan.FromMinutes(_appSettings.ATMRunningJobIntervalMinute);
            _factory = factory;
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using PeriodicTimer timer = new PeriodicTimer(_period);
            //if(_appSettings.ATMBalanceJobRunning) Log.Info($"ATMBalanceJob.ExecuteAsync: The job will run in {_appSettings.ATMBalanceRunningJobIntervalMinute}");
            while (
                !stoppingToken.IsCancellationRequested &&
                await timer.WaitForNextTickAsync(stoppingToken) && _appSettings.ATMBalanceJobRunning)
            {
                Log.Info($"ATMBalanceJob.ExecuteAsync: in the while");
                //ATMBalanceBatch batch = new ATMBalanceBatch();
                //ATMBalanceBatch? batchSevad = null;
                //batch.CreatedWhen = DateTime.UtcNow;
                //batch.BatchStatus = AFBBatchStatus.Running;
                //using (var scope = _serviceProvider.CreateScope())
                //{
                //    var batchService = scope.ServiceProvider.GetRequiredService<IATMBalanceBatchService>();
                //    batchSevad = await batchService.Create(batch);
                //}
                try
                {
                    if (IsEnabled)
                    {
                        await using AsyncServiceScope asyncScope = _factory.CreateAsyncScope();
                        JobsService jobsService = asyncScope.ServiceProvider.GetRequiredService<JobsService>();
                        Log.Info("Executed PeriodicHostedService ATMBalanceJob - Before JobService");
                        //batchSevad = 
                            //await jobsService.ATMBalanceProcess(batchSevad ?? batch);
                        Log.Info("Executed PeriodicHostedService ATMBalanceJob - After JobService");
                        _executionCount++;
                        Log.Info(
                            $"Executed PeriodicHostedService ATMBalanceJob - Count: {_executionCount}");
                        //if(batchSevad.Comment.IsNullOrEmpty()) batchSevad.Comment = $"Executed PeriodicHostedService ATMBalanceJob - Count: {_executionCount}";
                        //else Log.Info(
                        //    $"Executed PeriodicHostedService ATMBalanceJob - Count: {_executionCount} - Error: {batchSevad.Comment}");
                    }
                    else
                    {
                        Log.Info(
                            "Skipped PeriodicHostedService ATMBalanceJob");
                        //batchSevad.Comment = $"Skipped PeriodicHostedService ATMBalanceJob";
                        //batchSevad.BatchStatus = AFBBatchStatus.Failed;
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(
                        $"Failed to execute PeriodicHostedService ATMBalanceJob with exception message {ex.Message}. Good luck next round!");
                    //batchSevad.Comment = $"Failed to execute PeriodicHostedService ATMBalanceJob with exception message {ex.Message}. Good luck next round!";
                    //batchSevad.BatchStatus = AFBBatchStatus.Failed;
                }
                //batchSevad.EndWhen = DateTime.UtcNow;
                //using (var scope = _serviceProvider.CreateScope())
                //{
                //    var batchService = scope.ServiceProvider.GetRequiredService<IATMBalanceBatchService>();
                //    await batchService.Update(batchSevad);
                //}
            }
        }
    }

}
