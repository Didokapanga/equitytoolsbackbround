using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EquityToolsBackground.Utils;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace EquityToolsBackground.Entities
{
	public class NotificationDetail
	{
		[Key]
		[Required]
		public int NotificationDetailId { get; set; }

		[Required]
		[Column(TypeName = "nvarchar(24)")]
		public NotificationStatus Status { get; set; } = NotificationStatus.Created;

		[Required]
		public int NotificationId { get; set; }

		public virtual Notification Notification { get; set; }

		[Required]
		public int NotificationTemplateContactId { get; set; }

		public virtual NotificationTemplateContact NotificationTemplateContact { get; set; }

		[Required]
		public DateTime CreatedWhen { get; set; } = DateTime.UtcNow;

		public DateTime? UpdatedWhen { get; set; }

		[Required]
		public bool IsDeleted { get; set; } = false;

		public DateTime? DeletedWhen { get; set; }

		public NotificationDetailResponse ToResponse()
		{
			return new NotificationDetailResponse()
			{
				Status = Status,
				Notification = Notification?.ToResponse(),
				NotificationTemplateContact = NotificationTemplateContact?.ToResponse(),
				CreatedWhen = CreatedWhen
			};
		}

        public String ToJson()
        {
            return JsonConvert.SerializeObject(this, Formatting.Indented, new JsonSerializerSettings { ContractResolver = new CamelCasePropertyNamesContractResolver(), ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
        }

	}

	public class NotificationDetailRequest
	{
		[Required]
		public NotificationStatus Status { get; set; } = NotificationStatus.Created;

		[Required]
		public int NotificationId { get; set; }

		[Required]
		public int NotificationTemplateContactId { get; set; }

		public NotificationDetail ToEntity()
		{
			return new NotificationDetail()
			{
				Status = Status,
				NotificationId = NotificationId,
				NotificationTemplateContactId = NotificationTemplateContactId
			};
		}

	}

	public class NotificationDetailResponse
	{
		public int NotificationDetailId { get; set; }

		public NotificationStatus Status { get; set; }

		public NotificationResponse Notification { get; set; }

		public NotificationTemplateContactResponse NotificationTemplateContact { get; set; }

		public DateTime CreatedWhen { get; set; }
	}

}