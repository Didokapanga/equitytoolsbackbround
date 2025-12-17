using Newtonsoft.Json.Serialization;
using Newtonsoft.Json;
using System;
namespace EquityToolsBackground.Models
{
    public class ResultModel<T>
    {
        public bool Error { get; set; }

        public string ResponseCode { get; set; }

        public string ResponseMessage { get; set; }

        public T Data { get; set; }

        public String ToJson()
        {
            return JsonConvert.SerializeObject(this, Formatting.Indented, new JsonSerializerSettings { ContractResolver = new CamelCasePropertyNamesContractResolver() });
        }
    }
}
