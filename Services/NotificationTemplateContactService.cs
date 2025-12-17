using EquityToolsBackground.DbContexts;
using EquityToolsBackground.Logger;
using Microsoft.EntityFrameworkCore;
using EquityToolsBackground.Models;
using EquityToolsBackground.Entities;

namespace EquityToolsBackground.Services
{
	public interface INotificationTemplateContactService
	{
		Task<IEnumerable<NotificationTemplateContact>> Get();

		Task<ObjectList<NotificationTemplateContact>> Get(int page, int pageSize);

		Task<NotificationTemplateContact?> Get(int id);
		
		Task<List<NotificationTemplateContact>> GetByTemplate(int templateId);

		Task<NotificationTemplateContact> Create(NotificationTemplateContact notificationTemplateContact);

		Task<bool> Update(NotificationTemplateContact notificationTemplateContact);

		Task<bool> Delete(int id);

	}

	public class NotificationTemplateContactService : INotificationTemplateContactService
	{
		private readonly EquityToolsDBContext _context;

		public NotificationTemplateContactService(EquityToolsDBContext context)
		{
			_context = context;
		}

		public async Task<IEnumerable<NotificationTemplateContact>> Get()
		{
			return await _context.NotificationTemplateContacts
				.Where(x => !x.IsDeleted)
				.ToListAsync();
		}

		public async Task<ObjectList<NotificationTemplateContact>> Get(int page, int pageSize)
		{
			IQueryable<NotificationTemplateContact> query = _context.NotificationTemplateContacts
					.Where(x => !x.IsDeleted)
					.OrderBy(x => x.NotificationTemplateContactId);

			var count = query.Count();

			ObjectList<NotificationTemplateContact> objectList = new ObjectList<NotificationTemplateContact>();
			objectList.Total = count;

			var skip = (page - 1) * pageSize;
			objectList.List = await query.Skip(skip).Take(pageSize).ToListAsync();
			return objectList;
		}

		public async Task<NotificationTemplateContact?> Get(int notificationTemplateContactId)
		{
			return await _context.NotificationTemplateContacts
				.Where(x => x.NotificationTemplateContactId == notificationTemplateContactId && !x.IsDeleted)
				.FirstOrDefaultAsync();
		}
		
		public async Task<List<NotificationTemplateContact>> GetByTemplate(int templateId)
		{
			return await _context.NotificationTemplateContacts
				.Where(x => x.NotificationTemplateId == templateId && !x.IsDeleted)
				.Include(x => x.Contact)
				.ToListAsync();
		}

		public async Task<NotificationTemplateContact> Create(NotificationTemplateContact notificationTemplateContact)
		{
			this._context.NotificationTemplateContacts.Add(notificationTemplateContact);
			try
			{
				int result = await this._context.SaveChangesAsync();
				if (result <= 0) return null;
			}
			catch(Exception ex)
			{
				Log.Error($"Create notificationTemplateContact error: {ex.Message}: {ex.InnerException?.Message}");
				return null;
			}
			return await Get(notificationTemplateContact.NotificationTemplateContactId);
		}

		public async Task<bool> Update(NotificationTemplateContact notificationTemplateContact)
		{
			notificationTemplateContact.UpdatedWhen = DateTime.UtcNow;
			this._context.Entry(notificationTemplateContact).State = EntityState.Modified;
			return (await this._context.SaveChangesAsync()) > 0;
		}

		public async Task<bool> Delete(int notificationTemplateContactId)
		{
			var notificationTemplateContact = await this._context.NotificationTemplateContacts.FindAsync(notificationTemplateContactId);
			notificationTemplateContact.IsDeleted = true;
			notificationTemplateContact.DeletedWhen = DateTime.UtcNow;
			return await Update(notificationTemplateContact);
		}

	}

}