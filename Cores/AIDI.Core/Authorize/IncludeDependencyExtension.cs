using AIDI.Core.Configurations;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;

namespace AIDI.Core.Authorize
{
    public static class IncludeDependencyExtension
    {
        public static void IncludeSwaggerCustom(this IServiceCollection services, IConfiguration configuration)
        {

            services.Configure<ApiBehaviorOptions>(options => options.SuppressModelStateInvalidFilter = true);

            var swaggerOption = configuration.GetSection(nameof(SwaggerOptions)).Get<SwaggerOptions>();
            var apiConfiguration = configuration.GetSection(nameof(ApiConfiguration)).Get<ApiConfiguration>();

            services.AddSingleton(apiConfiguration);


            #region Services
            //services.AddSingleton<ICloudService, CloudService>();
            #endregion


            JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();

            services.AddAuthentication(options =>
            {
                options.DefaultScheme = "Bearer";
                options.DefaultAuthenticateScheme = "Bearer";
                options.DefaultChallengeScheme = "Bearer";


            }).AddJwtBearer("Bearer", o =>
            {
                o.Authority = apiConfiguration.IdentityServerBaseUrl;
                o.Audience = apiConfiguration.OidcApiName;
                o.RequireHttpsMetadata = apiConfiguration.RequireHttpsMetadata;
                o.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var accessToken = context.Request.Query["access_token"];
                        if (string.IsNullOrEmpty(accessToken) == false)
                        {
                            context.Token = accessToken;
                        }
                        return Task.CompletedTask;
                    }
                };
            });
            services.AddControllers();
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc(swaggerOption.Name, new OpenApiInfo { Title = swaggerOption.Info.Title, Version = swaggerOption.Info.Version });

                options.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.OAuth2,
                    Flows = new OpenApiOAuthFlows
                    {
                        Implicit = new OpenApiOAuthFlow
                        {
                            AuthorizationUrl = new Uri($"{apiConfiguration.IdentityServerBaseUrl}/connect/authorize"),
                            TokenUrl = new Uri($"{apiConfiguration.IdentityServerBaseUrl}/connect/token"),
                            Scopes = new Dictionary<string, string> {
                                { apiConfiguration.OidcApiName, apiConfiguration.ApiName }
                            }
                        },


                    },
                    In = ParameterLocation.Header
                });

                var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));

                options.OperationFilter<AuthorizeCheckOperationFilter>();
            });
        }
    }
}
