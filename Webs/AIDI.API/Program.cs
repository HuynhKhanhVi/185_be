using AIDI.API.Helpers;
using AIDI.Core.Authorize;
using AIDI.Core.Configurations;
using AIDI.Core.Hubs;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogRequests;
using AIDI.Core.Providers;
using AIDI.Core.Securities;
using AIDI.Core.Services.Emails;
using AIDI.Core.SignalR;
using AIDI.Core.Sockets;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Model.Config;
using AIDI.Redis;
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using Hangfire;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading.RateLimiting;
using System.Threading.Tasks;
internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        string firebaseServiceAccountPath = AppDomain.CurrentDomain.BaseDirectory + builder.Configuration["AppSettings:Firebase:ServiceAccountPath"]!;

        FirebaseApp.Create(new AppOptions
        {
            Credential = GoogleCredential.FromFile(firebaseServiceAccountPath)
            // Hoặc: GoogleCredential.FromStream(stream)
        });

        // Cấu hình Rate Limiter
        builder.Services.AddRateLimiter(options =>
        {
            options.AddFixedWindowLimiter(policyName: "Fixed", options =>
            {
                options.PermitLimit = 100; // Tối đa 100 request
                options.Window = TimeSpan.FromMinutes(1);
                options.QueueLimit = 2;
                options.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
            });
        });

        //Sử dụng Mailkit
        var mailsettings = builder.Configuration.GetSection("MailSettings");
        builder.Services.Configure<MailSettings>(mailsettings);
        builder.Services.AddTransient<IEmailSender, SendMailService>();

        // Add services to the container.
        var assembly = typeof(Program).Assembly.GetName().Name;
        var connectionString = builder.Configuration.GetConnectionString("CoreConnection2");

        var swaggerOption = builder.Configuration.GetSection(nameof(SwaggerOptions)).Get<SwaggerOptions>();
        var apiConfiguration = builder.Configuration.GetSection(nameof(ApiConfiguration)).Get<ApiConfiguration>();

        builder.Services.AddHangfire(x => x.UseSqlServerStorage(connectionString));
        builder.Services.AddHangfireServer(o =>
        {
            o.Queues = new[] { "critical", "default" };   // thêm tất cả queues bạn dùng
        });


        builder.Services.AddSingleton(apiConfiguration);

        builder.Services.AddControllers();

        builder.Services.AddHttpContextAccessor();

        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        builder.Services.AddCors(o => o.AddPolicy("CoreCorsPolicy", builder =>
        {
            builder.WithOrigins(
                "https://localhost:3000",
                "https://185-fe.ddns.net",
                "https://192.168.1.200:3000",
                "https://192.168.1.237:3000",
                "https://42.117.124.83:60517",
                "https://185-fe.ddns.net:60517",
                "https://trungtambaoton-cms.hongvan.online",
                "https://hongvan.online"
                )
           .AllowAnyHeader()
           .AllowAnyMethod()
           .AllowCredentials();
        }));

        builder.Services.AddOptions();

        builder.Services.Configure<CookiePolicyOptions>(options =>
        {
            // This lambda determines whether user consent for non-essential cookies is needed for a given request.
            options.CheckConsentNeeded = context => true;

            options.MinimumSameSitePolicy = SameSiteMode.None;
        });

        builder.Services.AddAntiforgery((options) =>
        {
            options.Cookie.Name = "antiforgerytoken";
            options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
            options.HeaderName = "x-antiforgery-token";
        });

        builder.Services.AddMvc();

        builder.Services.AddDistributedMemoryCache();

        builder.Services.AddSignalR(option =>
        {
            option.EnableDetailedErrors = true;
        });


        builder.Services.AddControllersWithViews();

        builder.Services.AddSession(options =>
        {
            options.IdleTimeout = TimeSpan.FromMinutes(60); // We set Time here 

            options.Cookie.HttpOnly = true;

            options.Cookie.IsEssential = true;
        });

        builder.Services.Configure<FormOptions>(options =>
        {
            options.MultipartBodyLengthLimit = ConfigConstants.File.MAX_SIZE_FILE_3D_MB * 1024 * 1024; // 1GB
        });

        builder.WebHost.ConfigureKestrel(options =>
        {
            // Ẩn header Server của Kestrel
            options.AddServerHeader = false; // ⬅️ tắt "Server: Kestrel"

            options.Limits.MaxRequestBodySize = ConfigConstants.File.MAX_SIZE_FILE_3D_MB * 1024 * 1024; // 1000 MB

            options.Limits.KeepAliveTimeout = TimeSpan.FromSeconds(30);

            options.Limits.RequestHeadersTimeout = TimeSpan.FromSeconds(10);

            options.Limits.MaxConcurrentConnections = 1000;
        });

        builder.Services.Configure<IISServerOptions>(options =>
        {
            options.MaxRequestBodySize = ConfigConstants.File.MAX_SIZE_FILE_3D_MB * 1024 * 1024;
        });

        #region AppSettings
        builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));

        builder.Services.AddSingleton<IAppSettings>(sp => sp.GetRequiredService<IOptions<AppSettings>>().Value);

        ConnectionConstants.CORE_CONNECTION_STRING = builder.Configuration.GetConnectionString("CoreConnection");
        ConnectionConstants.CORE_CONNECTION2_STRING = builder.Configuration.GetConnectionString("CoreConnection2");
        SSHServerDatabaseConfig.Configure(builder.Configuration.GetSection("SSHServerDatabases"));
        DatabaseConfig.Configure(builder.Configuration.GetSection("Databases"));

        ConfigRedis.Configure(builder.Configuration.GetSection("AppSettings"));
        SocketCoreConfig.Configure(builder.Configuration.GetSection("SocketCore"));

        LanguageService.ConfigureFile(builder.Configuration.GetSection("AppSettings"));

        // MySQL
        // services.AddTransient<Core2Context>(_ => new Core2Context(ConnectionConstants.CoreConnection2String));

        builder.Services.AddScoped<ICore2Context, Core2Context>();

        builder.Services.AddScoped<ISocketExample, SocketExample>();

        // FTP
        builder.Services.Configure<Ftp>(builder.Configuration.GetSection("Ftp"));

        builder.Services.AddSingleton<IFtp>(sp => sp.GetRequiredService<IOptions<Ftp>>().Value);
        #endregion

        builder.Services.IncludeDependencyExtension(builder.Configuration);

        JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();
        SiteKeyConfig.Configure(builder.Configuration.GetSection("JWT"));
        var key = Encoding.ASCII.GetBytes(SiteKeyConfig.Token);

        //builder.Services.AddAuthentication(options =>
        //{
        //    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
        //    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        //    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;

        //});

        builder.Services.AddAuthentication(options =>
        {
            options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;

        }).AddJwtBearer("Bearer", o =>
        {
            o.Authority = apiConfiguration.IdentityServerBaseUrl;
            o.Audience = apiConfiguration.OidcApiName;
            o.RequireHttpsMetadata = apiConfiguration.RequireHttpsMetadata;
            o.MapInboundClaims = false;
            o.Events = new JwtBearerEvents
            {
                OnAuthenticationFailed = ctx =>
                {
                    Console.WriteLine("JWT auth failed: " + ctx.Exception.Message);
                    return Task.CompletedTask;
                },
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
            o.TokenValidationParameters = new TokenValidationParameters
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
                NameClaimType = "sub",
                ClockSkew = TimeSpan.FromSeconds(10)
            };
        });

        //builder.Services.AddAuthorization();

        // Chỉ cho phép môi trường Dev hiện Swagger
        if (builder.Environment.IsDevelopment())
        {
            builder.Services.AddSwaggerGen(options =>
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

        builder.Services.AddHttpClient();    

        var app = builder.Build();

        app.Use((ctx, next) =>
        {
            ctx.Response.Headers.Remove("Server");

            return next();
        });

        // 3️⃣ Ghi log (để log cả request bị chặn hoặc rate limit)
        app.UseMiddleware<LogRequestMiddleware>(PathConstant.FOLDER_LOG_REQUEST, ConfigConstants.ALIAS_LOG_REQUEST);

        // 1️⃣ Bảo mật đầu tiên – chặn request sớm
        app.UseMiddleware<SecurityFilterMiddleware>();

        // 2️⃣ Giới hạn tần suất request
        app.UseRateLimiter();

        // 4️⃣ Thêm các header bảo mật
        app.Use(async (context, next) =>
        {
            context.Response.Headers["X-Content-Type-Options"] = "nosniff";
            context.Response.Headers["X-Frame-Options"] = "DENY";
            context.Response.Headers["X-XSS-Protection"] = "1; mode=block";
            context.Response.Headers["Referrer-Policy"] = "no-referrer";
            context.Response.Headers["Permissions-Policy"] =
                "geolocation=(), microphone=(), camera=(), fullscreen=(self)"; // ⚡ chặn truy cập tài nguyên nhạy cảm
            context.Response.Headers["Strict-Transport-Security"] =
                "max-age=31536000; includeSubDomains"; // ⚡ ép HTTPS toàn domain

            await next();
        });

        // Configure the HTTP request pipeline.
        // Chỉ cho phép môi trường Dev hiện Swagger
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger(options =>
            {
                options.SerializeAsV2 = true;
                options.RouteTemplate = swaggerOption.JsonRoute;
            });
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint(swaggerOption.UIEndpoint.Replace("{version}", swaggerOption.Name), swaggerOption.Description);
                options.OAuthClientId(apiConfiguration.OidcSwaggerUIClientId);
                options.OAuthAppName(apiConfiguration.ApiName);
                options.OAuthUsePkce();
                options.InjectStylesheet("/swagger/ui/custom.css");
                options.RoutePrefix = string.Empty;
                options.DefaultModelsExpandDepth(-1);
            });
        }
        else
        {
            // ❌ Chặn hoàn toàn Swagger UI
            app.Use(async (context, next) =>
            {
                if (context.Request.Path.StartsWithSegments("/swagger") ||
                    context.Request.Path.Value?.EndsWith("index.html") == true)
                {
                    context.Response.StatusCode = StatusCodes.Status404NotFound;
                    await context.Response.WriteAsync("Not Found");
                    return;
                }

                await next();
            });
        }

        app.UseHttpsRedirection();

        app.UseHsts();

        // Custom lỗi trả về khi có lỗi ở server, tránh leak lỗi code ra
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/error");

            app.Map("/error", () => Results.Problem(statusCode: 500, title: "Unexpected error"));
        }

        FileExtensionContentTypeProvider fileExtensionContentTypeProvider = new FileExtensionContentTypeProvider();
        fileExtensionContentTypeProvider.Mappings[".xlsx"] = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

        app.UseStaticFiles();

        app.UseRouting();

        //app.UseHttpsRedirection();

        app.UseCors("CoreCorsPolicy");

        app.UseHangfireDashboard("/hangfire", new Hangfire.DashboardOptions
        {
            Authorization = new[] { new AllowAllDashboardAuthorizationFilter() }
        });

        app.MapHub<SignalRServices>("/SignalrHub");

        app.UseSession();

        // app.UseMiddleware<IntrospectionMiddleware>();

        app.UseMiddleware<JwtMiddleware>();

        app.UseAuthentication();

        app.UseAuthorization();

        app.MapControllers();

        if (app.Environment.IsDevelopment())
        {
            app.UseHangfireDashboard("/hangfire", new Hangfire.DashboardOptions
            {
                Authorization = new[] { new AllowAllDashboardAuthorizationFilter() }
            });
        }

        app.Run();
    }
}
