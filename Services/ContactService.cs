using EquityToolsBackground.Logger;
using Microsoft.EntityFrameworkCore;
using EquityToolsBackground.DbContexts;
using EquityToolsBackground.Entities;
using EquityToolsBackground.Models;

namespace EquityToolsBackground.Services
{
	public interface IContactService
	{
		Task<IEnumerable<Contact>> Get();

		Task<ObjectList<Contact>> Get(int page, int pageSize);

		Task<Contact?> Get(int id);

		Task<Contact> Create(Contact contact);

		Task<bool> Update(Contact contact);

		Task<bool> Delete(int id);

	}

	public class ContactService : IContactService
	{
		private readonly EquityToolsDBContext _context;

		public ContactService(EquityToolsDBContext context)
		{
			_context = context;
		}

		public async Task<IEnumerable<Contact>> Get()
		{
			return await _context.Contacts
				.Where(x => !x.IsDeleted)
				.ToListAsync();
		}

		public async Task<ObjectList<Contact>> Get(int page, int pageSize)
		{
			IQueryable<Contact> query = _context.Contacts
					.Where(x => !x.IsDeleted)
					.OrderBy(x => x.ContactId);

			var count = query.Count();

			ObjectList<Contact> objectList = new ObjectList<Contact>();
			objectList.Total = count;

			var skip = (page - 1) * pageSize;
			objectList.List = await query.Skip(skip).Take(pageSize).ToListAsync();
			return objectList;
		}

		public async Task<Contact?> Get(int contactId)
		{
			return await _context.Contacts
				.Where(x => x.ContactId == contactId && !x.IsDeleted)
				.FirstOrDefaultAsync();
		}

		public async Task<Contact> Create(Contact contact)
		{
			this._context.Contacts.Add(contact);
			try
			{
				int result = await this._context.SaveChangesAsync();
				if (result <= 0) return null;
			}
			catch(Exception ex)
			{
				Log.Error($"Create contact error: {ex.Message}: {ex.InnerException?.Message}");
				return null;
			}
			return await Get(contact.ContactId);
		}

		public async Task<bool> Update(Contact contact)
		{
			contact.UpdatedWhen = DateTime.UtcNow;
			this._context.Entry(contact).State = EntityState.Modified;
			return (await this._context.SaveChangesAsync()) > 0;
		}

		public async Task<bool> Delete(int contactId)
		{
			var contact = await this._context.Contacts.FindAsync(contactId);
			contact.IsDeleted = true;
			contact.DeletedWhen = DateTime.UtcNow;
			return await Update(contact);
		}

	}

}