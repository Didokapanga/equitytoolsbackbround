using EquityToolsBackground.DbContexts;
using EquityToolsBackground.Logger;
using Microsoft.EntityFrameworkCore;
using EquityToolsBackground.Models;

namespace EquityToolsBackground.Services
{
	public interface INotificationService
	{
		Task<IEnumerable<Entities.Notification>> Get();

		Task<ObjectList<Entities.Notification>> Get(int page, int pageSize);

		Task<Entities.Notification?> Get(int id);

		Task<Entities.Notification> Create(Entities.Notification notification);

		Task<bool> Update(Entities.Notification notification);

		Task<bool> Delete(int id);

	}

	public class NotificationService : INotificationService
	{
		private readonly EquityToolsDBContext _context;

		public NotificationService(EquityToolsDBContext context)
		{
			_context = context;
		}

		public async Task<IEnumerable<Entities.Notification>> Get()
		{
			return await _context.Notifications
				.Where(x => !x.IsDeleted)
				.ToListAsync();
		}

		public async Task<ObjectList<Entities.Notification>> Get(int page, int pageSize)
		{
			IQueryable<Entities.Notification> query = _context.Notifications
					.Where(x => !x.IsDeleted)
					.OrderBy(x => x.NotificationId);

			var count = query.Count();

			ObjectList<Entities.Notification> objectList = new ObjectList<Entities.Notification>();
			objectList.Total = count;

			var skip = (page - 1) * pageSize;
			objectList.List = await query.Skip(skip).Take(pageSize).ToListAsync();
			return objectList;
		}

		public async Task<Entities.Notification?> Get(int notificationId)
		{
			return await _context.Notifications
				.Where(x => x.NotificationId == notificationId && !x.IsDeleted)
				.FirstOrDefaultAsync();
		}

		public async Task<Entities.Notification> Create(Entities.Notification notification)
		{
			this._context.Notifications.Add(notification);
			try
			{
				int result = await this._context.SaveChangesAsync();
				if (result <= 0) return null;
			}
			catch(Exception ex)
			{
				Log.Error($"Create notification error: {ex.Message}: {ex.InnerException?.Message}");
				return null;
			}
			return await Get(notification.NotificationId);
		}

		public async Task<bool> Update(Entities.Notification notification)
		{
			notification.UpdatedWhen = DateTime.UtcNow;
			this._context.Entry(notification).State = EntityState.Modified;
			return (await this._context.SaveChangesAsync()) > 0;
		}

		public async Task<bool> Delete(int notificationId)
		{
			var notification = await this._context.Notifications.FindAsync(notificationId);
			notification.IsDeleted = true;
			notification.DeletedWhen = DateTime.UtcNow;
			return await Update(notification);
		}

	}

}