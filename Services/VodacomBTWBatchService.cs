using Microsoft.EntityFrameworkCore;
using System.Net;
using EquityToolsBackground.DbContexts;
using EquityToolsBackground.Logger;
using Microsoft.Extensions.Options;
using EquityToolsBackground.Models;
using EquityToolsBackground.Entities;
using EquityToolsBackground.Models;

namespace EquityToolsBackground.Services
{
    public interface IVodacomBTWBatchService
    {
        Task<VodacomBTWBatch?> Create(VodacomBTWBatch btw);

        Task<VodacomBTWBatch?> Get(int id);
        
        Task<VodacomBTWBatch?> GetFirst();

        Task<List<VodacomBTWBatch>> GetAll();
        
        Task Update(VodacomBTWBatch btw);

        Task Delete(int id);

        Task<bool> CreateAll(List<VodacomBTWBatch> btws);

        Task<ObjectList<VodacomBTWBatch>> GetForUser(int userId, int pageCount = 10, int currentPage = 1);
    }

    public class VodacomBTWBatchService : IVodacomBTWBatchService
    {
        private readonly EquityToolsDBContext _context;
        private readonly AppSettings _appSettings;

        public VodacomBTWBatchService(EquityToolsDBContext context, IOptions<AppSettings> appSettings)
        {
            _context = context;
            _appSettings = appSettings.Value;
        }

        public async Task<VodacomBTWBatch?> Create(VodacomBTWBatch btw)
        {
            this._context.VodacomBTWBatches.Add(btw);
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
            return await Get(btw.BatchId);
        }

        public async Task<bool> CreateAll(List<VodacomBTWBatch> btws)
        {
            this._context.VodacomBTWBatches.AddRange(btws);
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

        public async Task<VodacomBTWBatch?> Get(int id)
        {
            return await _context.VodacomBTWBatches
                       .Where(s => s.BatchId == id)
                       .FirstOrDefaultAsync();
        }
        
        public async Task<VodacomBTWBatch?> GetFirst()
        {
            return await _context.VodacomBTWBatches
                       .Where(s => s.BatchStatus != VodacomBTWBatchStatus.Completed)
                       .Include(x => x.User)
                       .FirstOrDefaultAsync();
        }
        
        public async Task<ObjectList<VodacomBTWBatch>> GetForUser(int userId, int pageCount = 10, int currentPage = 1)
        {
            List<VodacomBTWBatch> objects = await _context.VodacomBTWBatches
                       .Where(s => s.UserId == userId) // s.BatchStatus != VodacomBTWBatchStatus.Completed)
                       .OrderByDescending(s => s.CreatedWhen)
                       .ToListAsync();

            return new ObjectList<VodacomBTWBatch>() { Total = objects.Count, List = objects };
        }

        public async Task<List<VodacomBTWBatch>> GetAll()
        {
            return await _context.VodacomBTWBatches
                       .ToListAsync();
        }
        
        public async Task Delete(int id)
        {
            var btw = await this._context.VodacomBTWBatches.FindAsync(id);
            await Update(btw);
        }

        public async Task Update(VodacomBTWBatch btw)
        {
            this._context.Entry(btw).State = EntityState.Modified;
            await this._context.SaveChangesAsync();
        }

    }
}
