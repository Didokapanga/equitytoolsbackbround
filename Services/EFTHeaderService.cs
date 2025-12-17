using Microsoft.EntityFrameworkCore;
using EquityToolsBackground.DbContexts;
using EquityToolsBackground.Logger;
using Microsoft.Extensions.Options;
using EquityToolsBackground.Entities;
using EquityToolsBackground.Models;

namespace EquityToolsBackground.Services
{
    public interface IEFTHeaderService
    {
        Task<EFTHeader?> Create(EFTHeader eftHeader);

        Task<EFTHeader?> Get(int id);

        Task Update(EFTHeader eftHeader);

        Task Delete(int id);

        Task<bool> CreateAll(List<EFTHeader> eftHeaders);

        Task<List<EFTHeader>> GetAll();
        Task<EFTHeader?> GetByFile(int fileId);
    }

    public class EFTHeaderService : IEFTHeaderService
    {
        private readonly EquityToolsDBContext _context;
        private readonly AppSettings _appSettings;

        public EFTHeaderService(EquityToolsDBContext context, IOptions<AppSettings> appSettings)
        {
            _context = context;
            _appSettings = appSettings.Value;
        }

        public async Task<EFTHeader?> Create(EFTHeader eftHeader)
        {
            this._context.EFTHeaders.Add(eftHeader);
            try
            {
                int result = await this._context.SaveChangesAsync();
                if (result <= 0) return null;
            }
            catch (Exception ex)
            {
                Log.Error($"Create eftHeader error: {ex.Message}: {ex.InnerException?.Message}");
                return null;
            }
            return await Get(eftHeader.EFTHeaderId);
        }

        public async Task<bool> CreateAll(List<EFTHeader> eftHeaders)
        {
            this._context.EFTHeaders.AddRange(eftHeaders);
            try
            {
                int result = await this._context.SaveChangesAsync();
                return result > 0;
            }
            catch (Exception ex)
            {
                Log.Error($"Create eftHeaders error: {ex.Message}: {ex.InnerException?.Message}");
            }
            return false;
        }

        public async Task<List<EFTHeader>> GetAll()
        {
            return await _context.EFTHeaders
                       .ToListAsync();
        }
        
        public async Task<EFTHeader?> GetByFile(int fileId)
        {
            return await _context.EFTHeaders
                .Where(x => x.EFTFileId == fileId)
                       .FirstOrDefaultAsync();
        }
        
        public async Task<EFTHeader?> Get(int id)
        {
            return await _context.EFTHeaders
                       .Where(s => s.EFTHeaderId == id)
                       .FirstOrDefaultAsync();
        }
        
        public async Task Delete(int id)
        {
            var eftHeader = await this._context.EFTHeaders.FindAsync(id);
            await Update(eftHeader);
        }

        public async Task Update(EFTHeader eftHeader)
        {
            this._context.Entry(eftHeader).State = EntityState.Modified;
            await this._context.SaveChangesAsync();
        }

    }
}
