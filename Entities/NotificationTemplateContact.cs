using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EquityToolsBackground.Utils;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace EquityToolsBackground.Entities
{
	public class NotificationTemplateContact
	{
		[Key]
		[Required]
		public int NotificationTemplateContactId { get; set; }

		[Required]
		public int ContactId { get; set; }

		public virtual Contact Contact { get; set; }

		[Required]
		[Column(TypeName = "nvarchar(24)")]
		public NotificationType NotificationType { get; set; } = NotificationType.Email;

		[Required]
		public bool IsCopy { get; set; } = false;

		[Required]
		public int NotificationTemplateId { get; set; }

		public virtual NotificationTempate NotificationTemplate { get; set; }

		[Required]
		public DateTime CreatedWhen { get; set; } = DateTime.UtcNow;

		public DateTime? UpdatedWhen { get; set; }

		[Required]
		public bool IsDeleted { get; set; } = false;

		public DateTime? DeletedWhen { get; set; }

		public virtual IEnumerable<NotificationDetail> NotificationDetails { get; set; }

		public NotificationTemplateContactResponse ToResponse()
		{
			return new NotificationTemplateContactResponse()
			{
				NotificationTemplateContactId = NotificationTemplateContactId,
				Contact = Contact?.ToResponse(),
				NotificationType = NotificationType,
				IsCopy = IsCopy,
				NotificationTemplate = NotificationTemplate?.ToResponse(),
				CreatedWhen = CreatedWhen,
				NotificationDetails = NotificationDetails == null ? new List<NotificationDetailResponse>() : NotificationDetails.ToList().Select(r => r.ToResponse()).ToList()
			};
		}
        public String ToJson()
        {
            return JsonConvert.SerializeObject(this, Formatting.Indented, new JsonSerializerSettings { ContractResolver = new CamelCasePropertyNamesContractResolver(), ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
        }

	}

	public class NotificationTemplateContactRequest
	{
		[Required]
		public int ContactId { get; set; }

		[Required]
		public NotificationType NotificationType { get; set; } = NotificationType.Email;

		[Required]
		public bool IsCopy { get; set; } = false;

		[Required]
		public int NotificationTemplateId { get; set; }

		public IEnumerable<NotificationDetailRequest> NotificationDetails { get; set; }

		public NotificationTemplateContact ToEntity()
		{
			return new NotificationTemplateContact()
			{
				ContactId = ContactId,
				NotificationType = NotificationType,
				IsCopy = IsCopy,
				NotificationTemplateId = NotificationTemplateId,
				NotificationDetails = NotificationDetails?.ToList()?.Select(r => r.ToEntity())?.ToList() ?? new List<NotificationDetail>()
			};
		}

	}

	public class NotificationTemplateContactResponse
	{
		public int NotificationTemplateContactId { get; set; }

		public ContactResponse Contact { get; set; }

		public NotificationType NotificationType { get; set; }

		public bool IsCopy { get; set; }

		public NotificationTempateResponse NotificationTemplate { get; set; }

		public DateTime CreatedWhen { get; set; }

		public IEnumerable<NotificationDetailResponse> NotificationDetails { get; set; }
	}

	
}