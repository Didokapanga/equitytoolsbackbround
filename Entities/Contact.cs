using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace EquityToolsBackground.Entities
{
	public class Contact
	{
		[Key]
		[Required]
		public int ContactId { get; set; }

		[Required]
		[MaxLength(100)]
		public string Names { get; set; }

		public string? Email { get; set; }

		public string? PhoneNumber { get; set; }

		public int? UserId { get; set; }

		public virtual User? User { get; set; }

		[Required]
		public DateTime CreatedWhen { get; set; } = DateTime.UtcNow;

		public DateTime? UpdatedWhen { get; set; }

		[Required]
		public bool IsDeleted { get; set; } = false;

		public DateTime? DeletedWhen { get; set; }

		public virtual IEnumerable<NotificationTemplateContact> NotificationTemplateContacts { get; set; }

		public ContactResponse ToResponse()
		{
			return new ContactResponse()
			{
				ContactId = ContactId,
				Names = Names,
				Email = Email,
				PhoneNumber = PhoneNumber,
				CreatedWhen = CreatedWhen,
				NotificationTemplateContacts = NotificationTemplateContacts == null ? new List<NotificationTemplateContactResponse>() : NotificationTemplateContacts.ToList().Select(r => r.ToResponse()).ToList()
			};
		}
        public String ToJson()
        {
            return JsonConvert.SerializeObject(this, Formatting.Indented, new JsonSerializerSettings { ContractResolver = new CamelCasePropertyNamesContractResolver(), ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
        }

	}

	public class ContactRequest
	{
		[Required]
		public string Names { get; set; }

		public string? Email { get; set; }

		public string? PhoneNumber { get; set; }

		public int? UserId { get; set; }

		public IEnumerable<NotificationTemplateContactRequest> NotificationTemplateContacts { get; set; }

		public Contact ToEntity()
		{
			return new Contact()
			{
				Names = Names,
				Email = Email,
				PhoneNumber = PhoneNumber,
				UserId = UserId,
				NotificationTemplateContacts = NotificationTemplateContacts?.ToList()?.Select(r => r.ToEntity())?.ToList() ?? new List<NotificationTemplateContact>()
			};
		}

	}

	public class ContactResponse
	{
		public int ContactId { get; set; }

		public string Names { get; set; }

		public string? Email { get; set; }

		public string? PhoneNumber { get; set; }

		public UserResponse? User { get; set; }

		public DateTime CreatedWhen { get; set; }

		public IEnumerable<NotificationTemplateContactResponse> NotificationTemplateContacts { get; set; }
	}

}