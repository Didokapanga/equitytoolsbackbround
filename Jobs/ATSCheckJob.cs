// using EquityToolsBackground.API;
// using EquityToolsBackground.Logger;
// using EquityToolsBackground.Middleware;
// using EquityToolsBackground.Models;
// using EquityToolsBackground.Models;
// using EquityToolsBackground.Models.Notification;
// using EquityToolsBackground.Services;
// using EquityToolsBackground.Utils;
// using Microsoft.Extensions.Options;
// using Org.BouncyCastle.Bcpg.OpenPgp;
// using System.Globalization;

// namespace EquityToolsBackground.Jobs
// {
//     class ATSCheckJob : BackgroundService
//     {
//         private readonly IServiceProvider _serviceProvider;
//         private readonly EmailConfiguration _emailConfig;

//         public bool IsEnabled { get; set; } = true;

//         public ATSCheckJob(IServiceProvider serviceProvider, IOptions<EmailConfiguration> emailConfig)
//         {
//             _serviceProvider = serviceProvider;
//             _emailConfig = emailConfig.Value;
//         }

//         protected override async Task ExecuteAsync(CancellationToken stoppingToken)
//         {
//             string fromWhenRunATSCheckJob = "FromWhenRunATSCheckJob";
//             string toWhenRunATSCheckJob = "ToWhenRunATSCheckJob";
//             string runATSCheckJobInterval = "RunATSCheckJobInterval";
//             string runJobConfigName = "ATSCheckJobRunning";
//             string startDateConfigName = "ATSCheckStartDate";
//             bool runJob = false;
//             TimeOnly fromWhenRunJob = new TimeOnly(1, 0, 0);
//             TimeOnly toWhenRunJob = new TimeOnly(5, 0, 0);
//             int jobInterval = 5;
//             DateOnly startDate = DateOnly.FromDateTime(DateTime.Now.AddDays(-1));

//             using (var scope = _serviceProvider.CreateScope())
//             {
//                 IConfigService configService = scope.ServiceProvider.GetRequiredService<IConfigService>();
//                 Config? runJobConfig = await configService.Get(runJobConfigName);
//                 Config? fromWhenRunJobConfig = await configService.Get(fromWhenRunATSCheckJob);
//                 Config? toWhenRunJobConfig = await configService.Get(toWhenRunATSCheckJob);
//                 Config? jobIntervalConfig = await configService.Get(runATSCheckJobInterval);
//                 Config? startDateConfig = await configService.Get(startDateConfigName);

//                 if (startDateConfig == null)
//                 {
//                     startDateConfig = new Config();
//                     startDateConfig.Value = startDate.ToString("yyyy-MM-dd");
//                     startDateConfig.Name = startDateConfigName;
//                     startDateConfig.Description = "Start Automatic Fetch Vodacom BTW Job from date";
//                     startDateConfig.Value2 = DateTime.UtcNow.ToString();
//                     startDateConfig.IsConfigurable = true;
//                     startDateConfig.ValueType = "DateOnly";
//                     await configService.Create(startDateConfig);
//                 }
//                 else
//                 {
//                     try
//                     {
//                         startDate = DateOnly.Parse(startDateConfig.Value ?? "");
//                     }
//                     catch (Exception) { }
//                 }


//                 if (runJobConfig == null)
//                 {
//                     runJobConfig = new Config();
//                     runJobConfig.Value = runJob.ToString();
//                     runJobConfig.Name = runJobConfigName;
//                     runJobConfig.Description = "Run Fetch Vodacom BTW Transactions Job";
//                     runJobConfig.Value2 = DateTime.UtcNow.ToString();
//                     runJobConfig.IsConfigurable = true;
//                     runJobConfig.ValueType = "bool";
//                     await configService.Create(runJobConfig);
//                 }
//                 else
//                 {
//                     try
//                     {
//                         runJob = bool.Parse(runJobConfig.Value ?? "");
//                     }
//                     catch (Exception) { }
//                 }

//                 if (fromWhenRunJobConfig == null)
//                 {
//                     fromWhenRunJobConfig = new Config();
//                     fromWhenRunJobConfig.Value = fromWhenRunJob.ToString();
//                     fromWhenRunJobConfig.Name = fromWhenRunATSCheckJob;
//                     fromWhenRunJobConfig.Description = "From when Run Fetch Vodacom BTW Transactions Job";
//                     fromWhenRunJobConfig.Value2 = DateTime.UtcNow.ToString();
//                     fromWhenRunJobConfig.IsConfigurable = true;
//                     fromWhenRunJobConfig.ValueType = "TimeOnly";
//                     await configService.Create(fromWhenRunJobConfig);
//                 }
//                 else
//                 {
//                     if(fromWhenRunJobConfig.Value!=null)
//                     {
//                         TimeSpan timeSpan = TimeSpan.Parse(fromWhenRunJobConfig.Value, CultureInfo.InvariantCulture);
//                         fromWhenRunJob = TimeOnly.FromTimeSpan(timeSpan);
//                     }
//                 }

//                 if (toWhenRunJobConfig == null)
//                 {
//                     toWhenRunJobConfig = new Config();
//                     toWhenRunJobConfig.Value = toWhenRunJob.ToString();
//                     toWhenRunJobConfig.Name = toWhenRunATSCheckJob;
//                     toWhenRunJobConfig.Description = "To when Run Fetch Vodacom BTW Transactions Job";
//                     toWhenRunJobConfig.Value2 = DateTime.UtcNow.ToString();
//                     toWhenRunJobConfig.IsConfigurable = true;
//                     toWhenRunJobConfig.ValueType = "TimeOnly";
//                     await configService.Create(toWhenRunJobConfig);
//                 }
//                 else
//                 {
//                     if (toWhenRunJobConfig.Value != null)
//                     {
//                         TimeSpan timeSpan = TimeSpan.Parse(toWhenRunJobConfig.Value, CultureInfo.InvariantCulture);
//                         toWhenRunJob = TimeOnly.FromTimeSpan(timeSpan);
//                     }
//                 }

//                 if (jobIntervalConfig == null)
//                 {
//                     jobIntervalConfig = new Config();
//                     jobIntervalConfig.Value = jobInterval.ToString();
//                     jobIntervalConfig.Name = runATSCheckJobInterval;
//                     jobIntervalConfig.Description = "Interval Run Fetch Vodacom BTW Transactions Job";
//                     jobIntervalConfig.Value2 = DateTime.UtcNow.ToString();
//                     jobIntervalConfig.IsConfigurable = true;
//                     jobIntervalConfig.ValueType = "int";
//                     await configService.Create(jobIntervalConfig);
//                 } 
//                 else
//                 {
//                     try
//                     {
//                         jobInterval = int.Parse(jobIntervalConfig.Value ?? "5");
//                     }
//                     catch(Exception ex) { jobInterval = 5; }
//                 }
//             }

//             TimeSpan period = TimeSpan.FromMinutes(jobInterval);
//             using PeriodicTimer timer = new PeriodicTimer(period);

//             Log.Info($"ATSCheckJob: JOB Started");

//             while (!stoppingToken.IsCancellationRequested && await timer.WaitForNextTickAsync(stoppingToken) && runJob)
//             {
//                 Log.Info($"ATSCheckJob: In While...");

//                 using (var scope = _serviceProvider.CreateScope())
//                 {
//                     IConfigService configService = scope.ServiceProvider.GetRequiredService<IConfigService>();
//                     Config? runJobConfig = await configService.Get(runJobConfigName);
//                     Config? fromWhenRunJobConfig = await configService.Get(fromWhenRunATSCheckJob);
//                     Config? toWhenRunJobConfig = await configService.Get(toWhenRunATSCheckJob);
//                     Config? jobIntervalConfig = await configService.Get(runATSCheckJobInterval);
//                     Config? startDateConfig = await configService.Get(startDateConfigName);

//                     try
//                     {
//                         startDate = DateOnly.Parse(startDateConfig?.Value ?? "");
//                     }
//                     catch (Exception) { }

//                     try
//                     {
//                         runJob = bool.Parse(runJobConfig?.Value ?? "");
//                     }
//                     catch (Exception) { }

//                     if (fromWhenRunJobConfig?.Value != null)
//                     {
//                         TimeSpan timeSpan = TimeSpan.Parse(fromWhenRunJobConfig.Value, CultureInfo.InvariantCulture);
//                         fromWhenRunJob = TimeOnly.FromTimeSpan(timeSpan);
//                     }

//                     if (toWhenRunJobConfig?.Value != null)
//                     {
//                         TimeSpan timeSpan = TimeSpan.Parse(toWhenRunJobConfig.Value, CultureInfo.InvariantCulture);
//                         toWhenRunJob = TimeOnly.FromTimeSpan(timeSpan);
//                     }

//                 }

//                 if (runJob == false)
//                 {
//                     Log.Info($"ATSCheckJob: Running job is set to false, skipping...");
//                     continue;
//                 }
//                 if (!Utility.IsCurrentTimeBetween(fromWhenRunJob, toWhenRunJob))
//                 {
//                     Log.Info($"ATSCheckJob: The job will run between {fromWhenRunJob} and {toWhenRunJob}");
//                     continue;
//                 }

//                 ATSCheckBatch? batch;
//                 DateOnly from = startDate;
//                 DateOnly to = DateOnly.FromDateTime(DateTime.Now.AddDays(-1));
//                 List<DateOnly> existDates = new List<DateOnly>();
//                 List<DateOnly> dateList = new List<DateOnly>();

//                 using (var scope = _serviceProvider.CreateScope())
//                 {
//                     IATSCheckBatchService batchService = scope.ServiceProvider.GetRequiredService<IATSCheckBatchService>();
//                     batch = await batchService.GetFirst();
//                     if (batch!=null)
//                     {
//                         from = DateOnly.FromDateTime(batch.FromDate);
//                         to = DateOnly.FromDateTime(batch.ToDate);
//                         batch.BatchStatus = ATSCheckBatchStatus.Ongoing;
//                         await batchService.Update(batch);
//                     }
//                     dateList = Utility.GetDatesBetween(from, to);
//                     //Log.Info($"ATSCheckJob.ExecuteAsync: from date : {from}; to date : {to}");
//                     IATSCheckService btwService = scope.ServiceProvider.GetRequiredService<IATSCheckService>();
//                     existDates = await btwService.GetDistinctDatesAsync();
//                 }

//                 DateTime? dateToFetch = null;
//                 //Log.Info($"ATSCheckJob.ExecuteAsync: dates between : count - {dateList.Count} : {string.Join(";", dateList)}");
//                 //Log.Info($"ATSCheckJob.ExecuteAsync: existDates : count - {existDates.Count} : {string.Join(";", existDates)}");
//                 dateList = dateList.Except(existDates).ToList();
//                 dateList = dateList.OrderByDescending(date => date).ToList();

//                 //Log.Info($"ATSCheckJob.ExecuteAsync: existDates after : count - {dateList.Count} : {string.Join("", dateList)}");

//                 try { dateToFetch = dateList.First().ToDateTime(TimeOnly.MinValue); } catch { }

//                 if (dateToFetch != null)
//                 {
//                     try
//                     {
//                         List<ATSCheck> list = new List<ATSCheck>();
//                         using (var scope = _serviceProvider.CreateScope())
//                         {
//                             IBrokerIntegrationAPI brokerService = scope.ServiceProvider.GetRequiredService<IBrokerIntegrationAPI>();
//                             ResultModel<List<ATSCheck>> result = await brokerService.GetATSCheck(dateToFetch, dateToFetch);
//                             if (!result.Error) list = result.Data;
//                         }

//                         Log.Info($"ATSCheckJob.ExecuteAsync: isBatch = {batch != null} : date: {dateToFetch?.ToString("yyyy-MM-dd")} : count : {list.Count}");

//                         if (list.Count > 0)
//                         {
//                             using (var scope = _serviceProvider.CreateScope())
//                             {
//                                 IATSCheckService btwService = scope.ServiceProvider.GetRequiredService<IATSCheckService>();
//                                 await btwService.CreateAll(list);
//                             }
//                         }

//                     }
//                     catch (Exception ex)
//                     {
//                         Log.Error($"ATSCheckJob.ExecuteAsync: error while fetching data : {ex.Message}");
//                     }
//                 }

//                 dateList.Remove(DateOnly.FromDateTime(dateToFetch ?? DateTime.Now));
//                 if (batch != null && dateList.Count == 0)
//                 {
//                     batch.BatchStatus = ATSCheckBatchStatus.Completed;
//                     batch.EndWhen = DateTime.UtcNow;
//                     using (var scope = _serviceProvider.CreateScope())
//                     {
//                         IATSCheckBatchService batchService = scope.ServiceProvider.GetRequiredService<IATSCheckBatchService>();
//                         await batchService.Update(batch);
//                     }

//                     await SendEmail("ATSCheckFetchDataTask", batch);
//                 }

//             }
//         }

//         private async Task<bool> SendEmail(string templateCode, ATSCheckBatch batch) 
//         {
//             //if (batch.NotificationEmails == null) return false;
//             if (batch?.User?.Email == null) return false;
//             using (var scope = _serviceProvider.CreateScope())
//             {
//                 INotificationTempateService templateService = scope.ServiceProvider.GetRequiredService<INotificationTempateService>();
//                 NotificationTempate? template = await templateService.GetByCode(templateCode);
//                 //List<string> emails = batch.NotificationEmails.Split(";").ToList();
//                 List<string> emails = new List<string>() { (batch.User?.Email ?? "").ToLower() };
//                 List<string>? copies = batch.NotificationEmailCopies?.Split(";").ToList();
//                 if (template != null)
//                 {
//                     string text = template.EmailTemplate ?? "";
//                     text.Replace("{{from]]", batch.FromDate.ToShortDateString());
//                     text.Replace("{{to]]", batch.ToDate.ToShortDateString());
//                     return await Utility.SendEmail(emails, template.EmailSubject??"", text, _emailConfig, copies);
//                 }
//             }
//             return false;
//         }
        
//     }

// }
