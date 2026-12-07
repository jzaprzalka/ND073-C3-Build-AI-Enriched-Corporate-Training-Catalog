using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Udacity.springerlookupdemo
{
    
    public static class SpringerLookup
    {
        
        /* 

          This is where you will configure your Spring API Key
          
        */
        // Read API key from environment variable
        private static readonly string? apikey = Environment.GetEnvironmentVariable("OPENACCESS_API_KEY");
        private static readonly Uri springerapiendpoint = new("https://api.springernature.com/openaccess/json");

        #region Class used to deserialize the request
        private class InputRecord
        {
            public class InputRecordData
            {
                public string? ArticleName { get; set; }
            }

            public string? RecordId { get; set; }
            public InputRecordData? Data { get; set; }
        }

        private class WebApiRequest
        {
            public List<InputRecord>? Values { get; set; }
        }
        #endregion

        #region Classes used to serialize the response

        private class OutputRecord
        {
            public class OutputRecordData
            {
                public string PublicationName { get; set; } = "";
                public string Publisher { get; set; } = "";
                public string DOI { get; set; } = "";
                public string PublicationDate { get; set; } = "";
            }

            public class OutputRecordMessage
            {
                public string Message { get; set; } = string.Empty;
            }

            public string? RecordId { get; set; }
            public OutputRecordData? Data { get; set; }
            public List<OutputRecordMessage> Errors { get; set; } = new();
            public List<OutputRecordMessage> Warnings { get; set; } = new();
        }

        private class WebApiResponse
        {
            public List<OutputRecord> Values { get; set; } = new();
        }
        #endregion

        [Function("SpringerLookup")]
        public static async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = null)] HttpRequest req,
            FunctionContext context)
        {
            context.GetLogger("SpringerLookup")
                .LogInformation("Entity Search function: C# HTTP trigger function processed a request.");

            if (string.IsNullOrWhiteSpace(apikey))
            {
                return new ObjectResult("OPENACCESS_API_KEY is not configured.")
                {
                    StatusCode = StatusCodes.Status500InternalServerError
                };
            }

            var response = new WebApiResponse
            {
                Values = new List<OutputRecord>()
            };

            string requestBody;
            using (var reader = new StreamReader(req.Body))
            {
                requestBody = await reader.ReadToEndAsync();
            }
            var data = JsonConvert.DeserializeObject<WebApiRequest>(requestBody);

            // Do some schema validation
            if (data == null)
            {
                return new BadRequestObjectResult("The request schema does not match expected schema.");
            }
            if (data.Values == null)
            {
                return new BadRequestObjectResult("The request schema does not match expected schema. Could not find values array.");
            }

            // Calculate the response for each value.
            foreach (var record in data.Values)
            {
                if (record == null || record.RecordId == null) continue;

                var responseRecord = new OutputRecord { RecordId = record.RecordId };

                try
                {
                    // Await the async method rather than blocking with .Result to avoid thread starvation.
                    responseRecord.Data = await GetEntityMetadata(record.Data?.ArticleName ?? string.Empty);
                }
                catch (Exception e)
                {
                    // Something bad happened, log the issue.
                    var error = new OutputRecord.OutputRecordMessage
                    {
                        Message = e.Message
                    };

                    responseRecord.Errors.Add(error);
                }
                finally
                {
                    response.Values.Add(responseRecord);
                }
            }

            return (ActionResult)new OkObjectResult(response);
        }

        #region Methods to call the Springer API
        
        
        private static async Task<OutputRecord.OutputRecordData> GetEntityMetadata(string title)
        {
            var result = new OutputRecord.OutputRecordData();

            var uri = $"{springerapiendpoint}?q={Uri.EscapeDataString($"title:\"{title}\"")}&api_key={Uri.EscapeDataString(apikey!)}";

            using (var client = new HttpClient())
            using (var request = new HttpRequestMessage(HttpMethod.Get, uri))
            {
                var httpResponse = await client.SendAsync(request);
                httpResponse.EnsureSuccessStatusCode();
                string responseBody = await httpResponse.Content.ReadAsStringAsync();
                var springerresults = JObject.Parse(responseBody);
                var parsedresults = springerresults["records"]?.Children().ToList() ?? new List<JToken>();

                foreach (var t in parsedresults)
                {
                    result.DOI = t.Value<string>("doi") ?? result.DOI;
                    result.PublicationDate = t.Value<string>("publicationDate") ?? result.PublicationDate;
                    result.PublicationName = t.Value<string>("publicationName") ?? result.PublicationName;
                    result.Publisher = t.Value<string>("publisher") ?? result.Publisher;
                }
            }

            return result;
        }

        
        #endregion
    }
}
