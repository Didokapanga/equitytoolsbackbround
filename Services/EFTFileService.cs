using Microsoft.EntityFrameworkCore;
using EquityToolsBackground.DbContexts;
using EquityToolsBackground.Logger;
using Microsoft.Extensions.Options;
using EquityToolsBackground.Entities;
using EquityToolsBackground.Models;

namespace EquityToolsBackground.Services
{
    public interface IEFTFileService
    {
        Task<EFTFile?> Create(EFTFile eftFile);

        Task<EFTFile?> Get(int id);
        
        Task<EFTFile?> Get(DateTime date);

        Task Update(EFTFile eftFile);

        Task Delete(int id);

        Task<bool> CreateAll(List<EFTFile> eftFiles);

        Task<List<EFTFile>> GetAll();

        Task<ObjectList<EFTFileResponse>> Get(int currentPage, int pageSize);
    }

    public class EFTFileService : IEFTFileService
    {
        private readonly EquityToolsDBContext _context;
        private readonly AppSettings _appSettings;

        public EFTFileService(EquityToolsDBContext context, IOptions<AppSettings> appSettings)
        {
            _context = context;
            _appSettings = appSettings.Value;
        }

        public async Task<EFTFile?> Create(EFTFile eftFile)
        {
            this._context.EFTFiles.Add(eftFile);
            try
            {
                int result = await this._context.SaveChangesAsync();
                if (result <= 0) return null;
            }
            catch (Exception ex)
            {
                Log.Error($"Create eftFile error: {ex.Message}: {ex.InnerException?.Message}");
                return null;
            }
            return await Get(eftFile.EFTFileId);
        }

        public async Task<bool> CreateAll(List<EFTFile> eftFiles)
        {
            this._context.EFTFiles.AddRange(eftFiles);
            try
            {
                int result = await this._context.SaveChangesAsync();
                return result > 0;
            }
            catch (Exception ex)
            {
                Log.Error($"Create eftFiles error: {ex.Message}: {ex.InnerException?.Message}");
            }
            return false;
        }

        public async Task<List<EFTFile>> GetAll()
        {
            return await _context.EFTFiles
                       .ToListAsync();
        }

        public async Task<ObjectList<EFTFileResponse>> Get(int currentPage, int pageSize)
        {
            IQueryable<EFTFile> query = _context.EFTFiles
                                            //.Where(x => )
                                            .Include(x => x.Headers)
                                            .Include(x => x.Transactions)
                                            .Include(x => x.StatusChanges.OrderByDescending(y => y.DoneWhen))
                                            .OrderByDescending(x => x.EFTDate);

            var count = query.Count();

            ObjectList<EFTFileResponse> objectList = new ObjectList<EFTFileResponse>();
            objectList.Total = count;

            var skip = (currentPage - 1) * pageSize;
            objectList.List = await query.Skip(skip).Take(pageSize).Select(x => x.ToResponse()).ToListAsync();
            return objectList;
        }

        public async Task<EFTFile?> Get(int id)
        {
            return await _context.EFTFiles
                       .Where(s => s.EFTFileId == id)
                       .FirstOrDefaultAsync();
        }
        
        public async Task<EFTFile?> Get(DateTime date)
        {
            return await _context.EFTFiles
                       .Where(s => s.EFTDate == date)
                       .FirstOrDefaultAsync();
        }
        
        public async Task Delete(int id)
        {
            var eftFile = await this._context.EFTFiles.FindAsync(id);
            await Update(eftFile);
        }

        public async Task Update(EFTFile eftFile)
        {
            this._context.Entry(eftFile).State = EntityState.Modified;
            await this._context.SaveChangesAsync();
        }
    }
}
