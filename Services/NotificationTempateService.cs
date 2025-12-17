using EquityToolsBackground.DbContexts;
using EquityToolsBackground.Logger;
using Microsoft.EntityFrameworkCore;
using EquityToolsBackground.Models;
using EquityToolsBackground.Entities;

namespace EquityToolsBackground.Services
{
	public interface INotificationTempateService
	{
		Task<IEnumerable<NotificationTempate>> Get();

		Task<ObjectList<NotificationTempate>> Get(int page, int pageSize);

		Task<NotificationTempate?> Get(int id);
		
		Task<NotificationTempate?> GetByCode(string code);

		Task<NotificationTempate> Create(NotificationTempate notificationTempate);

		Task<bool> Update(NotificationTempate notificationTempate);

		Task<bool> Delete(int id);

	}

	public class NotificationTempateService : INotificationTempateService
	{
		private readonly EquityToolsDBContext _context;

		public NotificationTempateService(EquityToolsDBContext context)
		{
			_context = context;
		}

		public async Task<IEnumerable<NotificationTempate>> Get()
		{
			return await _context.NotificationTempates
				.Where(x => !x.IsDeleted)
				.ToListAsync();
		}

		public async Task<ObjectList<NotificationTempate>> Get(int page, int pageSize)
		{
			IQueryable<NotificationTempate> query = _context.NotificationTempates
					.Where(x => !x.IsDeleted)
					.OrderBy(x => x.NotificationTempateId);

			var count = query.Count();

			ObjectList<NotificationTempate> objectList = new ObjectList<NotificationTempate>();
			objectList.Total = count;

			var skip = (page - 1) * pageSize;
			objectList.List = await query.Skip(skip).Take(pageSize).ToListAsync();
			return objectList;
		}

		public async Task<NotificationTempate?> Get(int notificationTempateId)
		{
			return await _context.NotificationTempates
				.Where(x => x.NotificationTempateId == notificationTempateId && !x.IsDeleted)
				.FirstOrDefaultAsync();
		}
		
		public async Task<NotificationTempate?> GetByCode(string code)
		{
			return await _context.NotificationTempates
				.Where(x => x.Code == code && !x.IsDeleted)
				.FirstOrDefaultAsync();
		}

		public async Task<NotificationTempate> Create(NotificationTempate notificationTempate)
		{
			this._context.NotificationTempates.Add(notificationTempate);
			try
			{
				int result = await this._context.SaveChangesAsync();
				if (result <= 0) return null;
			}
			catch(Exception ex)
			{
				Log.Error($"Create notificationTempate error: {ex.Message}: {ex.InnerException?.Message}");
				return null;
			}
			return await Get(notificationTempate.NotificationTempateId);
		}

		public async Task<bool> Update(NotificationTempate notificationTempate)
		{
			notificationTempate.UpdatedWhen = DateTime.UtcNow;
			this._context.Entry(notificationTempate).State = EntityState.Modified;
			return (await this._context.SaveChangesAsync()) > 0;
		}

		public async Task<bool> Delete(int notificationTempateId)
		{
			var notificationTempate = await this._context.NotificationTempates.FindAsync(notificationTempateId);
			notificationTempate.IsDeleted = true;
			notificationTempate.DeletedWhen = DateTime.UtcNow;
			return await Update(notificationTempate);
		}

	}

}