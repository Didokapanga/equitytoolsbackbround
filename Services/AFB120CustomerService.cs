using Microsoft.EntityFrameworkCore;
using System.Net;
using EquityToolsBackground.DbContexts;
using EquityToolsBackground.Logger;
using Microsoft.Extensions.Options;
using EquityToolsBackground.Entities;
using EquityToolsBackground.Models;

namespace EquityToolsBackground.Services
{
    public interface IAFB120CustomerService
    {
        Task<AFB120Customer?> Create(AFB120Customer customer);

        Task<AFB120Customer?> Get(int id);
        
        Task<List<AFB120Customer>> GetByPrefixName(string prefix);

        Task<List<AFB120Customer>> GetAll();
        
        Task Update(AFB120Customer customer);

        Task Delete(int id);

        Task<bool> CreateAll(List<AFB120Customer> customers);
    }

    public class AFB120CustomerService : IAFB120CustomerService
    {
        private readonly EquityToolsDBContext _context;
        private readonly AppSettings _appSettings;

        public AFB120CustomerService(EquityToolsDBContext context, IOptions<AppSettings> appSettings)
        {
            _context = context;
            _appSettings = appSettings.Value;
        }

        public async Task<AFB120Customer?> Create(AFB120Customer customer)
        {
            this._context.AFB120Customers.Add(customer);
            try
            {
                int result = await this._context.SaveChangesAsync();
                if (result <= 0) return null;
            }
            catch (Exception ex)
            {
                Log.Error($"Create customer error: {ex.Message}: {ex.InnerException?.Message}");
                return null;
            }
            return await Get(customer.CustomerId);
        }

        public async Task<bool> CreateAll(List<AFB120Customer> customers)
        {
            this._context.AFB120Customers.AddRange(customers);
            try
            {
                int result = await this._context.SaveChangesAsync();
                return result > 0;
            }
            catch (Exception ex)
            {
                Log.Error($"Create customers error: {ex.Message}: {ex.InnerException?.Message}");
            }
            return false;
        }

        public async Task<AFB120Customer?> Get(int id)
        {
            return await _context.AFB120Customers
                       .Where(s => s.CustomerId == id)
                       .FirstOrDefaultAsync();
        }
        
        public async Task<List<AFB120Customer>> GetByPrefixName(string prefix)
        {
            return await _context.AFB120Customers
                       .Where(s => s.FilePrefix == prefix)
                       .ToListAsync();
        }

        public async Task<List<AFB120Customer>> GetAll()
        {
            return await _context.AFB120Customers
                       .ToListAsync();
        }
        
        public async Task Delete(int id)
        {
            var customer = await this._context.AFB120Customers.FindAsync(id);
            await Update(customer);
        }

        public async Task Update(AFB120Customer customer)
        {
            this._context.Entry(customer).State = EntityState.Modified;
            await this._context.SaveChangesAsync();
        }

    }
}
