// Copyright (c) Brock Allen & Dominick Baier. All rights reserved.
// Licensed under the Apache License, Version 2.0. See LICENSE in the project root for license information.


using IdentityServer4;
using AIDI.IdentityServer4.Data;
using AIDI.IdentityServer4.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.AspNetCore.Http;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using System;
using AIDI.Define;
using AIDI.Model.Config;
using Microsoft.Extensions.Options;
using AIDI.Redis;
using AIDI.Core.Services.Users;
using AIDI.Model.Databases.Users;

namespace AIDI.IdentityServer4
{
    public class Startup
    {
        public IWebHostEnvironment Environment { get; }
        public IConfiguration Configuration { get; }

        public Startup(IWebHostEnvironment environment, IConfiguration configuration)
        {
            Environment = environment;
            Configuration = configuration;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            //services.AddHttpContextAccessor();
            //// Identity services
            //services.TryAddScoped<IUserValidator<ApplicationUser>, UserValidator<ApplicationUser>>();
            //services.TryAddScoped<IPasswordValidator<ApplicationUser>, PasswordValidator<ApplicationUser>>();
            //services.TryAddScoped<IPasswordHasher<ApplicationUser>, PasswordHasher<ApplicationUser>>();
            //services.TryAddScoped<ILookupNormalizer, UpperInvariantLookupNormalizer>();
            //services.TryAddScoped<IRoleValidator<IdentityRole>, RoleValidator<IdentityRole>>();
            //// No interface for the error describer so we can add errors without rev'ing the interface
            //services.TryAddScoped<IdentityErrorDescriber>();
            //services.TryAddScoped<ISecurityStampValidator, SecurityStampValidator<ApplicationUser>>();
            //services.TryAddScoped<ITwoFactorSecurityStampValidator, TwoFactorSecurityStampValidator<ApplicationUser>>();
            // services.TryAddScoped<IUserClaimsPrincipalFactory<User>, UserClaimsPrincipalFactory<User, IdentityRole>>();
            //services.TryAddScoped<UserManager<ApplicationUser>>();
            //services.TryAddScoped<SignInManager<ApplicationUser>>();
            //services.TryAddScoped<RoleManager<IdentityRole>>();
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(Configuration.GetConnectionString("AIDIConnection")));

            services.AddIdentity<User, IdentityRole>(option =>
            {
                option.User.RequireUniqueEmail = false;
                option.Password.RequireDigit = false;
                option.Password.RequireNonAlphanumeric = false;
                option.Password.RequireLowercase = false;
                option.Password.RequiredUniqueChars = 0;
                option.Password.RequireUppercase = false;
                option.Password.RequiredLength = 6;

            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

            services.AddControllersWithViews();

            services.TryAddSingleton<IHttpContextAccessor, HttpContextAccessor>();

            var builder = services.AddIdentityServer(options =>
            {
                options.Events.RaiseErrorEvents = true;
                options.Events.RaiseInformationEvents = true;
                options.Events.RaiseFailureEvents = true;
                options.Events.RaiseSuccessEvents = true;

                // see https://identityserver4.readthedocs.io/en/latest/topics/resources.html
                options.EmitStaticAudienceClaim = true;
            })
                .AddInMemoryIdentityResources(Config.IdentityResources)
                .AddInMemoryApiScopes(Config.ApiScopes)
                .AddInMemoryApiResources(Config.ApiResources)
                .AddInMemoryClients(Config.Clients)//Configuration.GetSection("IdentityServer:Clients")
                .AddAspNetIdentity<User>();
            services.AddLocalApiAuthentication();
            // not recommended for production - you need to store your key material somewhere secure
            builder.AddDeveloperSigningCredential();

            services.AddCors();

            services.AddAuthentication();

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

            #region Login
            //services.AddScoped<IUserClaimsPrincipalFactory<IdentityUser>, AdditionalUserClaimsPrincipalFactory>();

            //services.AddIdentity<User, Role>()
            //   .AddEntityFrameworkStores<AppDbContext>()
            //   .AddDefaultTokenProviders();

            // Configure Identity
            //services.Configure<IdentityOptions>(options =>
            //{
            //    // Password settings
            //    options.Password.RequireDigit = true;
            //    options.Password.RequiredLength = 6;
            //    options.Password.RequireNonAlphanumeric = false;
            //    options.Password.RequireUppercase = false;
            //    options.Password.RequireLowercase = false;

            //    //Lockout setting
            //    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(30);
            //    options.Lockout.MaxFailedAccessAttempts = 10;

            //    // User settings
            //    options.User.RequireUniqueEmail = true;
            //});
            #endregion End Login

            #region Services
            services.AddScoped<IAIDIContext, AIDIContext>();
            services.AddScoped<IUserService, UserService>();
            #endregion

        }

        public void Configure(IApplicationBuilder app)
        {
            if (Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseDatabaseErrorPage();
            }
            if (Environment.IsDevelopment())
            {
                app.UseStaticFiles();
            }

            // global cors policy
            app.UseCors(x => x
                .AllowAnyMethod()
                .AllowAnyHeader()
                .SetIsOriginAllowed(origin => true) // allow any origin
                .AllowCredentials()); // allow credentials

            app.UseRouting();
            app.UseIdentityServer();
            app.UseAuthorization();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapDefaultControllerRoute();
            });
        }
    }
}