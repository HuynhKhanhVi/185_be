namespace AIDI.Core.Configurations
{
    public class SwaggerOptions
    {
        public string JsonRoute { get; set; }
        public string Description { get; set; }
        public string UIEndpoint { get; set; }
        public string Name { get; set; }
        public SwaggerDocInfo Info { get; set; }
    }

    public class UploadOptions
    {
        public string PrivatePath { get; set; }
    }

    public class SwaggerDocInfo
    {
        public string Title { get; set; }
        public string Version { get; set; }
    }
    public class ApiConfiguration
    {
        public string ApiName { get; set; }

        public string ApiVersion { get; set; }

        public string IdentityServerBaseUrl { get; set; }

        public string ApiBaseUrl { get; set; }

        public string OidcSwaggerUIClientId { get; set; }

        public bool RequireHttpsMetadata { get; set; }

        public string OidcApiName { get; set; }

        public string ClaimValue { get; set; }
        public string RoleValue { get; set; }

        public bool CorsAllowAnyOrigin { get; set; }

        public string[] CorsAllowOrigins { get; set; }

        public string AdminApiUlr { get; set; }
    }
}
