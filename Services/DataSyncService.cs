using Microsoft.EntityFrameworkCore;
using EquityToolsBackground.DbContexts;
using EquityToolsBackground.Logger;
using Microsoft.Extensions.Options;
using EquityToolsBackground.Entities;
using EquityToolsBackground.Models;

namespace EquityToolsBackground.Services
{
    public interface IDataSyncService
    {
        Task<DataSync?> Create(DataSync btw);

        Task<DataSync?> Get(int id);

        Task<DataSync?> GetLast(DataSyncType type);

        Task<List<DataSync>> GetAll();

        Task Update(DataSync btw);

        Task Delete(int id);

    }

    public class DataSyncService : IDataSyncService
    {
        private readonly EquityToolsDBContext _context;
        private readonly AppSettings _appSettings;

        public DataSyncService(EquityToolsDBContext context, IOptions<AppSettings> appSettings)
        {
            _context = context;
            _appSettings = appSettings.Value;
        }

        public async Task<DataSync?> Create(DataSync btw)
        {
            this._context.DataSyncs.Add(btw);
            try
            {
                int result = await this._context.SaveChangesAsync();
                if (result <= 0) return null;
            }
            catch (Exception ex)
            {
                Log.Error($"Create data sync error: {ex.Message}: {ex.InnerException?.Message}");
                return null;
            }
            return await Get(btw.DataSyncId);
        }

        public async Task<DataSync?> Get(int id)
        {
            return await _context.DataSyncs
                       .Where(s => s.DataSyncId == id)
                       .FirstOrDefaultAsync();
        }
        
        public async Task<DataSync?> GetLast(DataSyncType type)
        {
            return await _context.DataSyncs
                       .Where(s => s.Type == type)
                       .OrderByDescending(s => s.DataSyncId)
                       .FirstOrDefaultAsync();
        }

        public async Task<List<DataSync>> GetAll()
        {
            return await _context.DataSyncs
                       .ToListAsync();
        }

        public async Task Delete(int id)
        {
            var btw = await this._context.DataSyncs.FindAsync(id);
            await Update(btw);
        }

        public async Task Update(DataSync btw)
        {
            this._context.Entry(btw).State = EntityState.Modified;
            await this._context.SaveChangesAsync();
        }

    }
}

