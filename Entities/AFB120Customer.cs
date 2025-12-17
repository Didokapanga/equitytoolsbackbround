using Newtonsoft.Json.Serialization;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;

namespace EquityToolsBackground.Entities
{
    public class AFB120Customer
    {
        [Key]
        public int CustomerId { get; set; }

        [Required]
        public string Names { get; set; }

        [Required]
        public string Email { get; set; }
        
        public string? EmailCopy { get; set; }
        
        public string? EmailSubject { get; set; }

        public int? NumSuite { get; set; }
        
        [Required]
        public string FilePrefix { get; set; }

        public IEnumerable<AFB120Statement> Statements { get; set; }

        public AFB120CustomerResponse ToResponse()
        {
            AFB120CustomerResponse response = new AFB120CustomerResponse();
            response.CustomerId = CustomerId;
            response.Names = Names;
            response.Email = Email;
            response.EmailCopy = EmailCopy;
            response.EmailSubject = EmailSubject;
            response.NumSuite = NumSuite;
            response.FilePrefix = FilePrefix;
            //response.Scopes = Statements?.Select(x => x.Scope.ToResponse())?.ToList() ?? new List<ScopeResponse>();
            return response;
        }

    }

    public class AFB120CustomerRequest
    {
        [Required]
        public string Names { get; set; }

        [Required]
        public string Email { get; set; }

        public string? EmailCopy { get; set; }

        public string? EmailSubject { get; set; }

        public int? NumSuite { get; set; }

        [Required]
        public string FilePrefix { get; set; }
        
        public bool EmailSent { get; set; } = false;

        public AFB120Customer ToEntity()
        {
            AFB120Customer response = new AFB120Customer();
            response.Names = Names;
            response.Email = Email;
            response.EmailCopy = EmailCopy;
            response.EmailSubject = EmailSubject;
            response.NumSuite = NumSuite;
            response.FilePrefix = FilePrefix;
            //response.Scopes = Statements?.Select(x => x.Scope.ToResponse())?.ToList() ?? new List<ScopeResponse>();
            return response;
        }

        public String ToJson()
        {
            return JsonConvert.SerializeObject(this, Formatting.Indented, new JsonSerializerSettings { ContractResolver = new CamelCasePropertyNamesContractResolver() });
        }
    }

    public class AFB120CustomerResponse
    {
        public int CustomerId { get; set; }

        public string Names { get; set; }

        public string Email { get; set; }

        public string? EmailCopy { get; set; }

        public string? EmailSubject { get; set; }

        public int? NumSuite { get; set; }

        public string FilePrefix { get; set; }
    }

}
