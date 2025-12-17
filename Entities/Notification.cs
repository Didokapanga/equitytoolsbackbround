using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace EquityToolsBackground.Entities
{
	public class Notification
	{
		[Key]
		[Required]
		public int NotificationId { get; set; }

		public string? Title { get; set; }

		[Required]
		public string Text { get; set; }

		public string? To { get; set; }

		public string? Copy { get; set; }

		[Required]
        [Column(TypeName = "nvarchar(24)")]
        public NotificationStatus Status { get; set; }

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

		public NotificationResponse ToResponse()
		{
			return new NotificationResponse()
			{
				NotificationId = NotificationId,
				Title = Title,
				Text = Text,
				To = To,
				Copy = Copy,
				Status = Status,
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

	public class NotificationRequest
	{
		public string? Title { get; set; }

		[Required]
		public string Text { get; set; }

		public string? To { get; set; }

		public string? Copy { get; set; }

		[Required]
		public NotificationStatus Status { get; set; }

		[Required]
		public int NotificationTemplateId { get; set; }

		public IEnumerable<NotificationDetailRequest> NotificationDetails { get; set; }

		public Notification ToEntity()
		{
			return new Notification()
			{
				Title = Title,
				Text = Text,
				To = To,
				Copy = Copy,
				Status = Status,
				NotificationTemplateId = NotificationTemplateId,
				NotificationDetails = NotificationDetails?.ToList()?.Select(r => r.ToEntity())?.ToList() ?? new List<NotificationDetail>()
			};
		}

	}

	public class NotificationResponse
	{
		public int NotificationId { get; set; }

		public string? Title { get; set; }

		public string Text { get; set; }

		public string? To { get; set; }

		public string? Copy { get; set; }

		public NotificationStatus Status { get; set; }

		public NotificationTempateResponse NotificationTemplate { get; set; }

		public DateTime CreatedWhen { get; set; }

		public IEnumerable<NotificationDetailResponse> NotificationDetails { get; set; }
	}

}