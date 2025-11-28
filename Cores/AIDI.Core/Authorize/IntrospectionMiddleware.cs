using AIDI.Model.Config;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace AIDI.Core.Authorize
{
    public class IntrospectionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string _authority;
        private readonly string _clientId;
        private readonly string _clientSecret;
        private readonly IAppSettings _iAppSettings;

        public IntrospectionMiddleware(RequestDelegate next, IHttpClientFactory httpClientFactory, IConfiguration config)
        {
            _next = next;
            _httpClientFactory = httpClientFactory;
            _authority = config["ApiConfiguration:IdentityServerBaseUrl"];
            _clientId = "api_introspection_client";
            _clientSecret = "super_secret"; // plaintext
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var authHeader = context.Request.Headers["Authorization"].ToString();

            if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
            {
                var token = authHeader.Substring("Bearer ".Length).Trim();
                var client = _httpClientFactory.CreateClient();

                var request = new HttpRequestMessage(HttpMethod.Post, $"{_authority}/connect/introspect");
                request.Headers.Authorization = new AuthenticationHeaderValue(
                    "Basic",
                    Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes($"{_clientId}:{_clientSecret}"))
                );

                request.Content = new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["token"] = token
                });

                var response = await client.SendAsync(request);
                if (!response.IsSuccessStatusCode)
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return;
                }

                var content = await response.Content.ReadAsStringAsync();
                var data = JsonSerializer.Deserialize<JsonElement>(content);

                if (!data.TryGetProperty("active", out var active) || !active.GetBoolean())
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return;
                }
            }

            await _next(context);
        }
    }
}
