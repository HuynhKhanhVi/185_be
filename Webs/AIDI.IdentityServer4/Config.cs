// Copyright (c) Brock Allen & Dominick Baier. All rights reserved.
// Licensed under the Apache License, Version 2.0. See LICENSE in the project root for license information.


using IdentityServer4;
using IdentityServer4.Models;
using System.Collections.Generic;

namespace AIDI.IdentityServer4
{
    public static class Config
    {
        public static IEnumerable<IdentityResource> IdentityResources =>
                   new IdentityResource[]
                   {
                        new IdentityResources.OpenId(),
                        new IdentityResources.Profile(),
                   };

        public static IEnumerable<ApiScope> ApiScopes =>
            new ApiScope[]
            {
                new ApiScope("mobile"),
                new ApiScope("web"),
                new ApiScope(IdentityServerConstants.LocalApi.ScopeName),
            };
        public static IEnumerable<ApiResource> ApiResources =>
         new[]
         {
                new ApiResource("web", "API #1") {Scopes = {"web"}},
                 // local API
                new ApiResource(IdentityServerConstants.LocalApi.ScopeName)
         };

        public static IEnumerable<Client> Clients =>
            new Client[]
            {
                // m2m client credentials flow client
                new Client
                {
                    ClientId = "m2m.client",
                    ClientName = "ClientCredentials",

                    AllowedGrantTypes = GrantTypes.ClientCredentials,
                    ClientSecrets = { new Secret("555536EF-F270-4058-80CA-5C89C192F69A".Sha256()) },

                    AllowedScopes = { "mobile" }
                },

                // interactive client using code flow + pkce
                new Client
                {
                    ClientId = "cms",
                    ClientSecrets = { new Secret("50C1A7E1-0C79-4A89-A3D6-B37998FB86B0".Sha256()) },

                    AllowedGrantTypes = GrantTypes.Code,//code
                    RequireConsent=false,
                    RequirePkce=true,
                    RequireClientSecret=false,
                    AllowAccessTokensViaBrowser=true,

                    RedirectUris = {"https://localhost:5501/swagger/oauth2-redirect.html"},
                    AllowedCorsOrigins = {"https://localhost:5501", "http://localhost:5000"},
                    //AllowOfflineAccess = true,
                    AllowedScopes = { "web" }
                },

                 //Block 3: SPA client using Code flow
                new Client
                {
                    ClientId = "spaclient",
                    ClientName = "SPAClient",
                    ClientUri = "https://localhost:5000",
                    RequireConsent = false,
                    AllowedGrantTypes = GrantTypes.Code,
                    RequirePkce = true,
                    RequireClientSecret = false,
                    AllowAccessTokensViaBrowser = true,

                    RedirectUris =
                    {
                        "http://localhost:5000/index.html",
                        "http://localhost:5000/callback.html"
                    },

                    PostLogoutRedirectUris = { "http://localhost:5000/index.html" },
                    AllowedCorsOrigins = { "http://localhost:5000" },

                    AllowedScopes = {  "web", IdentityServerConstants.LocalApi.ScopeName }
                },

                // resource owner password grant client
                new Client
                {
                    ClientId = "swager.aidi",
                    AllowedGrantTypes = GrantTypes.Code,

                    ClientSecrets =
                    {
                        new Secret("secret".Sha256())
                    },
                    AllowedScopes = { IdentityServerConstants.LocalApi.ScopeName }// "mobile",
                },

                // resource owner password grant client for admin
                new Client
                {
                    ClientId = "swager.aidi.admin",
                    AllowedGrantTypes = GrantTypes.ResourceOwnerPassword,
                    //RequirePkce=true,
                    //RequireClientSecret=false,
                    ClientSecrets =
                    {
                        new Secret("secret-admin-aidi".Sha256())
                    },
                    RedirectUris = {"http://localhost:5000", "http://192.168.1.8:5001"},
                    AllowedCorsOrigins = {"http://localhost:5000", "http://192.168.1.8:5001"},
                    AllowedScopes = { "web", IdentityServerConstants.LocalApi.ScopeName }
                }
            };
    }
}