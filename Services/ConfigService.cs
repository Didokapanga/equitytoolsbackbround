using Microsoft.EntityFrameworkCore;
using EquityToolsBackground.DbContexts;
using EquityToolsBackground.Logger;
using Microsoft.Extensions.Options;
using EquityToolsBackground.Models;
using EquityToolsBackground.Entities;

namespace EquityToolsBackground.Services
{
    public interface IConfigService
    {
        Task<Config?> Create(Config obj);

        Task<Config?> Get(string name);

        Task<List<Config>> GetAll();

    }

    public class ConfigService : IConfigService
    {
        private readonly EquityToolsDBContext _context;
        private readonly AppSettings _appSettings;

        public ConfigService(EquityToolsDBContext context, IOptions<AppSettings> appSettings)
        {
            _context = context;
            _appSettings = appSettings.Value;
        }

        public async Task<Config?> Create(Config obj)
        {
            Config? c = await Get(obj.Name);
            if(c == null)
            {
                this._context.Configs.Add(obj);
                try
                {
                    int result = await this._context.SaveChangesAsync();
                    if (result <= 0) return null;
                }
                catch (Exception ex)
                {
                    Log.Error($"Create config error: {ex.Message}: {ex.InnerException?.Message}");
                    return null;
                }
            }
            else
            {
                try
                {
                    _context.Entry(obj).State = EntityState.Modified;
                    await _context.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    Log.Error($"Update config error: {ex.Message}: {ex.InnerException?.Message}");
                    return null;
                }
            }
            return obj;
        }

        public async Task<Config?> Get(string name)
        {
            try
            {
                return await _context.Configs
                       .Where(s => s.Name == name)
                       .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                Log.Error($"Get config error: {ex.Message}: {ex.InnerException?.Message}");
                return null;
            }
        }
        
        public async Task<List<Config>> GetAll()
        {
            return await _context.Configs
                       .ToListAsync();
        }
        
    }
}
