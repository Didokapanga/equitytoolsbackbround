using EquityToolsBackground.DbContexts;
using EquityToolsBackground.Logger;
using Microsoft.EntityFrameworkCore;
using EquityToolsBackground.Entities;
using EquityToolsBackground.Models;

namespace EquityToolsBackground.Services
{
	public interface INotificationDetailService
	{
		Task<IEnumerable<NotificationDetail>> Get();

		Task<ObjectList<NotificationDetail>> Get(int page, int pageSize);

		Task<NotificationDetail?> Get(int id);

		Task<NotificationDetail> Create(NotificationDetail notificationDetail);

		Task<bool> Update(NotificationDetail notificationDetail);

		Task<bool> Delete(int id);

	}

	public class NotificationDetailService : INotificationDetailService
	{
		private readonly EquityToolsDBContext _context;

		public NotificationDetailService(EquityToolsDBContext context)
		{
			_context = context;
		}

		public async Task<IEnumerable<NotificationDetail>> Get()
		{
			return await _context.NotificationDetails
				.Where(x => !x.IsDeleted)
				.ToListAsync();
		}

		public async Task<ObjectList<NotificationDetail>> Get(int page, int pageSize)
		{
			IQueryable<NotificationDetail> query = _context.NotificationDetails
					.Where(x => !x.IsDeleted)
					.OrderBy(x => x.Status);

			var count = query.Count();

			ObjectList<NotificationDetail> objectList = new ObjectList<NotificationDetail>();
			objectList.Total = count;

			var skip = (page - 1) * pageSize;
			objectList.List = await query.Skip(skip).Take(pageSize).ToListAsync();
			return objectList;
		}

		public async Task<NotificationDetail?> Get(int notificationDetailId)
		{
			return await _context.NotificationDetails
				.Where(x => x.NotificationDetailId == notificationDetailId && !x.IsDeleted)
				.FirstOrDefaultAsync();
		}

		public async Task<NotificationDetail> Create(NotificationDetail notificationDetail)
		{
			this._context.NotificationDetails.Add(notificationDetail);
			try
			{
				int result = await this._context.SaveChangesAsync();
				if (result <= 0) return null;
			}
			catch(Exception ex)
			{
				Log.Error($"Create notificationDetail error: {ex.Message}: {ex.InnerException?.Message}");
				return null;
			}
			return await Get(notificationDetail.NotificationDetailId);
		}

		public async Task<bool> Update(NotificationDetail notificationDetail)
		{
			notificationDetail.UpdatedWhen = DateTime.UtcNow;
			this._context.Entry(notificationDetail).State = EntityState.Modified;
			return (await this._context.SaveChangesAsync()) > 0;
		}

		public async Task<bool> Delete(int notificationDetailId)
		{
			var notificationDetail = await this._context.NotificationDetails.FindAsync(notificationDetailId);
			notificationDetail.IsDeleted = true;
			notificationDetail.DeletedWhen = DateTime.UtcNow;
			return await Update(notificationDetail);
		}

	}

}