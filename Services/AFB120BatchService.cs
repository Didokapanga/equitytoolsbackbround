using Microsoft.EntityFrameworkCore;
using System.Net;
using EquityToolsBackground.DbContexts;
using EquityToolsBackground.Logger;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Diagnostics;
using System.Text;
using EquityToolsBackground.Models;
using System;
using EquityToolsBackground.Services;
using EquityToolsBackground.Entities;

namespace EquityToolsBackground.Services
{
    public interface IAFB120BatchService
    {
        Task<AFB120Batch?> Create(AFB120Batch batch);

        Task<AFB120Batch?> Get(int id);

        Task<List<AFB120Batch>> GetLast();
        
        Task Update(AFB120Batch batch);

        Task Delete(int id);

        Task<bool> CreateAll(List<AFB120Batch> batchs);

        Task<List<AFB120Batch>> GetAll();

        Task<AFB120Batch> RunJob(List<FTPFile> files, AFB120Batch batch, string process,
            IAFB120CustomerService customerService, IAFB120StatementService statementService,
            EmailConfiguration emailConfig, List<string> daysOfNoStatement);
    }

    public class AFB120BatchService : IAFB120BatchService
    {
        private readonly EquityToolsDBContext _context;
        private readonly AppSettings _appSettings;
        private readonly IProcessNotification _processNotification;
        private readonly INotificationTempateService _notificationTempateService;

        public AFB120BatchService(EquityToolsDBContext context, INotificationTempateService notificationTempateService, IOptions<AppSettings> appSettings, IProcessNotification processNotification)
        {
            _context = context;
            _appSettings = appSettings.Value;
            _processNotification = processNotification;
            _notificationTempateService = notificationTempateService;
        }

        public async Task<AFB120Batch?> Create(AFB120Batch batch)
        {
            this._context.AFB120Batches.Add(batch);
            try
            {
                int result = await this._context.SaveChangesAsync();
                if (result <= 0) return null;
            }
            catch (Exception ex)
            {
                Log.Error($"Create batch error: {ex.Message}: {ex.InnerException?.Message}");
                return null;
            }
            return await Get(batch.BatchId);
        }

        public async Task<bool> CreateAll(List<AFB120Batch> batchs)
        {
            this._context.AFB120Batches.AddRange(batchs);
            try
            {
                int result = await this._context.SaveChangesAsync();
                return result > 0;
            }
            catch (Exception ex)
            {
                Log.Error($"Create batchs error: {ex.Message}: {ex.InnerException?.Message}");
            }
            return false;
        }

        public async Task<List<AFB120Batch>> GetAll()
        {
            return await _context.AFB120Batches
                       .ToListAsync();
        }
        
        public async Task<AFB120Batch?> Get(int id)
        {
            return await _context.AFB120Batches
                       .Where(s => s.BatchId == id)
                       .FirstOrDefaultAsync();
        }
        
        public async Task<List<AFB120Batch>> GetLast()
        {
            AFB120Batch? running = await _context.AFB120Batches
                        .Where(x => x.BatchStatus == AFBBatchStatus.Running)
                        .OrderByDescending(x => x.BatchId)
                        .FirstOrDefaultAsync();
            AFB120Batch? success = await _context.AFB120Batches
                        .Where(x => x.BatchStatus == AFBBatchStatus.Success)
                        .OrderByDescending(x => x.BatchId)
                        .FirstOrDefaultAsync();
            AFB120Batch? last = await _context.AFB120Batches
                        .OrderByDescending(x => x.BatchId)
                        .FirstOrDefaultAsync();
            //et que aucun autre batch suivant porte les mêmes dates avec statuts Running et Success
            //todo il va rester un souci: 
            AFB120Batch? noStatementFound = await _context.AFB120Batches
                        .Where(x => (x.BatchStatus == AFBBatchStatus.NoStatementFound &&
                            !(x.Dates == null || x.Dates == "")) || x.BatchStatus == AFBBatchStatus.Error)
                        .OrderByDescending(x => x.BatchId)
                        .FirstOrDefaultAsync();
            bool useNoStatementFound = false;
            if (noStatementFound != null)
            {
                List<AFB120Batch> statements = await _context.AFB120Batches
                        .Where(x => x.BatchId > noStatementFound.BatchId && x.Dates == noStatementFound.Dates &&
                            (x.BatchStatus == AFBBatchStatus.Success || x.BatchStatus == AFBBatchStatus.Running))
                        .OrderByDescending(x => x.BatchId)
                        .ToListAsync();
                if (statements.IsNullOrEmpty()) useNoStatementFound = true;
            }

            List <AFB120Batch> returnList = new List<AFB120Batch>();
            if (last != null) returnList.Add(last);
            if (running!=null) returnList.Add(running);
            if (success != null) returnList.Add(success);
            if (useNoStatementFound && noStatementFound != null) returnList.Add(noStatementFound);
            return returnList;
        }

        public async Task Delete(int id)
        {
            var batch = await this._context.AFB120Batches.FindAsync(id);
            await Update(batch);
        }

        public async Task Update(AFB120Batch batch)
        {
            this._context.Entry(batch).State = EntityState.Modified;
            await this._context.SaveChangesAsync();
        }
        
        public async Task<AFB120Batch> RunJob(List<FTPFile> files, AFB120Batch batch, string process, 
            IAFB120CustomerService customerService, IAFB120StatementService statementService, 
            EmailConfiguration emailConfig, List<string> daysOfNoStatement)
        {
            int sent = 0;

            List<AFB120Statement> statementsNoCustomer = new List<AFB120Statement>();
            //List<AFB120Statement> statementsErrorSending = new List<AFB120Statement>();
            List<AFB120Statement> statementsEmptyContent = new List<AFB120Statement>();
            List<AFB120Statement> statements = new List<AFB120Statement>();
            List<AFB120Statement> sentStatement = new List<AFB120Statement>();
            List<AFB120Statement> sentErrorStatement = new List<AFB120Statement>();

            Log.Info($"AFB120 Job Process Getting statement list: process id: {process}, list count: {files?.Count}");
            for (int i = 0; i < files.Count; i++)
            {
                DateOnly statementDate = files[i].AFB120Date ?? DateOnly.FromDateTime(DateTime.Now);
                string prefixName = Utils.Utility.GetPrefixName(files[i].FileName);

                List<AFB120Customer> customers = new List<AFB120Customer>();
                try
                {
                    customers = await customerService.GetByPrefixName(prefixName);
                }
                catch (Exception)
                {

                }

                if (customers.Count > 0)
                {
                    foreach (var item in customers)
                    {
                        //Ajouter les détails des statements ici
                        //statement.Details
                        AFB120Statement statement = new AFB120Statement();
                        statement.StatementDate = statementDate.ToDateTime(new TimeOnly());
                        statement.EmailSentStatus = statement.Content.IsNullOrEmpty()
                            ? EmailSentStatus.EmptyContent
                            : EmailSentStatus.Created;
                        statement.Content = files[i].Content;
                        statement.LastModifiedDate = files[i].Date;
                        statement.FileName = files[i].FileName;
                        statement.BatchId = batch.BatchId;
                        statement.CustomerId = item.CustomerId;
                        statement.Customer = item;

                        AFB120Statement stm = new AFB120Statement();
                        AFB120Statement? st = await statementService.Create(statement);
                        if (statement.Content.IsNullOrEmpty())
                        {
                            statementsEmptyContent.Add(st ?? statement);
                        }
                        else
                        {
                            statements.Add(st ?? statement);
                        }

                        if (st == null)
                        {
                            //TODO faire quelque chose, une erreur lors de la création du statement
                        }
                    }
                }
                else
                {
                    AFB120Statement statement = new AFB120Statement();
                    statement.StatementDate = statementDate.ToDateTime(new TimeOnly());
                    statement.EmailSentStatus = EmailSentStatus.Created;
                    statement.Content = files[i].Content;
                    statement.LastModifiedDate = files[i].Date;
                    statement.FileName = files[i].FileName;
                    statement.BatchId = batch.BatchId;
                    statement.EmailSentStatus = EmailSentStatus.NoCustomer;

                    //Ajouter les détails des statements ici
                    //statement.Details
                    //will send that to admins for sending manually
                    statement.Comment = $"The customer doesn't exist, kindly add the customer with prefix '{prefixName}' for next job.";
                    AFB120Statement? st = await statementService.Create(statement);
                    statements.Add(st ?? statement);
                    statementsNoCustomer.Add(st ?? statement);
                    if (st == null)
                    {
                        //TODO faire quelque chose, une erreur lors de la création du statement
                    }
                }

            }

            NotificationTempate? template = await _notificationTempateService.GetByCode("AFB120CustomerStatementTemplate");
            
            if(template==null)
            {
                batch.BatchStatus = AFBBatchStatus.Error;
                batch.Comment = "No Email template is definded for process AFB120CustomerStatementTemplate. Kindly define the template for the next job.";
                return batch;
            }
            
            string body = template.EmailTemplate ?? "";
            string subject = template.EmailSubject ?? "";

            //send email to the customer here
            //send to many customers depending on NumSuite
            foreach (var statement in statements)
            {
                if (statement.Customer != null)
                {
                    bool emailSent = await Utils.Utility.SendStatementToCustomer(statement,
                        subject, body, _appSettings.AFB120SplitEmailsChar, emailConfig);
                    if (emailSent)
                    {
                        statement.EmailSentStatus = EmailSentStatus.Sent;
                        statement.SentWhen = DateTime.UtcNow;
                        sentStatement.Add(statement);
                    }
                    else
                    {
                        statement.EmailSentStatus = EmailSentStatus.Error;
                        statement.Comment = "An error occured when sending the email";
                        sentErrorStatement.Add(statement);
                    }
                    await statementService.Update(statement);
                }
            }

            //envoyer les emails pour tous les statements dont les clients n'ont pas été trouvés
            if (statementsNoCustomer.Count > 0)
            {
                string dates = string.Join(", ", statementsNoCustomer
                    .Select(x => x.StatementDate.ToString("dd/MM/yyyy")).Distinct());

                Dictionary<string, byte[]> attachements = new Dictionary<string, byte[]>(); ;
                foreach (var item in statementsNoCustomer)
                {
                    attachements[item.FileName] = Encoding.ASCII.GetBytes(item.Content); ;
                }

                var map2 = new Dictionary<string, string>();
                map2["{{dates}}"] = dates;
                map2["{{customers}}"] = string.Join(", ", statementsNoCustomer.Select(x => x.FileName));
                await _processNotification.Send("AFB120CustomerNotFound", map: map2, isIndividual: false, attachements: attachements);

            }

            //envoyer le mail de confirmation aux admins que les clients ont reçu les relevés
            string datesNo = string.Join(", ", daysOfNoStatement);
            
            var map = new Dictionary<string, string>();
            map["{{date}}"] = datesNo;
            map["{{total}}"] = files?.Count.ToString() ?? "";
            map["{{recipient}}"] = (statements.Count + statementsEmptyContent.Count + statementsNoCustomer.Count).ToString();
            map["{{success}}"] = sentStatement.Select(x => new { x.FileName }).Distinct().ToList().Count.ToString();
            map["{{success_recipient}}"] = sentStatement.Count.ToString();
            map["{{failed}}"] = sentErrorStatement.Select(x => new { x.FileName }).Distinct().ToList().Count.ToString();
            map["{{failed_recipient}}"] = sentErrorStatement.Count.ToString();
            map["{{failed_list}}"] = string.Join("; ", sentErrorStatement.Select(x => $"{x.FileName.Split(".").First()} ({x.Customer?.Email})").Distinct());
            map["{{empty}}"] = statementsEmptyContent.Select(x => new { x.FileName }).Distinct().ToList().Count.ToString();
            map["{{empty_recipient}}"] = statementsEmptyContent.Count.ToString();
            map["{{empty_list}}"] = string.Join(", ", statementsEmptyContent.Select(x => Utils.Utility.GetPrefixName(x.FileName)).Distinct());
            map["{{no_email}}"] = statementsNoCustomer.Count.ToString();
            map["{{no_email_list}}"] = string.Join(", ", statementsNoCustomer.Select(x => Utils.Utility.GetPrefixName(x.FileName)).Distinct());
            
            await _processNotification.Send("AFB120ProcessResume", map: map, isIndividual: false);

            Log.Info($"AFB120 Job Process total sent: process id: {process}, sent: {sent}");

            Log.Info($"AFB120 Job Process End: process id: {process}");

            //count, CountNoCustomerExist, CountSendingNoEmail, CountSendingFailed, Status(Error, Success, NoStatementFound, NoMoreDate), Dates Concerned
            batch.Count = files?.Count ?? 0;
            batch.CountSentEmail = sent;
            batch.CountNoCustomerExist = statementsNoCustomer.Count;
            batch.CountSendingFailed = sentErrorStatement.Count;
            batch.BatchStatus = AFBBatchStatus.Success;

            return batch;
        }

    }
}
