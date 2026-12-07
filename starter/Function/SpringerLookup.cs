using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace Udacity.springerlookupdemo
{
    
    public static class SpringerLookup
    {
        private static readonly Uri arxivApiEndpoint = new("https://export.arxiv.org/api/query");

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
                public string ArxivId { get; set; } = "";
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

        #region Methods to call the arXiv Atom API
        
        
        private static async Task<OutputRecord.OutputRecordData> GetEntityMetadata(string title)
        {
            var result = new OutputRecord.OutputRecordData();

            if (string.IsNullOrWhiteSpace(title))
            {
                return result;
            }

            var encodedQuery = Uri.EscapeDataString($"ti:\"{title}\"");
            var uri = $"{arxivApiEndpoint}?search_query={encodedQuery}&max_results=3";

            using (var client = new HttpClient())
            using (var request = new HttpRequestMessage(HttpMethod.Get, uri))
            {
                client.DefaultRequestHeaders.UserAgent.ParseAdd("ArxivTitleFetcher/1.0");
                var httpResponse = await client.SendAsync(request);
                httpResponse.EnsureSuccessStatusCode();
                string responseBody = await httpResponse.Content.ReadAsStringAsync();
                var doc = XDocument.Parse(responseBody);
                XNamespace atom = "http://www.w3.org/2005/Atom";
                XNamespace arxiv = "http://arxiv.org/schemas/atom";

                var entry = doc.Descendants(atom + "entry").FirstOrDefault();
                if (entry is null)
                {
                    return result;
                }

                result.PublicationName = NormalizeWhitespace(entry.Element(atom + "title")?.Value);
                result.PublicationDate = entry.Element(atom + "published")?.Value ?? "";
                result.Publisher = "arXiv";
                result.DOI = NormalizeWhitespace(entry.Element(arxiv + "doi")?.Value);
                result.ArxivId = entry.Element(atom + "id")?.Value.Trim() ?? "";
            }

            return result;
        }

        private static string NormalizeWhitespace(string? value)
        {
            return string.Join(" ", (value ?? string.Empty).Split(
                (char[]?)null,
                StringSplitOptions.RemoveEmptyEntries));
        }

        
        #endregion
    }
}
