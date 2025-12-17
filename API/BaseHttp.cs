namespace EquityToolsBackground.API
{
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Web;
    using Azure;
    using EquityToolsBackground.Logger;
    using EquityToolsBackground.Models;
    using Newtonsoft.Json;

    public class BaseHttp
    {
        protected string baseUrl;
        protected string token;
        //protected HttpClient client;
        //protected HttpRequestHeaders httpHeaders;
        protected JsonSerializerSettings serializerSettings;

        public BaseHttp(string baseUrl, string token)
        {
            this.baseUrl = baseUrl;
            this.token = token;
            serializerSettings = new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            };
        }

        private HttpClient GetClient(TimeSpan? timeout = null)
        {
            HttpClient client = new HttpClient();
            client.Timeout = timeout ?? new TimeSpan(0, 1, 40);
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            return client;
        }

        public void SetToken(string token)
        {
            this.token = token;
        }

        protected async Task<T> ParseResponseAsync<T>(HttpResponseMessage response)
        {
            JsonSerializerSettings serializerSettings = new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            };
            var body = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<T>(body, serializerSettings);
        }

        public async Task<ResultModel<T>> Get<T>(string endpoint, Dictionary<String, String>? queries = null, TimeSpan? timeout = null)
        {
            Log.Info($"Get url: {baseUrl}/{endpoint}");
            try
            {
                HttpClient client = GetClient(timeout);
                endpoint = AddQueriesToEndpoint($"{baseUrl}/{endpoint}", queries);
                var response = await client.GetAsync(endpoint, HttpCompletionOption.ResponseHeadersRead);
                Log.Info($"Get result code: {response.StatusCode}; result body: {await response.Content.ReadAsStringAsync()}");
                ResultModel<T> result = await ParseResponseAsync<ResultModel<T>>(response);
                
                return result;
            }
            catch(Exception ex)
            {
                Log.Error($"Get Error: {ex.Message}");
                return new ResultModel<T>()
                {
                    ResponseCode = "GetError",
                    ResponseMessage = ex.Message,
                    Error = true
                };
            }
        }
        
        public async Task<ResultModel<T>> Get2<T>(string endpoint, Dictionary<String, String>? queries = null, TimeSpan? timeout = null)
        {
            Log.Info($"Get url: {baseUrl}/{endpoint}");
            try
            {
                HttpClient client = GetClient(timeout);
                endpoint = AddQueriesToEndpoint($"{baseUrl}/{endpoint}", queries);
                var response = await client.GetAsync(endpoint, HttpCompletionOption.ResponseHeadersRead);
                Log.Info($"Get result code: {response.StatusCode}; result body: {await response.Content.ReadAsStringAsync()}");
                T result = await ParseResponseAsync<T>(response);
                ResultModel<T> resultModel = new ResultModel<T>();
                resultModel.Data = result;
                resultModel.Error = false;
                return resultModel;
            }
            catch(Exception ex)
            {
                Log.Error($"Get Error: {ex.Message}");
                return new ResultModel<T>()
                {
                    ResponseCode = "GetError",
                    ResponseMessage = ex.Message,
                    Error = true
                };
            }
        }
        
        public async Task<ResultModel<T>> GetWithoutResult<T>(string endpoint, Dictionary<String, String>? queries = null, TimeSpan? timeout = null)
        {
            Log.Info($"Get url: {baseUrl}/{endpoint}");
            try
            {
                HttpClient client = GetClient(timeout);
                endpoint = AddQueriesToEndpoint($"{baseUrl}/{endpoint}", queries);
                var response = await client.GetAsync(endpoint, HttpCompletionOption.ResponseHeadersRead);
                Log.Info($"Get result code: {response.StatusCode}; result body: {await response.Content.ReadAsStringAsync()}");
                T result = await ParseResponseAsync<T>(response);
                ResultModel<T> resultModel = new ResultModel<T>();
                resultModel.Data = result;
                resultModel.Error = false;
                return resultModel;
            }
            catch(Exception ex)
            {
                Log.Error($"Get Error: {ex.Message}");
                return new ResultModel<T>()
                {
                    ResponseCode = "GetError",
                    ResponseMessage = ex.Message,
                    Error = true
                };
            }
        }

        public async Task<ResultModel<T>> Post<T>(string endpoint, object obj, Dictionary<String, String>? queries = null, TimeSpan? timeout = null)
        {
            Log.Info($"Post url: {baseUrl}/{endpoint}");
            var serializedEntity = JsonConvert.SerializeObject(obj, serializerSettings);
            var content = new StringContent(serializedEntity, System.Text.Encoding.UTF8, "application/json");
            Log.Info($"Post content: {serializedEntity}");
            
            try
            {
                HttpClient client = GetClient(timeout);
                endpoint = AddQueriesToEndpoint($"{baseUrl}/{endpoint}", queries);
                var response = await client.PostAsync(endpoint, content);
                Log.Info($"Post result code: {response.StatusCode}; result body: {await response.Content.ReadAsStringAsync()}");
                return await ParseResponseAsync<ResultModel<T>>(response);
            }
            catch (Exception ex)
            {
                Log.Error($"Post Error: {ex.Message}");
                return new ResultModel<T>()
                {
                    ResponseCode = "GetError",
                    ResponseMessage = ex.Message,
                    Error = true
                };
            }
        }

        public async Task<ResultModel<T>> Put<T>(string endpoint, object entity, Dictionary<String, String>? queries = null, TimeSpan? timeout = null)
        {
            Log.Info($"Put url: {baseUrl}/{endpoint}");
            var serializedEntity = JsonConvert.SerializeObject(entity, serializerSettings);
            Log.Info($"Put content: {serializedEntity}");
            var content = new StringContent(serializedEntity, System.Text.Encoding.UTF8, "application/json");
            
            try
            {
                HttpClient client = GetClient(timeout);
                endpoint = AddQueriesToEndpoint($"{baseUrl}/{endpoint}", queries);
                var response = await client.PutAsync(endpoint, content);
                Log.Info($"Put result code: {response.StatusCode}; result body: {await response.Content.ReadAsStringAsync()}");
                return await ParseResponseAsync<ResultModel<T>>(response);
            }
            catch (Exception ex)
            {
                Log.Error($"Put Error: {ex.Message}");
                return new ResultModel<T>()
                {
                    ResponseCode = "GetError",
                    ResponseMessage = ex.Message,
                    Error = true
                };
            }
        }

        public async Task<ResultModel<T>> Delete<T>(string endpoint, object entity, Dictionary<String, String>? queries = null, TimeSpan? timeout = null)
        {
            Log.Info($"Delete url: {baseUrl}/{endpoint}");
            var serializedEntity = JsonConvert.SerializeObject(entity, serializerSettings);
            Log.Info($"Delete content: {serializedEntity}");
            var content = new StringContent(serializedEntity, System.Text.Encoding.UTF8, "application/json");
            
            try
            {
                HttpClient client = GetClient(timeout);
                endpoint = AddQueriesToEndpoint($"{baseUrl}/{endpoint}", queries);
                var response = await client.DeleteAsync(endpoint); //, content);
                Log.Info($"Delete result code: {response.StatusCode}; result body: {await response.Content.ReadAsStringAsync()}");
                return await ParseResponseAsync<ResultModel<T>>(response);
            }
            catch (Exception ex)
            {
                Log.Error($"Delete Error: {ex.Message}");
                return new ResultModel<T>()
                {
                    ResponseCode = "GetError",
                    ResponseMessage = ex.Message,
                    Error = true
                };
            }
        }

        private string AddQueriesToEndpoint(string endpoint, Dictionary<string, string>? queries = null)
        {
            if (queries == null || queries.Count == 0) return endpoint;

            UriBuilder uriBuilder;
            if (Uri.TryCreate(endpoint, UriKind.Absolute, out Uri uri))
            {
                uriBuilder = new UriBuilder(uri);
            }
            else
            {
                uriBuilder = new UriBuilder(endpoint);
            }

            var query = HttpUtility.ParseQueryString(uriBuilder.Query);

            foreach (var kvp in queries)
            {
                query[kvp.Key] = kvp.Value;
            }

            uriBuilder.Query = query.ToString();

            return uriBuilder.ToString();
        }

    }

    enum ApplicationType
    {
        Proxy,
        ExternalProvider,
        UserManagement,
        BrokerIntegration
    }

}
