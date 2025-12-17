using System.ComponentModel.DataAnnotations;
using EquityToolsBackground.Utils;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace EquityToolsBackground.Entities
{
	public class NotificationTempate
	{
		[Key]
		[Required]
		public int NotificationTempateId { get; set; }

		[Required]
		public string Name { get; set; }

		[Required]
		public string Code { get; set; }

		public string? EmailTemplate { get; set; }

		public string? EmailSubject { get; set; }

		public string? SMSTemplate { get; set; }

		[Required]
		public bool IsIndividual { get; set; } = false;

		[Required]
		public DateTime CreatedWhen { get; set; } = DateTime.UtcNow;

		public DateTime? UpdatedWhen { get; set; }

		[Required]
		public bool IsDeleted { get; set; } = false;

		public DateTime? DeletedWhen { get; set; }

		public NotificationTempateResponse ToResponse()
		{
			return new NotificationTempateResponse()
			{
				NotificationTempateId = NotificationTempateId,
				Name = Name,
				Code = Code,
				EmailTemplate = EmailTemplate,
				EmailSubject = EmailSubject,
				SMSTemplate = SMSTemplate,
				IsIndividual = IsIndividual,
				CreatedWhen = CreatedWhen
			};
		}
        public String ToJson()
        {
            return JsonConvert.SerializeObject(this, Formatting.Indented, new JsonSerializerSettings { ContractResolver = new CamelCasePropertyNamesContractResolver(), ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
        }

	}

	public class NotificationTempateRequest
	{
		[Required]
		public string Name { get; set; }

		[Required]
		public string Code { get; set; }

		public string? EmailTemplate { get; set; }

		public string? EmailSubject { get; set; }

		public string? SMSTemplate { get; set; }

		[Required]
		public bool IsIndividual { get; set; } = false;

		public NotificationTempate ToEntity()
		{
			return new NotificationTempate()
			{
				Name = Name,
				Code = Code,
				EmailTemplate = EmailTemplate,
				EmailSubject = EmailSubject,
				SMSTemplate = SMSTemplate,
				IsIndividual = IsIndividual
			};
		}

	}

	public class NotificationTempateResponse
	{
		public int NotificationTempateId { get; set; }

		public string Name { get; set; }

		public string Code { get; set; }

		public string? EmailTemplate { get; set; }

		public string? EmailSubject { get; set; }

		public string? SMSTemplate { get; set; }

		public bool IsIndividual { get; set; }

		public DateTime CreatedWhen { get; set; }
	}

}