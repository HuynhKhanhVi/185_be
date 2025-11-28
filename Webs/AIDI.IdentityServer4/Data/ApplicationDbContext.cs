using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using AIDI.IdentityServer4.Models;
using Microsoft.AspNetCore.Identity;
using AIDI.Model.Databases.Users;

namespace AIDI.IdentityServer4.Data
{
    public class ApplicationDbContext : IdentityDbContext<User, IdentityRole, string>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            #region Identity Config

            builder.Entity<IdentityUserClaim<string>>().ToTable("AppUserClaims").HasKey(x => x.Id);

            builder.Entity<IdentityRoleClaim<string>>().ToTable("AppRoleClaims")
                .HasKey(x => x.Id);

            builder.Entity<IdentityUserLogin<string>>().ToTable("AppUserLogins").HasKey(x => x.UserId);

            builder.Entity<IdentityUserRole<string>>().ToTable("AppUserRoles")
                .HasKey(x => new { x.RoleId, x.UserId });
            //            builder.Entity<IdentityRole<string>>().ToTable("AppRoles")
            //                .HasKey(x => new { x.Id });
            builder.Entity<IdentityUserToken<string>>().ToTable("AppUserTokens")
                .HasKey(x => new { x.UserId });
            //            builder.Entity<IdentityUser<string>>().ToTable("AppUsers");
            //            builder.Entity<IdentityUser>().HasKey(l => l.Id);
            #endregion Identity Config
            base.OnModelCreating(builder);

            builder.Entity<User>().ToTable("Users");
            //builder.Entity<IdentityRole>().ToTable("Roles");
            // Customize the ASP.NET Identity model and override the defaults if needed.
            // For example, you can rename the ASP.NET Identity table names and more.
            // Add your customizations after calling base.OnModelCreating(builder);
        }
    }
}
