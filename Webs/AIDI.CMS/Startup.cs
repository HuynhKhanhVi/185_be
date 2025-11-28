using AIDI.Core.Authorize;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using AIDI.EF;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using AIDI.Dapper.Interfaces;
using AIDI.Core.Providers;
using AIDI.Core.Services.Roles;
using AIDI.Dapper;
using AIDI.Model.Config;
using Microsoft.Extensions.Options;
using AIDI.Define;
using AIDI.Redis;
using AIDI.Core.Hubs;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection.Extensions;
using JavaScriptEngineSwitcher.V8;
using JavaScriptEngineSwitcher.Extensions.MsDependencyInjection;
using React.AspNet;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using AIDI.Core.PushNotifications;
using AIDI.Core.Sockets;
using AIDI.Core.Services.Users;
using AIDI.Core.Caches;
using AIDI.Core.Configurations;

namespace AIDI.CMS
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            //services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddReact();

            // Make sure a JS engine is registered, or you will get an error!
            services.AddJsEngineSwitcher(options => options.DefaultEngineName = V8JsEngine.EngineName)
              .AddV8();

            services.AddMvc(option => option.EnableEndpointRouting = false);

            //services.AddDbContext<ApplicationDbContext>(options =>
            //   options.UseSqlServer(Configuration.GetConnectionString("AIDIConnection")));

            services.AddSignalR(option =>
            {
                option.EnableDetailedErrors = true;
            });

            services.AddControllers();
            services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);//We set Time here 
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });
            services.AddHttpContextAccessor();

            #region Appsettings
            services.Configure<AppSettings>(Configuration.GetSection("AppSettings"));
            services.AddSingleton<IAppSettings>(sp =>
             sp.GetRequiredService<IOptions<AppSettings>>().Value);
            // Constants.String.Connectionstring = Configuration.GetConnectionString("AIDIConnection");
            ConfigRedis.Configure(Configuration.GetSection("AppSettings"));

            // FTP
            services.Configure<Ftp>(Configuration.GetSection("Ftp"));
            services.AddSingleton<IFtp>(sp =>
             sp.GetRequiredService<IOptions<Ftp>>().Value);
            #endregion

            services.AddScoped<IAIDIContext, AIDIContext>();

            services.AddScoped<ICacheService, CacheService>();

            #region Provider
            //services.AddScoped<IFileProvider, FileProvider>();
            services.AddScoped<IEmailProvider, EmailProvider>();
            services.AddScoped<ISMSProvider, SMSProvider>();
            services.AddScoped<IDDoSProvider, DDoSProvider>();
            #endregion

            #region Identity
            //services.AddAuthentication("Bearer")
            //  .AddIdentityServerAuthentication("Bearer", options =>
            //  {
            //      // required audience of access tokens
            //      options.ApiName = "web";
            //      //options.c
            //      // auth server base endpoint (this will be used to search for disco doc)
            //      options.Authority = "https://localhost:5055";
            //      //options.
            //      //options.OperationProcessors.Add(new OperationSecurityScopeProcessor("oauth2"));

            //  });

            //services.AddSwaggerGen(options =>
            //{
            //    options.SwaggerDoc("v1", new OpenApiInfo { Title = "AIDI.CMS", Version = "v1" });
            //    // Set the comments path for the Swagger JSON and UI.
            //    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            //    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            //    options.IncludeXmlComments(xmlPath);

            //    options.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme
            //    {
            //        Type = SecuritySchemeType.OAuth2,
            //        Flows = new OpenApiOAuthFlows
            //        {
            //            Password = new OpenApiOAuthFlow
            //            {

            //                AuthorizationUrl = new Uri("https://localhost:5055/connect/authorize"),
            //                TokenUrl = new Uri("https://localhost:5055/connect/token"),
            //                Scopes = new Dictionary<string, string>
            //                {
            //                    {"web", "Demo API - full access"}
            //                }
            //            }
            //        }
            //    });

            //    options.OperationFilter<AuthorizeCheckOperationFilter>();

            //});
            #endregion


            services.AddCors(o => o.AddPolicy("CoreCorsPolicy", builder =>
            {
                builder
                    //.WithOrigins(Configuration["AllowedOrigins"])
                    .AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader();
                //.AllowCredentials();
            }));

            #region configure jwt authentication
            SiteKeys.Configure(Configuration.GetSection("JWT"));
            var key = Encoding.ASCII.GetBytes(SiteKeys.Token);

            // services.addi<IdentityUser>();
            services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                // x.RequireAuthenticatedSignIn = true;
            })
            .AddJwtBearer(token =>
            {
                token.RequireHttpsMetadata = false;
                token.SaveToken = true;
                token.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    //Same Secret key will be used while creating the token
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    //Usually, this is your application base URL
                    ValidIssuers = new string[] { SiteKeyConfig.UrlAppMobile },
                    ValidateAudience = true,
                    //Here, we are creating and using JWT within the same application.
                    //In this case, base URL is fine.
                    //If the JWT is created using a web service, then this would be the consumer URL.
                    ValidAudiences = new string[] { SiteKeyConfig.UrlAppMobile },
                    RequireExpirationTime = true,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };
            });
            #endregion

            services.AddSwaggerGen(s =>
            {
                s.SwaggerDoc("v1", new OpenApiInfo { Title = "API: AIDI", Version = "v1" });

                // Set the comments path for the Swagger JSON and UI.
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                s.IncludeXmlComments(xmlPath);
                //s.OperationFilter<FileUploadOperation>();

                s.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    In = ParameterLocation.Header,
                    Description = "Please insert JWT with Bearer into field",
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer"
                });

                s.AddSecurityRequirement(new OpenApiSecurityRequirement()
                {
                    {
                        new OpenApiSecurityScheme
                        {

                        Reference = new OpenApiReference
                            {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                            },
                            Scheme = "oauth2",
                            Name = "Bearer",
                            In = ParameterLocation.Header,

                        },
                        new List<string>()
                    }
                });
            });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
               // app.UseSwagger();
                //app.UseSwaggerUI(options =>
                //{

                //    options.SwaggerEndpoint("/swagger/v1/swagger.json", "AIDI.CMS v1");
                //    options.OAuthClientId("swager.aidi.admin");
                //    options.OAuthAppName("Demo API - Swagger");
                //    options.OAuthUsePkce();
                //    // options.OAuthUseBasicAuthenticationWithAccessCodeGrant();

                //});

            }
            app.UseSwagger(c =>
            {
                c.PreSerializeFilters.Add((document, request) =>
                {
                    var paths = document.Paths.ToDictionary(item => item.Key.ToLowerInvariant(), item => item.Value);

                    document.Paths.Clear();

                    foreach (var pathItem in paths)
                    {
                        document.Paths.Add(pathItem.Key, pathItem.Value);
                    }
                });
            });

            //Enable the Swagger UI middleware and the Swagger generator
            app.UseSwaggerUI(s =>
            {
                s.SwaggerEndpoint("/swagger/v1/swagger.json", "Project API v1.1");

                s.InjectStylesheet("/swagger-ui/custom.css");
            });

           //app.UseCors("AllowAllOrigins");
            app.UseCors("CoreCorsPolicy");
            app.UseSession();

            app.UseHttpsRedirection();

            app.UseRouting();

            app.Use(async (context, next) =>
            {
                // var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                // var JWToken = context.Session.GetString("JWToken");
                var authoriztion = context.Request.Headers["Authorization"].FirstOrDefault();

                if (authoriztion != null)
                {
                    bool bearer = (bool)(authoriztion.StartsWith("Bearer"));

                    if (!bearer)
                    {
                        var token = authoriztion.Split(" ").Last();

                        context.Request.Headers.Remove("Authorization");

                        context.Request.Headers.Add("Authorization", "Bearer " + token);
                    }
                }

                await next();
            });

            // Initialise ReactJS.NET. Must be before static files.
            app.UseReact(config =>
            {
                // If you want to use server-side rendering of React components,
                // add all the necessary JavaScript files here. This includes
                // your components as well as all of their dependencies.
                // See http://reactjs.net/ for more information. Example:
                //config
                //  .AddScript("~/js/First.jsx")
                //  .AddScript("~/js/Second.jsx");

                // If you use an external build too (for example, Babel, Webpack,
                // Browserify or Gulp), you can improve performance by disabling
                // ReactJS.NET's version of Babel and loading the pre-transpiled
                // scripts. Example:
                config
                  .SetLoadBabel(false)
                  .SetLoadReact(false)
                  .AddScriptWithoutTransform("~/react/vendor.vendor.js")
                  .AddScriptWithoutTransform("~/react/main.bundle.js");
            });

            app.UseStaticFiles();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseMvc(routes =>
            {
                routes.MapRoute("reactAdmin1", "Admin/{path?}", new { area = "Admin", controller = "Home", action = "Index" });
            });

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapHub<ExampleHub>("/ExampleHub");

                endpoints.MapControllerRoute(
                    name: "reactAdmin2",
                    pattern: "Admin/{path?}",
                    defaults: new
                    {
                        area = "Admin",
                        controller = "Home",
                        action = "Index"
                    });

                endpoints.MapControllers();
            });
        }
    }
}
