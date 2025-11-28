using AIDI.Core.Authorize;
using AIDI.Core.Caches;
using AIDI.Core.Configurations;
using AIDI.Core.Hubs;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogActions;
using AIDI.Core.Logs.LogLogins;
using AIDI.Core.Logs.LogRequests;
using AIDI.Core.OnlyOffices;
using AIDI.Core.Providers;
using AIDI.Core.Services;
using AIDI.Core.Services.Assets;
using AIDI.Core.Services.CalendarFiles;
using AIDI.Core.Services.CalendarJoins;
using AIDI.Core.Services.Calendars;
using AIDI.Core.Services.Departments;
using AIDI.Core.Services.Fields;
using AIDI.Core.Services.FileClouds;
using AIDI.Core.Services.Folders;
using AIDI.Core.Services.LogSendEmails;
using AIDI.Core.Services.Maintenances; // ✅ Services bảo trì
using AIDI.Core.Services.Permissions;
using AIDI.Core.Services.Provinces;
using AIDI.Core.Services.PushNotifications; // ✅ Namespace đúng cho IPushNotificationService
using AIDI.Core.Services.Roles;
using AIDI.Core.Services.SettingSendEmails;
using AIDI.Core.Services.Staffs;
using AIDI.Core.Services.TaskDepartmentService;
using AIDI.Core.Services.TaskFiles;
using AIDI.Core.Services.TaskHistoryService;
using AIDI.Core.Services.TaskUserService;
using AIDI.Core.Services.UserConcurrentlies;
using AIDI.Core.Services.Users;
using AIDI.Core.SignalR; // ✅ SignalR Helper
using AIDI.Core.Sockets;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Model.Config;
using AIDI.Redis;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Http;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        var assembly = typeof(Program).Assembly.GetName().Name;
        var connectionString = builder.Configuration.GetConnectionString("CoreConnection2");

        var swaggerOption = builder.Configuration.GetSection(nameof(SwaggerOptions)).Get<SwaggerOptions>();
        var apiConfiguration = builder.Configuration.GetSection(nameof(ApiConfiguration)).Get<ApiConfiguration>();

        builder.Services.Configure<FormOptions>(options =>
        {
            options.MultipartBodyLengthLimit = ConfigConstants.File.MAX_SIZE_FILE_3D_MB * 1024 * 1024;
            options.ValueLengthLimit = int.MaxValue;
            options.ValueCountLimit = int.MaxValue;
            options.KeyLengthLimit = int.MaxValue;
        });

        builder.WebHost.ConfigureKestrel(options =>
        {
            options.Limits.MaxRequestBodySize = ConfigConstants.File.MAX_SIZE_FILE_3D_MB * 1024 * 1024;
            options.Limits.MaxResponseBufferSize = ConfigConstants.File.MAX_SIZE_FILE_3D_MB * 1024 * 1024;
            options.Limits.KeepAliveTimeout = TimeSpan.FromMinutes(ConfigConstants.Configs.KeepAliveTimeoutMinute);
            options.Limits.RequestHeadersTimeout = TimeSpan.FromMinutes(ConfigConstants.Configs.RequestHeadersTimeoutMinute);
        });

        builder.Services.Configure<HttpClientFactoryOptions>(options =>
        {
            options.HttpClientActions.Add(client =>
            {
                client.Timeout = TimeSpan.FromMinutes(ConfigConstants.Configs.TimeoutMinute);
            });
        });

        builder.Services.Configure<IISServerOptions>(options =>
        {
            options.MaxRequestBodySize = ConfigConstants.File.MAX_SIZE_FILE_3D_MB * 1024 * 1024;
        });

        builder.Services.AddSingleton(apiConfiguration);
        builder.Services.AddControllers();
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        builder.Services.AddCors(o => o.AddPolicy("CorsPolicy", builder =>
        {
            builder.WithOrigins("https://localhost:3000", "https://185-fe.ddns.net", "https://185-fe.ddns.net:60517", "https://trungtambaoton-cms.hongvan.online")
                   .AllowAnyHeader()
                   .AllowAnyMethod()
                   .AllowCredentials()
                   .WithExposedHeaders("File-Size", "Content-Range", "Range");
        }));

        builder.Services.AddOptions();

        builder.Services.Configure<CookiePolicyOptions>(options =>
        {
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
            options.IdleTimeout = TimeSpan.FromMinutes(60);
            options.Cookie.HttpOnly = true;
            options.Cookie.IsEssential = true;
        });

        #region AppSettings
        builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));
        builder.Services.Configure<UploadOptions>(builder.Configuration.GetSection("Upload"));
        builder.Services.AddSingleton<IAppSettings>(sp => sp.GetRequiredService<IOptions<AppSettings>>().Value);

        ConnectionConstants.CORE_CONNECTION_STRING = builder.Configuration.GetConnectionString("CoreConnection");
        ConnectionConstants.CORE_CONNECTION2_STRING = builder.Configuration.GetConnectionString("CoreConnection2");
        SSHServerDatabaseConfig.Configure(builder.Configuration.GetSection("SSHServerDatabases"));
        DatabaseConfig.Configure(builder.Configuration.GetSection("Databases"));
        ConfigRedis.Configure(builder.Configuration.GetSection("AppSettings"));
        SocketCoreConfig.Configure(builder.Configuration.GetSection("SocketCore"));
        LanguageService.ConfigureFile(builder.Configuration.GetSection("AppSettings"));

        builder.Services.AddScoped<ICore2Context, Core2Context>();
        builder.Services.AddScoped<ISocketExample, SocketExample>();

        builder.Services.Configure<Ftp>(builder.Configuration.GetSection("Ftp"));
        builder.Services.AddSingleton<IFtp>(sp => sp.GetRequiredService<IOptions<Ftp>>().Value);
        #endregion

        #region Services

        builder.Services.AddScoped<IAIDIContext, AIDIContext>();
        builder.Services.AddScoped<ICacheService, CacheService>();
        builder.Services.AddScoped<IUserService, UserService>();
        builder.Services.AddScoped<ILogLoginService, LogLoginService>();
        builder.Services.AddScoped<ILogActionService, LogActionService>();
        builder.Services.AddScoped<IUserConcurrentlyService, UserConcurrentlyService>();
        builder.Services.AddScoped<IProvinceService, ProvinceService>();
        builder.Services.AddScoped<IDistrictService, DistrictService>();
        builder.Services.AddScoped<IWardService, WardService>();
        builder.Services.AddScoped<IStaffService, StaffService>();
        builder.Services.AddScoped<IFolderService, FolderService>();
        builder.Services.AddScoped<IFileService, FileService>();
        builder.Services.AddScoped<ISendCodeService, SendCodeService>();
        builder.Services.AddScoped<ITemplateService, TemplateService>();
        builder.Services.AddScoped<IFileDataService, FileDataService>();
        builder.Services.AddScoped<IFolderRoleService, FolderRoleService>();
        builder.Services.AddScoped<IFieldService, FieldService>();
        builder.Services.AddScoped<ICalendarService, CalendarService>();
        builder.Services.AddScoped<ICalendarFileService, CalendarFileService>();
        builder.Services.AddScoped<ICalendarJoinService, CalendarJoinService>();
        builder.Services.AddScoped<IAssetService, AssetService>();
        builder.Services.AddScoped<IAssetFileService, AssetFileService>();
        builder.Services.AddScoped<IDepartmentService, DepartmentService>();
        builder.Services.AddScoped<IBorrowService, BorrowService>();
        builder.Services.AddScoped<IBorrowAssetService, BorrowAssetService>();
        builder.Services.AddScoped<IBorrowAssetHistoryService, BorrowAssetHistoryService>();
        builder.Services.AddScoped<ISettingService, SettingService>();
        builder.Services.AddScoped<ITaskService, TaskService>();
        builder.Services.AddScoped<ITaskUserService, TaskUserService>();
        builder.Services.AddScoped<ITaskChatService, TaskChatService>();
        builder.Services.AddScoped<ITaskHistoryService, TaskHistoryService>();
        builder.Services.AddScoped<ITaskFileService, TaskFileService>();
        builder.Services.AddScoped<IFileShareService, FileShareService>();
        builder.Services.AddScoped<IAlertService, AlertService>();
        builder.Services.AddScoped<ITaskDepartmentService, TaskDepartmentService>();
        builder.Services.AddScoped<IFileCloudService, FileCloudService>();
        builder.Services.AddScoped<IOnlyOfficeService, OnlyOfficeService>();
        builder.Services.AddScoped<ILogSendEmailService, LogSendEmailService>();

        // ✅ Đăng ký đầy đủ các service bảo trì & SignalR helper & Push Notification
        builder.Services.AddScoped<IPushNotificationService, PushNotificationService>();
        builder.Services.AddScoped<IMaintenanceAllowdUsersService, MaintenanceAllowedUsersService>();
        builder.Services.AddScoped<IMaintenanceSessionsService, MaintenanceSessionsService>();
        builder.Services.AddScoped<ISignalRHelperService, SignalRHelperService>();

        #region Role
        builder.Services.AddScoped<IActionInFunctionsService, ActionInFunctionsService>();
        builder.Services.AddScoped<IActionService, ActionService>();
        builder.Services.AddScoped<IFunctionService, FunctionService>();
        builder.Services.AddScoped<IPermissionService, PermissionService>();
        builder.Services.AddScoped<IRoleService, RoleService>();
        builder.Services.AddScoped<ISettingSendEmailService, SettingSendEmailService>();
        builder.Services.AddScoped<IEmailProvider, EmailProvider>();
        #endregion
        #endregion

        builder.Services.AddScoped<IAuthorizationFilter, AuthorizeTaskAttributeFilter>();

        JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();
        SiteKeyConfig.Configure(builder.Configuration.GetSection("JWT"));
        var key = Encoding.ASCII.GetBytes(SiteKeyConfig.Token);

        builder.Services.AddAuthentication(options =>
        {
            options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer("Bearer", o =>
        {
            o.Authority = apiConfiguration.IdentityServerBaseUrl;
            o.Audience = apiConfiguration.OidcApiName;
            o.RequireHttpsMetadata = apiConfiguration.RequireHttpsMetadata;
            o.MapInboundClaims = false;
            o.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidIssuers = new string[] { SiteKeyConfig.UrlAppMobile },
                ValidateAudience = true,
                ValidAudiences = new string[] { SiteKeyConfig.UrlAppMobile },
                RequireExpirationTime = true,
                ValidateLifetime = true,
                NameClaimType = "sub",
                ClockSkew = TimeSpan.FromSeconds(10)
            };
        });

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

        builder.Services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            options.KnownNetworks.Clear();
            options.KnownProxies.Clear();
        });

        builder.Services.AddHostedService<PubSubListener>();

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger(options => { options.SerializeAsV2 = true; options.RouteTemplate = swaggerOption.JsonRoute; });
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

        app.UseMiddleware<LogRequestMiddleware>(PathConstant.FOLDER_LOG_REQUEST, ConfigConstants.ALIAS_LOG_REQUEST);

        FileExtensionContentTypeProvider fileExtensionContentTypeProvider = new FileExtensionContentTypeProvider();
        fileExtensionContentTypeProvider.Mappings[".glb"] = "model/gltf-binary";

        app.UseStaticFiles(new StaticFileOptions { ContentTypeProvider = fileExtensionContentTypeProvider });
        app.UseRouting();
        app.UseHttpsRedirection();
        app.UseCors("CorsPolicy");
        app.UseSession();
        app.UseMiddleware<JwtMiddleware>();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapHub<GmailHub>("/hub/gmail");
        app.MapControllers();
        app.Run();
    }
}
