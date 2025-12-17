using Microsoft.EntityFrameworkCore;
using System.Net;
using EquityToolsBackground.DbContexts;
using EquityToolsBackground.Logger;
using Microsoft.Extensions.Options;
using EquityToolsBackground.Models;
using EquityToolsBackground.Models;
using EquityToolsBackground.Entities;

namespace EquityToolsBackground.Services
{
    public interface IVodacomBTWService
    {
        Task<VodacomBTW?> Create(VodacomBTW btw);

        Task<VodacomBTW?> Get(int id);

        Task<List<VodacomBTW>> GetAll();
        
        Task<List<VodacomBTW>> GetByDay(DateOnly date);

        Task<List<DateOnly>> GetDistinctDatesAsync();

        Task Update(VodacomBTW btw);

        Task Delete(int id);

        Task<bool> CreateAll(List<VodacomBTW> btws);

        Task<ObjectList<VodacomBTW>> GetTransactions(int? brokerRef = null, string? beneficiaryPhoneNumber = null, double? amount = null,
            string? currency = null, string? omniChannelRef = null, string? mpesaRef = null,
            string? transactionStatus = null, string? failureReason = null,
            DateTime? fromDate = null, DateTime? toDate = null, int pageCount = 10,
            int currentPage = 1);

        Task<bool> AreAllDatesRepresentedAsync(DateTime fromDate, DateTime toDate);
    }

    public class VodacomBTWService : IVodacomBTWService
    {
        private readonly EquityToolsDBContext _context;
        private readonly AppSettings _appSettings;

        public VodacomBTWService(EquityToolsDBContext context, IOptions<AppSettings> appSettings)
        {
            _context = context;
            _appSettings = appSettings.Value;
        }

        public async Task<VodacomBTW?> Create(VodacomBTW btw)
        {
            this._context.VodacomBTWs.Add(btw);
            try
            {
                int result = await this._context.SaveChangesAsync();
                if (result <= 0) return null;
            }
            catch (Exception ex)
            {
                Log.Error($"Create btw error: {ex.Message}: {ex.InnerException?.Message}");
                return null;
            }
            return await Get(btw.VodacomBTWId);
        }

        public async Task<bool> CreateAll(List<VodacomBTW> btws)
        {
            this._context.VodacomBTWs.AddRange(btws);
            try
            {
                int result = await this._context.SaveChangesAsync();
                return result > 0;
            }
            catch (Exception ex)
            {
                Log.Error($"Create btws error: {ex.Message}: {ex.InnerException?.Message}");
            }
            return false;
        }

        public async Task<VodacomBTW?> Get(int id)
        {
            return await _context.VodacomBTWs
                       .Where(s => s.VodacomBTWId == id)
                       .FirstOrDefaultAsync();
        }
        
        public async Task<ObjectList<VodacomBTW>> GetTransactions(
            int? brokerRef = null, string? beneficiaryPhoneNumber = null, double? amount = null,
            string? currency = null, string? omniChannelRef = null, string? mpesaRef = null,
            string? transactionStatus = null, string? failureReason = null, 
            DateTime? fromDate = null, DateTime? toDate = null, int pageCount = 10, 
            int currentPage = 1)
        {
            // Commencez avec une requête de base
            var query = _context.VodacomBTWs.AsQueryable();

            // Filtrage conditionnel
            if (brokerRef.HasValue)
                query = query.Where(v => v.BrokerRef == brokerRef);

            if (!string.IsNullOrEmpty(beneficiaryPhoneNumber))
                query = query.Where(v => v.BeneficiaryPhoneNumber == beneficiaryPhoneNumber);

            if (amount.HasValue)
                query = query.Where(v => v.Amount == amount);

            if (!string.IsNullOrEmpty(currency))
                query = query.Where(v => v.Currency == currency);

            if (!string.IsNullOrEmpty(omniChannelRef))
                query = query.Where(v => v.OmniChannelRef == omniChannelRef);

            if (!string.IsNullOrEmpty(mpesaRef))
                query = query.Where(v => v.MPesaRef == mpesaRef);

            if (!string.IsNullOrEmpty(transactionStatus))
                query = query.Where(v => v.TransactionStatus == transactionStatus);

            if (!string.IsNullOrEmpty(failureReason))
                query = query.Where(v => v.FailureReason == failureReason);

            if (fromDate.HasValue)
                query = query.Where(v => v.OmniRequestCreatedAt >= fromDate);

            if (toDate.HasValue)
            {
                toDate = toDate?.AddDays(1);
                query = query.Where(v => v.OmniRequestCreatedAt < toDate);
            }

            int totalRecords = await query.CountAsync();
            int totalPages = (int)Math.Ceiling((double)totalRecords / pageCount);

            // Appliquer la pagination
            var results = await query
                .Skip((currentPage - 1) * pageCount)
                .Take(pageCount)
                .ToListAsync();

            string sqlQuery1 = query.ToQueryString();
            Log.Info($"VodacomBTWService.GetTransactions: sql 1: {sqlQuery1}");

            Log.Info($"VodacomBTWService.GetTransactions: ListCount: {results.Count}, Total: {totalRecords}");

            ObjectList<VodacomBTW> objectList = new ObjectList<VodacomBTW>();
            objectList.List = results;
            objectList.Total = totalRecords;

            return objectList;
        }

        public async Task<bool> AreAllDatesRepresentedAsync(DateTime fromDate, DateTime toDate)
        {
            // Générer toutes les dates de la plage
            var requiredDates = Enumerable.Range(0, (toDate - fromDate).Days + 1)
                                           .Select(offset => fromDate.Date.AddDays(offset))
                                           .ToList();

            // Extraire les dates distinctes de la colonne OmniRequestCreatedAt
            var representedDates = await _context.VodacomBTWs
                                                 .Where(v => v.OmniRequestCreatedAt.HasValue &&
                                                             v.OmniRequestCreatedAt.Value.Date >= fromDate.Date &&
                                                             v.OmniRequestCreatedAt.Value.Date <= toDate.Date)
                                                 .Select(v => v.OmniRequestCreatedAt.Value.Date)
                                                 .Distinct()
                                                 .ToListAsync();

            // Vérifier si toutes les dates requises sont couvertes
            return !requiredDates.Except(representedDates).Any();
        }

        public async Task<List<VodacomBTW>> GetAll()
        {
            return await _context.VodacomBTWs
                       .ToListAsync();
        }
        
        public async Task<List<VodacomBTW>> GetByDay(DateOnly date)
        {
            var targetDate = date.ToDateTime(TimeOnly.MinValue);
            return await _context.VodacomBTWs
                       .Where(s => s.OmniRequestCreatedAt.HasValue 
                            && s.OmniRequestCreatedAt.Value.Date == targetDate)
                       .ToListAsync();
        }

        public async Task<List<DateOnly>> GetDistinctDatesAsync()
        {
            List<DateOnly> list = await _context.VodacomBTWs
                                 .Select(e => DateOnly.FromDateTime(e.OmniRequestCreatedAt ?? new DateTime(1990)))
                                 .Distinct()
                                 .ToListAsync();
            return list.Distinct().ToList();
        }

        public async Task Delete(int id)
        {
            var btw = await this._context.VodacomBTWs.FindAsync(id);
            await Update(btw);
        }

        public async Task Update(VodacomBTW btw)
        {
            this._context.Entry(btw).State = EntityState.Modified;
            await this._context.SaveChangesAsync();
        }

    }
}
