using Microsoft.EntityFrameworkCore;
using EquityToolsBackground.DbContexts;
using EquityToolsBackground.Logger;
using Microsoft.Extensions.Options;
using EquityToolsBackground.Utils;
using EquityToolsBackground.Entities;
using EquityToolsBackground.Models;

namespace EquityToolsBackground.Services
{
    public interface IAFB120StatementService
    {
        Task<AFB120Statement?> Create(AFB120Statement statement);

        Task<AFB120Statement?> Get(int id);

        Task<List<AFB120Statement>> GetAll();
        
        Task<ObjectList<AFB120StatementResponse>> GetByPage(DateOnly? statementDate = null, EmailSentStatus? status = null, int? customerId = null, int page = 1, int pageSize = 10);

        Task<List<DateOnly>> GetAllDatesWithNoStatement(DateTime fromDate, DateTime toDate);

        Task<List<AFB120Statement>> GetByDate(DateTime date);
        
        Task Update(AFB120Statement statement);

        Task Delete(int id);

        Task<bool> CreateAll(List<AFB120Statement> statements);

        Task<List<AFB120Statement>> GetByPrefix(string fileName);
        Task<List<AFB120Statement>> GetByStatementDate(DateOnly statementDate);
    }

    public class AFB120StatementService : IAFB120StatementService
    {
        private readonly EquityToolsDBContext _context;
        private readonly AppSettings _appSettings;

        public AFB120StatementService(EquityToolsDBContext context, IOptions<AppSettings> appSettings)
        {
            _context = context;
            _appSettings = appSettings.Value;
        }

        public async Task<AFB120Statement?> Create(AFB120Statement statement)
        {
            this._context.AFB120Statements.Add(statement);
            try
            {
                int result = await this._context.SaveChangesAsync();
                if (result <= 0) return null;
            }
            catch (Exception ex)
            {
                Log.Error($"Create statement error: {ex.Message}: {ex.InnerException?.Message}");
                return null;
            }
            return await Get(statement.StatementId);
        }

        public async Task<bool> CreateAll(List<AFB120Statement> statements)
        {
            this._context.AFB120Statements.AddRange(statements);
            try
            {
                int result = await this._context.SaveChangesAsync();
                return result > 0;
            }
            catch (Exception ex)
            {
                Log.Error($"Create statements error: {ex.Message}: {ex.InnerException?.Message}");
            }
            return false;
        }

        public async Task<AFB120Statement?> Get(int id)
        {
            return await _context.AFB120Statements
                       .Where(s => s.StatementId == id)
                       .Include(x => x.Customer)
                       .FirstOrDefaultAsync();
        }

        public async Task<List<AFB120Statement>> GetAll()
        {
            return await _context.AFB120Statements
                       .Include(x => x.Customer)
                       .ToListAsync();
        }
        
        public async Task<ObjectList<AFB120StatementResponse>> GetByPage(DateOnly? statementDate = null, EmailSentStatus? status = null, int? customerId = null, int page = 1, int pageSize = 10)
        {
            DateTime? date = statementDate?.ToDateTime(new TimeOnly(0));
            IQueryable<AFB120Statement> query = _context.AFB120Statements
                                            .Where(x => (statementDate == null ? true : (x.StatementDate == date)) && 
                                                (status == null ? true : (x.EmailSentStatus == status)) && 
                                                (customerId == null ? true : (x.CustomerId == customerId)))
                                            .Include(x => x.Customer)
                                            .OrderByDescending(x => x.StatementDate);

            var count = query.Count();

            ObjectList<AFB120StatementResponse> objectList = new ObjectList<AFB120StatementResponse>();
            objectList.Total = count;

            var skip = (page - 1) * pageSize;
            objectList.List = await query.Skip(skip).Take(pageSize).Select(x => x.ToResponse()).ToListAsync();
            return objectList;
        }
        
        public async Task<List<AFB120Statement>> GetByStatementDate(DateOnly statementDate)
        {
            DateTime? date = statementDate.ToDateTime(new TimeOnly(0));
            return await _context.AFB120Statements
                        .Where(x => x.StatementDate == date)
                       .Include(x => x.Customer)
                       .ToListAsync();
        }
        
        public async Task<List<AFB120Statement>> GetByPrefix(string fileName)
        {
            //Log.Info($"AFB120StatementService.GetByPrefix: in");
            string prefixName = Utility.GetPrefixName(fileName);
            //Log.Info($"AFB120StatementService.GetByPrefix: prefixName{prefixName}");
            var list = await _context.AFB120Statements
                .Include(x => x.Customer)
                .Where(x => x.EmailSentStatus == EmailSentStatus.NoCustomer)
                .ToListAsync();
            List< AFB120Statement > result = new List<AFB120Statement> ();
            foreach ( var x in list)
            {
                string prefixName2 = Utility.GetPrefixName(x.FileName);
                //Log.Info($"AFB120StatementService.GetByPrefix: in for: prefixName{prefixName2}");
                if (prefixName == prefixName2) result.Add(x);
            }
            //Log.Info($"AFB120StatementService.GetByPrefix: end");
            return result;
        }
        
        public async Task<List<DateOnly>> GetAllDatesWithNoStatement(DateTime fromDate, DateTime toDate)
        {
            List<DateTime> datesBetween = Enumerable.Range(0, 1 + toDate.Subtract(fromDate).Days)
                .Select(offset => fromDate.AddDays(offset))
                .ToList();
            Log.Info($"AFB120StatementService.GetAllDatesWithNoStatement: datesBetween: {string.Join(", ", datesBetween.Select(x => x.ToString("yyyy-MM-dd")))}");
            List<DateTime> dates = await _context.AFB120Statements
                        .Select(x => x.StatementDate)
                        .Distinct()
                        .ToListAsync();
            Log.Info($"AFB120StatementService.GetAllDatesWithNoStatement: dates already processed: {string.Join(", ", dates.Select(x => x.ToString("yyyy-MM-dd")))}");
            List<DateOnly> returnDates = new List<DateOnly>();
            returnDates = datesBetween.Except(dates).Select(x => DateOnly.FromDateTime(x)).ToList();
            Log.Info($"AFB120StatementService.GetAllDatesWithNoStatement: dates between except dates already processed: {string.Join(", ", returnDates.Select(x => x.ToString("yyyy-MM-dd")))}");
            return returnDates;
        }
        
        public async Task<List<AFB120Statement>> GetByDate(DateTime date)
        {
            return await _context.AFB120Statements
                .Where(x => x.StatementDate.ToShortDateString() == date.ToShortDateString())
                       .Include(x => x.Customer)
                .ToListAsync();
        }
        
        public async Task Delete(int id)
        {
            var statement = await this._context.AFB120Statements.FindAsync(id);
            await Update(statement);
        }

        public async Task Update(AFB120Statement statement)
        {
            this._context.Entry(statement).State = EntityState.Modified;
            await this._context.SaveChangesAsync();
        }

    }
}
