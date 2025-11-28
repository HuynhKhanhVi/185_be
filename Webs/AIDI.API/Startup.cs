//using AIDI.Core.Hubs;
//using AIDI.Core.Providers;
//using AIDI.Core.Services.Roles;
//using AIDI.Dapper;
//using AIDI.Dapper.Interfaces;
//using AIDI.Define;
//using AIDI.Model.Config;
//using AIDI.Redis;
//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.AspNetCore.Builder;
//using Microsoft.AspNetCore.Hosting;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.ResponseCompression;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Configuration;
//using Microsoft.Extensions.DependencyInjection;
//using Microsoft.Extensions.Hosting;
//using Microsoft.Extensions.Options;
//using Microsoft.IdentityModel.Tokens;
//using Microsoft.OpenApi.Models;
//using Quartz;
//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;
//using System.Reflection;
//using System.Text;
//using Unity;
//using AIDI.Core.PushNotifications;
//using AIDI.Core.Configurations;
//using AIDI.Core.Sockets;
//using AIDI.Core.Services.Users;
//using AIDI.Core.Logs.LogLogins;
//using AIDI.Core.Caches;
//using AIDI.Core.Utils;
//using Microsoft.AspNetCore.CookiePolicy;
//using AIDI.Core.Languages;
//using AIDI.Core.Logs.LogActions;
//using AIDI.Core.Services.UserConcurrentlies;
//using AIDI.Core.Services.Permissions;
//using AIDI.Core.Services.Provinces;
//using AIDI.Core.Services.Staffs;
//using AIDI.Core.Services.Folders;
//using AIDI.Core.Services.Fields;
//using AIDI.Core.Services.Calendars;
//using AIDI.Core.Services.CalendarFiles;
//using AIDI.Core.Services.CalendarJoins;
//using AIDI.Core.Services.Assets;
//using AIDI.Core.Services.Departments;
//using AIDI.Core.Services.TaskUserService;
//using AIDI.Core.Services.TaskFiles;

//namespace AIDI.API
//{
//    public class Startup
//    {
//        public Startup(IConfiguration configuration)
//        {
//            Configuration = configuration;
//        }

//        public IConfiguration Configuration { get; }

//        // This method gets called by the runtime. Use this method to add services to the container.
//        public void ConfigureServices(IServiceCollection services)
//        {
//            //services.Configure<IISServerOptions>(p =>
//            //{
//            //    p.MaxRequestBodySize = int.MaxValue;
//            //});

//            //services.Configure<KestrelServerOptions>(p =>
//            //{
//            //    p.Limits.MaxRequestBufferSize = int.MaxValue;
//            //});

//            //services.Configure<FormOptions>(p =>
//            //{
//            //    p.ValueLengthLimit = int.MaxValue;
//            //    p.MultipartBodyLengthLimit = int.MaxValue;
//            //    p.MemoryBufferThreshold = int.MaxValue;
//            //    p.MultipartHeadersLengthLimit = int.MaxValue;
//            //});

//            services.AddOptions();

//            services.Configure<CookiePolicyOptions>(options =>
//            {
//                // This lambda determines whether user consent for non-essential cookies is needed for a given request.
//                options.CheckConsentNeeded = context => true;

//                options.MinimumSameSitePolicy = SameSiteMode.None;
//            });

//            services.AddAntiforgery((options) =>
//            {
//                options.Cookie.Name = "antiforgerytoken";
//                options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
//                options.HeaderName = "x-antiforgery-token";
//            });

//            services.AddMvc();

//            services.AddDistributedMemoryCache();

//            services.AddSignalR(option =>
//            {
//                option.EnableDetailedErrors = true;
//            });


//            services.AddControllersWithViews();

//            services.AddSession(options =>
//            {
//                options.IdleTimeout = TimeSpan.FromMinutes(60); // We set Time here 

//                options.Cookie.HttpOnly = true;

//                options.Cookie.IsEssential = true;
//            });

//            services.AddHttpContextAccessor();

//            // services.TryAddSingleton<IHttpContextAccessor, HttpContextAccessor>();

//            #region AppSettings
//            services.Configure<AppSettings>(Configuration.GetSection("AppSettings"));

//            services.AddSingleton<IAppSettings>(sp => sp.GetRequiredService<IOptions<AppSettings>>().Value);

//            ConnectionConstants.CORE_CONNECTION_STRING = Configuration.GetConnectionString("CoreConnection");
//            ConnectionConstants.CORE_CONNECTION2_STRING = Configuration.GetConnectionString("CoreConnection2");
//            SSHServerDatabaseConfig.Configure(Configuration.GetSection("SSHServerDatabases"));
//            DatabaseConfig.Configure(Configuration.GetSection("Databases"));

//            ConfigRedis.Configure(Configuration.GetSection("AppSettings"));
//            SocketCoreConfig.Configure(Configuration.GetSection("SocketCore"));

//            LanguageService.ConfigureFile(Configuration.GetSection("AppSettings"));

//            // MySQL
//            // services.AddTransient<Core2Context>(_ => new Core2Context(ConnectionConstants.CoreConnection2String));

//            services.AddScoped<ICore2Context, Core2Context>();

//            services.AddScoped<ISocketExample, SocketExample>();

//            // FTP
//            services.Configure<Ftp>(Configuration.GetSection("Ftp"));

//            services.AddSingleton<IFtp>(sp => sp.GetRequiredService<IOptions<Ftp>>().Value);
//            #endregion

//            #region Services
//            services.AddScoped<IAIDIContext, AIDIContext>();

//            services.AddScoped<ICacheService, CacheService>();

//            services.AddScoped<IUserService, UserService>();

//            services.AddScoped<ILogLoginService, LogLoginService>();

//            services.AddScoped<IPushNotificationService, PushNotificationService>();

//            services.AddScoped<ILogActionService, LogActionService>();

//            services.AddScoped<IUserConcurrentlyService, UserConcurrentlyService>();

//            LanguageService.ConfigureDB(Configuration.GetSection("AppSettings"));

//            services.AddScoped<IProvinceService, ProvinceService>();

//            services.AddScoped<IDistrictService, DistrictService>();

//            services.AddScoped<IWardService, WardService>();

//            services.AddScoped<IStaffService, StaffService>();

//            services.AddScoped<IFolderService, FolderService>();

//            services.AddScoped<IFileService, FileService>();

//            services.AddScoped<ISendCodeService, SendCodeService>();

//            services.AddScoped<ITemplateService, TemplateService>();

//            services.AddScoped<IFileDataService, FileDataService>();

//            services.AddScoped<IFolderRoleService, FolderRoleService>();

//            services.AddScoped<IFieldService, FieldService>();

//            services.AddScoped<ICalendarService, CalendarService>();

//            services.AddScoped<ICalendarFileService, CalendarFileService>();

//            services.AddScoped<ICalendarJoinService, CalendarJoinService>();

//            services.AddScoped<IAssetService, AssetService>();

//            services.AddScoped<IAssetFileService, AssetFileService>();

//            services.AddScoped<IDepartmentService, DepartmentService>();

//            services.AddScoped<IBorrowService, BorrowService>();

//            services.AddScoped<IBorrowAssetService, BorrowAssetService>();

//            services.AddScoped<IBorrowAssetHistoryService, BorrowAssetHistoryService>();

//            services.AddScoped<ISettingService, SettingService>();

//            services.AddScoped<ITaskService, TaskService>();

//            services.AddScoped<ITaskUserService, TaskUserService>();

//            services.AddScoped<ITaskChatService, TaskChatService>();

//            services.AddScoped<ITaskHistoryService, TaskDepartmentService>();

//            services.AddScoped<ITaskFileService, TaskFileService>();

//            services.AddScoped<IFileShareService, FileShareService>();

//            services.AddScoped<IAlertService, AlertService>();

//            #region Role
//            services.AddScoped<IActionInFunctionsService, ActionInFunctionsService>();

//            services.AddScoped<IActionService, ActionService>();

//            services.AddScoped<IFunctionService, FunctionService>();

//            services.AddScoped<IPermissionService, PermissionService>();

//            services.AddScoped<IRoleService, RoleService>();
//            #endregion
//            #endregion

//            #region Providers
//            services.AddScoped<IFileProvider, FileProvider>();
//            services.AddScoped<IEmailProvider, EmailProvider>();
//            services.AddScoped<ISMSProvider, SMSProvider>();
//            services.AddScoped<IDDoSProvider, DDoSProvider>();
//            services.AddScoped<ITwilioProvider, TwilioProvider>();
//            #endregion

//            #region Utils
//            services.AddScoped<IUrlUtil, UrlUtil>();
//            #endregion

//            services.AddResponseCompression(opts =>
//            {
//                opts.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(
//                    new[] { "application/octet-stream" });
//            });

//            services.AddCors(o => o.AddPolicy("CoreCorsPolicy", builder =>
//            {
//                builder
//                    //.WithOrigins(Configuration["AllowedOrigins"])
//                    .AllowAnyOrigin()
//                    .AllowAnyMethod()
//                    .AllowAnyHeader()
//                .WithExposedHeaders("Content-Disposition"); //
//                //.AllowCredentials();
//            }));

//            #region Configure jwt authentication
//            SiteKeyConfig.Configure(Configuration.GetSection("JWT"));
//            var key = Encoding.ASCII.GetBytes(SiteKeyConfig.Token);

//            // services.addi<IdentityUser>();
//            services.AddAuthentication(x =>
//            {
//                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;

//                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;

//                // x.RequireAuthenticatedSignIn = true;
//            })
//            .AddJwtBearer(token =>
//            {
//                token.RequireHttpsMetadata = false;

//                token.SaveToken = true;

//                token.TokenValidationParameters = new TokenValidationParameters
//                {
//                    ValidateIssuerSigningKey = true,
//                    //Same Secret key will be used while creating the token
//                    IssuerSigningKey = new SymmetricSecurityKey(key),
//                    ValidateIssuer = true,
//                    //Usually, this is your application base URL
//                    ValidIssuers = new string[] { SiteKeyConfig.UrlAppMobile },
//                    ValidateAudience = true,
//                    //Here, we are creating and using JWT within the same application.
//                    //In this case, base URL is fine.
//                    //If the JWT is created using a web service, then this would be the consumer URL.
//                    ValidAudiences = new string[] { SiteKeyConfig.UrlAppMobile },
//                    RequireExpirationTime = true,
//                    ValidateLifetime = true,
//                    ClockSkew = TimeSpan.Zero
//                };
//            });
//            #endregion

//            services.AddSwaggerGen(s =>
//            {
//                s.SwaggerDoc("v1", new OpenApiInfo { Title = "API: Core", Version = "v1" });

//                // Set the comments path for the Swagger JSON and UI.
//                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";

//                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

//                s.IncludeXmlComments(xmlPath);
//                //s.OperationFilter<FileUploadOperation>();

//                s.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
//                {
//                    In = ParameterLocation.Header,
//                    Description = "Please insert JWT with Bearer into field",
//                    Name = "Authorization",
//                    Type = SecuritySchemeType.ApiKey,
//                    Scheme = "Bearer"
//                });

//                s.AddSecurityRequirement(new OpenApiSecurityRequirement()
//                {
//                    {
//                        new OpenApiSecurityScheme
//                        {

//                        Reference = new OpenApiReference
//                            {
//                            Type = ReferenceType.SecurityScheme,
//                            Id = "Bearer"
//                            },
//                            Scheme = "oauth2",
//                            Name = "Bearer",
//                            In = ParameterLocation.Header,

//                        },
//                        new List<string>()
//                    }
//                });
//            });

//            #region Worker
//            // services.AddScoped<ExampleJob>();

//            services.AddQuartz(quartz =>
//            {
//                quartz.UseMicrosoftDependencyInjectionScopedJobFactory();

//                // quartz.AddJobAndTrigger<ExampleJob>(Configuration);
//            });

//            services.AddQuartzHostedService(quartz => quartz.WaitForJobsToComplete = true);
//            #endregion End Worker
//        }

//        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
//        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
//        {
//            app.UseResponseCompression();

//            if (env.IsDevelopment())
//            {
//                app.UseDeveloperExceptionPage();

//                app.UseMigrationsEndPoint();
//            }
//            else
//            {
//                app.UseExceptionHandler("/Home/Error");
//                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.

//                app.UseHsts();
//            }

//            app.UseSwagger(c =>
//            {
//                c.PreSerializeFilters.Add((document, request) =>
//                {
//                    var paths = document.Paths.ToDictionary(item => item.Key.ToLowerInvariant(), item => item.Value);

//                    document.Paths.Clear();

//                    foreach (var pathItem in paths)
//                    {
//                        document.Paths.Add(pathItem.Key, pathItem.Value);
//                    }
//                });
//            });

//            //Enable the Swagger UI middleware and the Swagger generator
//            app.UseSwaggerUI(s =>
//            {
//                s.SwaggerEndpoint("/swagger/v1/swagger.json", "Project API v1.0.0");

//                s.InjectStylesheet("/swagger-ui/custom.css");
//            });

//            //app.UseHttpsRedirection();

//            app.UseStaticFiles();

//            app.UseRouting();

//            app.UseCookiePolicy(new CookiePolicyOptions
//            {
//                HttpOnly = HttpOnlyPolicy.None,
//                MinimumSameSitePolicy = SameSiteMode.None,
//                Secure = CookieSecurePolicy.Always
//            });

//            app.UseCors("CoreCorsPolicy");

//            app.UseSession();

//            // app.UseMiddleware<JwtMiddleWare>();

//            app.Use(async (context, next) =>
//            {
//                // var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
//                // var JWToken = context.Session.GetString("JWToken");
//                var authoriztion = context.Request.Headers["Authorization"].FirstOrDefault();

//                if (authoriztion != null)
//                {
//                    bool bearer = (bool)(authoriztion.StartsWith("Bearer"));

//                    if (!bearer)
//                    {
//                        var token = authoriztion.Split(" ").Last();

//                        context.Request.Headers.Remove("Authorization");

//                        context.Request.Headers.Add("Authorization", "Bearer " + token);
//                    }
//                }

//                await next();
//            });

//            app.UseAuthentication();

//            app.UseAuthorization();

//            app.UseEndpoints(endpoints =>
//            {
//                endpoints.MapHub<ExampleHub>("/ExampleHub");

//                endpoints.MapControllerRoute(
//                    name: "default",
//                    pattern: "{controller=Home}/{action=Index}/{id?}");
//            });
//        }
//    }
//}
