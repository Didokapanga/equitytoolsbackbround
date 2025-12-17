using EquityToolsBackground;
using EquityToolsBackground.API;
using EquityToolsBackground.Entities;
using EquityToolsBackground.Logger;
using EquityToolsBackground.Models;
using Microsoft.Extensions.Options;

namespace EquityToolsBackground.Services
{
    public class JobsService
    {
        private readonly IFTPAPI _ftpService;
        private readonly IAFB120CustomerService _customerService;
        private readonly IAFB120StatementService _statementService;
        private readonly IAFB120BatchService _batchService;
        private readonly IProcessNotification _processNotification;
        private readonly IConfigService _configService;
        private readonly EmailConfiguration _emailConfig;
        private readonly AppSettings _appSettings;

        public JobsService(IFTPAPI ftpService, IOptions<EmailConfiguration> emailConfig, IConfigService configService, IAFB120CustomerService customerService, 
            IAFB120StatementService statementService, IAFB120BatchService batchService, IOptions<AppSettings> appSettings,
            IProcessNotification processNotification)
        {
            _ftpService = ftpService;
            _statementService = statementService;
            _batchService = batchService;
            _customerService = customerService;
            _configService = configService;
            _appSettings = appSettings.Value;
            _emailConfig = emailConfig.Value;
            _processNotification = processNotification;
        }

        public async Task<AFB120Batch> AFB120Process(AFB120Batch batch)
        {
            try
            {
                string process = Guid.NewGuid().ToString();
                Log.Info($"AFB120 Job Process Start: process id: {process}");
                ResultModel<List<FTPFile>>? details = null;

                string startDateConfigName = "AFB120StartDate";
                DateOnly fromDate = DateOnly.FromDateTime(DateTime.Now.AddDays(-1));
                Config? startDateConfig = await _configService.Get(startDateConfigName);

                if (startDateConfig == null)
                {
                    startDateConfig = new Config();
                    startDateConfig.Value = fromDate.ToString("yyyy-MM-dd");
                    startDateConfig.Name = startDateConfigName;
                    startDateConfig.Description = "Start Automatic AFB120 Job from date";
                    startDateConfig.Value2 = DateTime.UtcNow.ToString();
                    startDateConfig.IsConfigurable = true;
                    startDateConfig.ValueType = "DateOnly";
                    await _configService.Create(startDateConfig);
                } 
                else
                {
                    try
                    {
                        fromDate = DateOnly.Parse(startDateConfig.Value ?? "");
                    }catch(Exception) { }
                }
                
                string exceptDaysConfigName = "AFB120ExceptDay";
                List<string> exceptDays = new List<string>() { "Sunday" };
                Config? exceptDaysConfig = await _configService.Get(exceptDaysConfigName);

                if (exceptDaysConfig == null)
                {
                    exceptDaysConfig = new Config();
                    exceptDaysConfig.Value = string.Join(",", exceptDays);
                    exceptDaysConfig.Name = exceptDaysConfigName;
                    exceptDaysConfig.Description = "Send AFB 120 alert when statements are not found except when regarding theses days of week";
                    exceptDaysConfig.Value2 = DateTime.UtcNow.ToString();
                    exceptDaysConfig.IsConfigurable = true;
                    exceptDaysConfig.ValueType = "List_string";
                    await _configService.Create(exceptDaysConfig);
                }
                else
                {
                    try
                    {
                        exceptDays = (exceptDaysConfig.Value??"").Split(",").ToList();
                    }
                    catch (Exception) { }
                }

                string exceptDatesConfigName = "AFB120ExcepDates";
                List<DateOnly> exceptDates = new List<DateOnly>() { new DateOnly(2024, 12, 25), new DateOnly(2025, 1, 1) };
                Config? exceptDatesConfig = await _configService.Get(exceptDatesConfigName);

                if (exceptDatesConfig == null)
                {
                    exceptDatesConfig = new Config();
                    exceptDatesConfig.Value = string.Join(",", exceptDates.Select(x => x.ToShortDateString()));
                    exceptDatesConfig.Name = exceptDatesConfigName;
                    exceptDatesConfig.Description = "Send AFB 120 alert when statements are not found except when regarding theses dates";
                    exceptDatesConfig.Value2 = DateTime.UtcNow.ToString();
                    exceptDatesConfig.IsConfigurable = true;
                    exceptDatesConfig.ValueType = "List_DateOnly";
                    await _configService.Create(exceptDatesConfig);
                }
                else
                {
                    try
                    {
                        exceptDates = (exceptDatesConfig.Value ?? "").Split(",").Select(x => DateOnly.Parse(x)).ToList();
                    }
                    catch (Exception) { }
                }

                //get list of all dates that no statement exist
                //DateTime fromDate = _appSettings.AFB120StartDate.ToDateTime(new TimeOnly(0, 0, 0));
                DateTime toDate = DateTime.Now.AddDays(-1);

                Log.Info($"AFB120 Job Process Start: process id: {process}: FromDate: {fromDate.ToString("yyyy-MM-dd")} - ToDate: {toDate.ToString("yyyy-MM-dd")}");

                List<DateOnly> noStatementDates = await _statementService.GetAllDatesWithNoStatement(fromDate.ToDateTime(new TimeOnly()), toDate);
                List<DateOnly> daysOfNoStatement = new List<DateOnly>();
                foreach (var item in noStatementDates)
                {
                    if (!exceptDays.Select(x => x.ToLower()).Contains(item.DayOfWeek.ToString().ToLower()))
                    {
                        daysOfNoStatement.Add(item);
                    }
                }
                daysOfNoStatement = daysOfNoStatement.Except(exceptDates).ToList();

                if (daysOfNoStatement.Count == 0)
                {
                    batch.BatchStatus = AFBBatchStatus.NoMoreDate;
                    Log.Info($"AFB120 Job Process End: NoMoreDate: process id: {process}");
                    return batch;
                }

                batch.Dates = string.Join(";", daysOfNoStatement.Select(x => x.ToString("yyyy-MM-dd")));

                Log.Info($"AFB120 Job Process Getting statement list for dates: {batch.Dates}: process id: {process}");

                string errorMessage = "";
                try
                {
                    // Log.Info($"AFB120 Job Process Getting statement list: process id: {process}");
                    // details = await _ftpService.GetAFB120List(noStatementDates);
                    // //if (details.Error) throw new Exception(details.ResponseMessage);
                    // errorMessage = details.ResponseMessage;
                    int blockSize = _appSettings.AFB120DaysBlockSize;
                    List<FTPFile> ftpFiles = new List<FTPFile>();

                    for (int i = 0; i < daysOfNoStatement.Count; i += blockSize)
                    {
                        var subset = daysOfNoStatement
                            .Skip(i)
                            .Take(blockSize)
                            .ToList();

                        if(subset.Count == 0) continue;

                        Log.Info($"AFB120 Job Process Getting statement chuncked list: dates - {string.Join(";", subset.Select(x => x.ToString()))}: process id: {process}");
                        details = await _ftpService.GetAFB120List(subset);
                        ftpFiles.AddRange(details.Data);
                        Log.Info($"AFB120 Job Process Getting statement list: AFB120 count : {details.Data?.Count}; error: {details.ResponseMessage}");
                        //if (details.Error) throw new Exception(details.ResponseMessage);
                        errorMessage = details.ResponseMessage;
                    }

                    if(details!=null) details.Data = ftpFiles;
                }
                catch (Exception ex)
                {
                    errorMessage = ex.Message;
                    Log.Error($"AFB120 Job Process download error: process id: {process}: {ex.Message}: {ex.InnerException?.Message}");
                    Log.Info($"AFB120 Job Process End: Error getting statements list: process id: {process}");
                }

                if (details == null || details.Error || details.Data == null || (details.Data?.Count ?? 0) == 0)
                {
                    string noStatementAlertOnConfigName = "AFB120SendEmailToAdminsIfNoStatementFoundHour";
                    TimeOnly noStatementAlertOn = new TimeOnly(8, 0, 0);

                    Config? noStatementAlertOnConfig = await _configService.Get(noStatementAlertOnConfigName);

                    if (noStatementAlertOnConfig == null)
                    {
                        noStatementAlertOnConfig = new Config();
                        noStatementAlertOnConfig.Value = noStatementAlertOn.ToString("HH:mm:ss");
                        noStatementAlertOnConfig.Name = noStatementAlertOnConfigName;
                        noStatementAlertOnConfig.Description = "AFB 120 Send Alert on No Statement is Found on time";
                        noStatementAlertOnConfig.Value2 = DateTime.UtcNow.ToString();
                        noStatementAlertOnConfig.IsConfigurable = true;
                        noStatementAlertOnConfig.ValueType = "TimeOnly";
                        await _configService.Create(noStatementAlertOnConfig);
                    }
                    else
                    {
                        try
                        {
                            noStatementAlertOn = TimeOnly.Parse(noStatementAlertOnConfig.Value ?? "");
                        }
                        catch (Exception) { }
                    }

                    if (TimeOnly.FromDateTime(DateTime.Now) >= noStatementAlertOn && daysOfNoStatement.Count > 0)
                    {
                        //send emails to administrators that could not send statement to customers
                        //si on attient 10:00 et que rien n'est encore envoyé pour la journée en cours envoyer un email aux administrateurs
                        //sauf si les jours en questions sont des jours dans AFB120ExceptDay
                        string dates = string.Join(", ", daysOfNoStatement.Select(x => x.ToString("dd/MM/yyyy")));
                        
                        var map = new Dictionary<string, string>();
                        map["{{dates}}"] = dates;
                        map["{{date}}"] = dates;
                        map["{{errorMessage}}"] = errorMessage;
                        await _processNotification.Send("AFB120ProcessError", map: map, isIndividual: false);

                        batch.BatchStatus = AFBBatchStatus.Error;
                        batch.Comment = errorMessage;
                    } 
                    else
                    {
                        batch.BatchStatus = AFBBatchStatus.NoStatementFound;
                        batch.Comment = "No statement found";
                        Log.Info($"AFB120 Job Process End: NoStatementFound: process id: {process}");
                    }
                    return batch;
                }

                //int sent = 0;
                //List<AFB120Statement> statementsNoCustomer = new List<AFB120Statement>();
                ////List<AFB120Statement> statementsErrorSending = new List<AFB120Statement>();
                //List<AFB120Statement> statementsEmptyContent = new List<AFB120Statement>();
                //List<AFB120Statement> statements = new List<AFB120Statement>();
                //List<AFB120Statement> sentStatement = new List<AFB120Statement>();
                //List<AFB120Statement> sentErrorStatement = new List<AFB120Statement>();

                //Log.Info($"AFB120 Job Process Getting statement list: process id: {process}, list count: {details.Data?.Count}");
                //for (int i = 0; i < details.Data?.Count; i++)
                //{
                //    DateOnly statementDate = details.Data[i].AFB120Date ?? DateOnly.FromDateTime(DateTime.Now);
                //    string prefixName = EquityToolsBackground.Utils.Utility.GetPrefixName(details.Data[i].FileName);

                //    List<AFB120Customer> customers = new List<AFB120Customer>();
                //    try
                //    {
                //        customers = await _customerService.GetByPrefixName(prefixName);
                //    }
                //    catch (Exception)
                //    {

                //    }

                //    if (customers.Count > 0)
                //    {
                //        foreach (var item in customers)
                //        {
                //            //Ajouter les détails des statements ici
                //            //statement.Details
                //            AFB120Statement statement = new AFB120Statement();
                //            statement.StatementDate = statementDate.ToDateTime(new TimeOnly());
                //            statement.EmailSentStatus = statement.Content.IsNullOrEmpty() 
                //                ? EmailSentStatus.EmptyContent 
                //                : EmailSentStatus.Created;
                //            statement.Content = details.Data[i].Content;
                //            statement.LastModifiedDate = details.Data[i].Date;
                //            statement.FileName = details.Data[i].FileName;
                //            statement.BatchId = batch.BatchId;
                //            statement.CustomerId = item.CustomerId;
                //            statement.Customer = item;

                //            AFB120Statement stm = new AFB120Statement();
                //            AFB120Statement? st = await _statementService.Create(statement);
                //            if(statement.Content.IsNullOrEmpty())
                //            {
                //                statementsEmptyContent.Add(st ?? statement);
                //            }
                //            else
                //            {
                //                statements.Add(st ?? statement);
                //            }

                //            if (st == null)
                //            {
                //                //TODO faire quelque chose, une erreur lors de la création du statement
                //            }
                //        }
                //    }
                //    else
                //    {
                //        AFB120Statement statement = new AFB120Statement();
                //        statement.StatementDate = statementDate.ToDateTime(new TimeOnly());
                //        statement.EmailSentStatus = EmailSentStatus.Created;
                //        statement.Content = details.Data[i].Content;
                //        statement.LastModifiedDate = details.Data[i].Date;
                //        statement.FileName = details.Data[i].FileName;
                //        statement.BatchId = batch.BatchId;
                //        statement.EmailSentStatus = EmailSentStatus.NoCustomer;

                //        //Ajouter les détails des statements ici
                //        //statement.Details
                //        //will send that to admins for sending manually
                //        statement.Comment = $"The customer doesn't exist, kindly add the customer with prefix '{prefixName}' for next job.";
                //        AFB120Statement? st = await _statementService.Create(statement);
                //        statements.Add(st ?? statement);
                //        statementsNoCustomer.Add(st ?? statement);
                //        if (st == null)
                //        {
                //            //TODO faire quelque chose, une erreur lors de la création du statement
                //        }
                //    }

                //}


                ////send email to the customer here
                ////send to many customers depending on NumSuite
                //foreach (var statement in statements)
                //{
                //    if(statement.Customer!=null)
                //    {
                //        bool emailSent = await EquityToolsBackground.Utils.Utility.SendStatementToCustomer(statement, 
                //            _appSettings.AFB120EmailSubject, _appSettings.AFB120EmailContent, 
                //            _appSettings.AFB120SplitEmailsChar, _emailConfig);
                //        if (emailSent)
                //        {
                //            statement.EmailSentStatus = EmailSentStatus.Sent;
                //            statement.SentWhen = DateTime.UtcNow;
                //            sentStatement.Add(statement);
                //        }
                //        else
                //        {
                //            statement.EmailSentStatus = EmailSentStatus.Error;
                //            statement.Comment = "An error occured when sending the email";
                //            sentErrorStatement.Add(statement);
                //        }
                //        await _statementService.Update(statement);
                //    }
                //}

                ////envoyer les emails pour tous les statements dont les clients n'ont pas été trouvés
                //if (statementsNoCustomer.Count > 0)
                //{
                //    string dates = string.Join(", ", statementsNoCustomer
                //        .Select(x => x.StatementDate.ToString("dd/MM/yyyy")).Distinct());
                //    string subject4 = _appSettings.AFB120EmailSubjectNoCustomer.Replace("{{dates}}", dates);
                //    string body4 = _appSettings.AFB120EmailContentNoCustomer.Replace("{{dates}}", dates)
                //        .Replace("{{customers}}", string.Join(", ", statementsNoCustomer.Select(x => x.FileName)));
                //    Dictionary<string, byte[]> attachements = new Dictionary<string, byte[]>(); ;
                //    foreach (var item in statementsNoCustomer)
                //    {
                //        attachements[item.FileName] = Encoding.ASCII.GetBytes(item.Content); ;
                //    }
                //    bool noCustomerSent = await EquityToolsBackground.Utils.Utility.SendEmail(_appSettings.AFB120Admins, subject4, body4,
                //        _emailConfig, _appSettings.AFB120CopyAdmins, attachements);
                //    if(!noCustomerSent)
                //    {
                //        Log.Info("Email not sent, resending...");
                //        await EquityToolsBackground.Utils.Utility.SendEmail(_appSettings.AFB120Admins, subject4, body4,
                //        _emailConfig, _appSettings.AFB120CopyAdmins, attachements);
                //    }
                //}

                ////envoyer le mail de confirmation aux admins que les clients ont reçu les relevés
                //string datesNo = string.Join(", ", daysOfNoStatement.Select(x => x.ToString("dd/MM/yyyy")));
                //string subject2 = _appSettings.AFB120EmailSubjectStatus.Replace("{{date}}", datesNo);
                //string body2 = _appSettings.AFB120EmailContentStatus.Replace("{{date}}", datesNo)
                //    .Replace("{{total}}", details.Data?.Count.ToString())
                //    .Replace("{{recipient}}", (statements.Count + statementsEmptyContent.Count + statementsNoCustomer.Count).ToString())
                //    .Replace("{{success}}", sentStatement.Select(x => new { x.FileName })
                //                                        .Distinct().ToList().Count.ToString())
                //    .Replace("{{success_recipient}}", sentStatement.Count.ToString())
                //    .Replace("{{failed}}", sentErrorStatement.Select(x => new { x.FileName })
                //                                        .Distinct().ToList().Count.ToString())
                //    .Replace("{{failed_recipient}}", sentErrorStatement.Count.ToString())
                //    .Replace("{{failed_list}}", string.Join("; ", sentErrorStatement
                //                                        .Select(x => $"{x.FileName.Split(".").First()} ({x.Customer?.Email})")
                //                                        .Distinct()))
                //    .Replace("{{empty}}", statementsEmptyContent.Select(x => new { x.FileName })
                //                                        .Distinct().ToList().Count.ToString())
                //    .Replace("{{empty_recipient}}", statementsEmptyContent.Count.ToString())
                //    .Replace("{{empty_list}}", string.Join(", ", statementsEmptyContent
                //            .Select(x => EquityToolsBackground.Utils.Utility.GetPrefixName(x.FileName)).Distinct()))
                //    .Replace("{{no_email}}", statementsNoCustomer.Count.ToString())
                //    .Replace("{{no_email_list}}", string.Join(", ", statementsNoCustomer.Select(x => EquityToolsBackground.Utils.Utility.GetPrefixName(x.FileName)).Distinct()));
                //bool resumeSent = await EquityToolsBackground.Utils.Utility.SendEmail(_appSettings.AFB120Admins, subject2, body2, 
                //    _emailConfig, _appSettings.AFB120CopyAdmins);
                //if(!resumeSent)
                //{
                //    Log.Info("Email not sent, resending...");
                //    await EquityToolsBackground.Utils.Utility.SendEmail(_appSettings.AFB120Admins, subject2, body2,
                //    _emailConfig, _appSettings.AFB120CopyAdmins);
                //}

                //Log.Info($"AFB120 Job Process total sent: process id: {process}, sent: {sent}");

                //Log.Info($"AFB120 Job Process End: process id: {process}");

                ////count, CountNoCustomerExist, CountSendingNoEmail, CountSendingFailed, Status(Error, Success, NoStatementFound, NoMoreDate), Dates Concerned
                //batch.Count = details.Data?.Count ?? 0;
                //batch.CountSentEmail = sent;
                //batch.CountNoCustomerExist = statementsNoCustomer.Count;
                //batch.CountSendingFailed = sentErrorStatement.Count;
                //batch.BatchStatus = AFBBatchStatus.Success;

                batch = await _batchService.RunJob(details.Data ?? new List<FTPFile>(), batch, process,
                            _customerService, _statementService, _emailConfig,
                            daysOfNoStatement.Select(x => x.ToString("dd/MM/yyyy")).ToList());
            } 
            catch (Exception)
            {
                batch.BatchStatus = AFBBatchStatus.Error;
            }

            return batch;
        }

        public async Task AFB120ManualProcess(DateOnly date, AFB120Batch batch)
        {
            try
            {
                string process = Guid.NewGuid().ToString();
                Log.Info($"AFB120 Manual Job Process Start: process id: {process}");
                ResultModel<List<FTPFile>>? details = null;

                Log.Info($"AFB120 Manual Job Process Start: process id: {process}: Date: {date.ToString("yyyy-MM-dd")}");

                batch.Dates = date.ToString("yyyy-MM-dd");

                string errorMessage = "";
                try
                {
                    Log.Info($"AFB120 Manual Job Process Getting statement list: process id: {process}");
                    details = await _ftpService.GetAFB120List(new List<DateOnly> { date });
                    //if (details.Error) throw new Exception(details.ResponseMessage);
                    errorMessage = details.ResponseMessage;
                }
                catch (Exception ex)
                {
                    errorMessage = ex.Message;
                    Log.Error($"AFB120 Manual Job Process download error: process id: {process}: {ex.Message}: {ex.InnerException?.Message}");
                    Log.Info($"AFB120 Manual Job Process End: Error getting statements list: process id: {process}");
                }

                if (details == null || details.Error || details.Data == null || (details.Data?.Count ?? 0) == 0)
                {
                    //send emails to administrators that could not send statement to customers
                    //si on attient 10:00 et que rien n'est encore envoyé pour la journée en cours envoyer un email aux administrateurs
                    //sauf si les jours en questions sont des jours dans AFB120ExceptDay

                    batch = await _batchService.RunJob(new List<FTPFile>(), batch, process,
                                _customerService, _statementService, _emailConfig,
                                new List<string> { date.ToString("yyyy-MM-dd") });
                    batch.BatchStatus = AFBBatchStatus.Error;
                    batch.Comment = errorMessage;
                }
                else
                {

                    //daysOfNoStatement.Select(x => x.ToString("dd/MM/yyyy"))

                    batch = await _batchService.RunJob(details.Data ?? new List<FTPFile>(), batch, process,
                        _customerService, _statementService, _emailConfig,
                        new List<string> { date.ToString("yyyy-MM-dd") });

                }

            }
            catch (Exception ex)
            {
                batch.BatchStatus = AFBBatchStatus.Error;
                batch.Comment = ex.Message;
            }

            try
            {
                await _batchService.Update(batch);
            } catch (Exception)
            {

            }
        }

    }
}
