using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace TestMauiApp
{
    public class DemoClient
    {
        public DemoClient(HttpClient httpClient, ILogger<DemoClient> logger)
        {
            _httpClient = httpClient;
            this.logger = logger;
        }

        private readonly HttpClient _httpClient;
        private readonly ILogger<DemoClient> logger;

        public string CallApiService()
        {
            logger.LogInformation("About to call /weatherforecast endpoint of API service.");
            logger.LogInformation("HTTP Client Base Address: {BaseAddress}", _httpClient.BaseAddress);

            var result = _httpClient.GetAsync("/weatherforecast").Result;

            if (result.StatusCode == System.Net.HttpStatusCode.OK)
            {
                var content = result.Content.ReadAsStringAsync().Result;
                logger.LogInformation("API service response content: {Content}", content);
                return content;
            }
            else
            {
                logger.LogWarning("API service returned non-success status code: {StatusCode}", result.StatusCode);
                return $"Error: {result.StatusCode}";
            }
        }
    }
}
