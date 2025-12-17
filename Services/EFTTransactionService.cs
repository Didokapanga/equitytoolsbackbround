using Microsoft.EntityFrameworkCore;
using EquityToolsBackground.DbContexts;
using EquityToolsBackground.Logger;
using Microsoft.Extensions.Options;
using EquityToolsBackground.Entities;
using EquityToolsBackground.Models;

namespace EquityToolsBackground.Services
{
    public interface IEFTTransactionService
    {
        Task<EFTTransaction?> Create(EFTTransaction eftTransaction);

        Task<EFTTransaction?> Get(int id);

        Task Update(EFTTransaction eftTransaction);

        Task Delete(int id);

        Task<bool> CreateAll(List<EFTTransaction> eftTransactions);

        Task<List<EFTTransaction>> GetAll();

        Task<List<EFTTransaction>> GetByFile(int fileId);
    }

    public class EFTTransactionService : IEFTTransactionService
    {
        private readonly EquityToolsDBContext _context;
        private readonly AppSettings _appSettings;

        public EFTTransactionService(EquityToolsDBContext context, IOptions<AppSettings> appSettings)
        {
            _context = context;
            _appSettings = appSettings.Value;
        }

        public async Task<EFTTransaction?> Create(EFTTransaction eftTransaction)
        {
            this._context.EFTTransactions.Add(eftTransaction);
            try
            {
                int result = await this._context.SaveChangesAsync();
                if (result <= 0) return null;
            }
            catch (Exception ex)
            {
                Log.Error($"Create eftTransaction error: {ex.Message}: {ex.InnerException?.Message}");
                return null;
            }
            return await Get(eftTransaction.EFTTransactionId);
        }

        public async Task<bool> CreateAll(List<EFTTransaction> eftTransactions)
        {
            this._context.EFTTransactions.AddRange(eftTransactions);
            try
            {
                int result = await this._context.SaveChangesAsync();
                return result > 0;
            }
            catch (Exception ex)
            {
                Log.Error($"Create eftTransactions error: {ex.Message}: {ex.InnerException?.Message}");
            }
            return false;
        }

        public async Task<List<EFTTransaction>> GetAll()
        {
            return await _context.EFTTransactions
                       .ToListAsync();
        }
        
        public async Task<EFTTransaction?> Get(int id)
        {
            return await _context.EFTTransactions
                       .Where(s => s.EFTTransactionId == id)
                       .FirstOrDefaultAsync();
        }

        public async Task<List<EFTTransaction>> GetByFile(int fileId)
        {
            return await _context.EFTTransactions
                .Where(x => x.EFTFileId == fileId)
                       .ToListAsync();
        }

        public async Task Delete(int id)
        {
            var eftTransaction = await this._context.EFTTransactions.FindAsync(id);
            await Update(eftTransaction);
        }

        public async Task Update(EFTTransaction eftTransaction)
        {
            this._context.Entry(eftTransaction).State = EntityState.Modified;
            await this._context.SaveChangesAsync();
        }

    }
}
