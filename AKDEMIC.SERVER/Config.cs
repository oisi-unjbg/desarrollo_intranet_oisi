using AKDEMIC.SERVER.Helpers;
using DocumentFormat.OpenXml.Drawing;
using IdentityModel;
using IdentityServer4;
using IdentityServer4.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.SERVER
{
    public class Config
    {
        public static List<IdentityResource> GetIdentityResources =>
            new List<IdentityResource>
            {
                new IdentityResources.OpenId(),
                new IdentityResources.Profile(),
                new IdentityResource
                {
                    Name = "roles",
                    DisplayName = "Roles",
                    UserClaims = { JwtClaimTypes.Role }
                }
            };

        public static IEnumerable<ApiScope> ApiScopes =>
           new List<ApiScope>
           {
                new ApiScope("api1", "My API")
           };

        public static IEnumerable<Client> Clients(bool isDevelopmnent = false) =>
            new List<Client>
            {
                new Client
                {
                    ClientId = "enrollment",
                    ClientName = "MATRÍCULA",
                    ClientSecrets = { new Secret("secret".Sha256()) },
                    ClientUri = CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Enrollment, isDevelopmnent),

                    AllowedGrantTypes = GrantTypes.Code,
                    
                    // where to redirect to after login
                    RedirectUris = {
                        //"http://localhost:63829/signin-oidc",
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Enrollment, isDevelopmnent), "signin-oidc")
                    },

                    // where to redirect to after logout
                    PostLogoutRedirectUris = {
                        //"http://localhost:63829/signout-callback-oidc"
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Enrollment, isDevelopmnent), "signout-callback-oidc")
                    },

                    AllowedScopes = new List<string>
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        "roles"
                    },
                    FrontChannelLogoutUri = Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Enrollment, isDevelopmnent), "fc-logout"),

                    AlwaysIncludeUserClaimsInIdToken = true,
                    RequireConsent = false
                },

                new Client
                {
                    ClientId = "intranet",
                    ClientName = "INTRANET",
                    ClientSecrets = { new Secret("secret".Sha256()) },
                    ClientUri = CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Intranet, isDevelopmnent),

                    AllowedGrantTypes = GrantTypes.Code,
                    
                    // where to redirect to after login
                    RedirectUris = {
                        //"http://localhost:50974/signin-oidc"
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Intranet, isDevelopmnent), "signin-oidc")
                    },

                    // where to redirect to after logout
                    PostLogoutRedirectUris = {
                        //"http://localhost:50974/signout-callback-oidc",
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Intranet, isDevelopmnent), "signout-callback-oidc")
                    },

                    AllowedScopes = new List<string>
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        "roles"
                    },
                    FrontChannelLogoutUri = Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Intranet, isDevelopmnent), "fc-logout"),
                    AlwaysIncludeUserClaimsInIdToken = true,
                    RequireConsent = false
                },


                new Client
                {
                    ClientId = "teachingmanagement",
                    ClientName = "GESTIÓN DOCENTE",
                    ClientSecrets = { new Secret("secret".Sha256()) },
                    ClientUri = CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.TeachingManagement, isDevelopmnent),

                    AllowedGrantTypes = GrantTypes.Code,
                    
                    // where to redirect to after login
                    RedirectUris = {
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.TeachingManagement, isDevelopmnent) , "signin-oidc")
                    },

                    // where to redirect to after logout
                    PostLogoutRedirectUris = {
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.TeachingManagement, isDevelopmnent), "signout-callback-oidc")
                    },

                    AllowedScopes = new List<string>
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        "roles"
                    },
                    FrontChannelLogoutUri = Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.TeachingManagement, isDevelopmnent), "fc-logout"),
                    AlwaysIncludeUserClaimsInIdToken = true,
                    RequireConsent = false
                },

                new Client
                {
                    ClientId = "economicmanagement",
                    ClientName = "GESTIÓN ECONÓMICA Y FINANCIERA",
                    ClientSecrets = { new Secret("secret".Sha256()) },
                    ClientUri = CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.EconomicManagement, isDevelopmnent),

                    AllowedGrantTypes = GrantTypes.Code,
                    
                    // where to redirect to after login
                    RedirectUris = {
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.EconomicManagement, isDevelopmnent) , "signin-oidc")
                    },

                    // where to redirect to after logout
                    PostLogoutRedirectUris = {
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.EconomicManagement, isDevelopmnent), "signout-callback-oidc")
                    },

                    AllowedScopes = new List<string>
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        "roles"
                    },
                    FrontChannelLogoutUri = Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.EconomicManagement, isDevelopmnent), "fc-logout"),
                    AlwaysIncludeUserClaimsInIdToken = true,
                    RequireConsent = false
                },

                new Client
                {
                    ClientId = "laurassia",
                    ClientName = "AULA VIRTUAL",
                    ClientSecrets = { new Secret("secret".Sha256()) },
                    //ClientUri = "https://localhost:44375/",
                    //ClientUri = "https://sigau-aula.akdemic.com/",
                    ClientUri = CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Laurassia, isDevelopmnent),

                    AllowedGrantTypes = GrantTypes.Code,
                    
                    // where to redirect to after login
                    RedirectUris = {
                        //"https://localhost:44375/signin-oidc"
                        //"https://sigau-aula.akdemic.com/signin-oidc"
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Laurassia, isDevelopmnent), "signin-oidc")
                    },



                    // where to redirect to after logout
                    PostLogoutRedirectUris = {
                        //"https://sigau-aula.akdemic.com/signout-callback-oidc"
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Laurassia, isDevelopmnent), "signout-callback-oidc")
                    },

                    AllowedScopes = new List<string>
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        "roles"
                    },
                    //FrontChannelLogoutUri = "https://sigau-aula.akdemic.com/fc-logout",
                    FrontChannelLogoutUri = Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Laurassia, isDevelopmnent), "fc-logout"),
                    AlwaysIncludeUserClaimsInIdToken = true,
                    RequireConsent = false
                },

                new Client
                {
                    ClientId = "investigation",
                    ClientName = "SISTEMA DE INVESTIGACÍÓN FORMATIVA",
                    ClientSecrets = { new Secret("secret".Sha256()) },
                    //ClientUri = "https://localhost:44375/",
                    ClientUri = CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Investigation, isDevelopmnent),

                    AllowedGrantTypes = GrantTypes.Code,
                    
                    // where to redirect to after login
                    RedirectUris = {
                        //"https://localhost:44375/signin-oidc"
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Investigation, isDevelopmnent), "signin-oidc")
                    },



                    // where to redirect to after logout
                    PostLogoutRedirectUris = {
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Investigation, isDevelopmnent), "signout-callback-oidc")
                    },

                    AllowedScopes = new List<string>
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        "roles"
                    },
                    FrontChannelLogoutUri = Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Investigation, isDevelopmnent), "fc-logout"),
                    AlwaysIncludeUserClaimsInIdToken = true,
                    RequireConsent = false
                },

                new Client
                {
                    ClientId = "tutoring",
                    ClientName = "GESTIÓN DE TUTORÍAS",
                    ClientSecrets = { new Secret("secret".Sha256()) },
                    ClientUri = CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Tutoring, isDevelopmnent),

                    AllowedGrantTypes = GrantTypes.Code,
                    
                    // where to redirect to after login
                    RedirectUris = {
                        //"http://localhost:50975/signin-oidc"
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Tutoring, isDevelopmnent), "signin-oidc")
                    },

                    // where to redirect to after logout
                    PostLogoutRedirectUris = {
                        //"http://localhost:50975/signout-callback-oidc",
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Tutoring, isDevelopmnent), "signout-callback-oidc")
                    },

                    AllowedScopes = new List<string>
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        "roles"
                    },
                    FrontChannelLogoutUri = Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Tutoring, isDevelopmnent), "fc-logout"),
                    AlwaysIncludeUserClaimsInIdToken = true,
                    RequireConsent = false
                },

                new Client
                {
                    ClientId = "jobexchange",
                    ClientName = "SISTEMA DE INSERCIÓN LABORAL",
                    ClientSecrets = { new Secret("secret".Sha256()) },
                    ClientUri = CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.JobExchange, isDevelopmnent),

                    AllowedGrantTypes = GrantTypes.Code,
                    
                    // where to redirect to after login
                    RedirectUris = {
                        //"http://localhost:50975/signin-oidc"
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.JobExchange, isDevelopmnent), "signin-oidc")
                    },

                    // where to redirect to after logout
                    PostLogoutRedirectUris = {
                        //"http://localhost:50975/signout-callback-oidc",
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.JobExchange, isDevelopmnent), "signout-callback-oidc")
                    },

                    AllowedScopes = new List<string>
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        "roles"
                    },
                    FrontChannelLogoutUri = Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.JobExchange, isDevelopmnent), "fc-logout"),
                    AlwaysIncludeUserClaimsInIdToken = true,
                    RequireConsent = false
                },

                new Client
                {
                    ClientId = "admission",
                    ClientName = "SISTEMA DE ADMISIÓN",
                    ClientSecrets = { new Secret("secret".Sha256()) },
                    ClientUri = CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Admission, isDevelopmnent),

                    AllowedGrantTypes = GrantTypes.Code,
                    
                    // where to redirect to after login
                    RedirectUris = {
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Admission, isDevelopmnent), "signin-oidc")
                    },

                    // where to redirect to after logout
                    PostLogoutRedirectUris = {
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Admission, isDevelopmnent), "signout-callback-oidc")
                    },

                    AllowedScopes = new List<string>
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        "roles"
                    },
                    FrontChannelLogoutUri = Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Admission, isDevelopmnent), "fc-logout"),
                    AlwaysIncludeUserClaimsInIdToken = true,
                    RequireConsent = false
                },

                new Client
                {
                    ClientId = "documentaryprocedure",
                    ClientName = "SISTEMA DE TRÁMITE DOCUMENTARIO",
                    ClientSecrets = { new Secret("secret".Sha256()) },
                    ClientUri = CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.DocumentaryProcedure, isDevelopmnent),

                    AllowedGrantTypes = GrantTypes.Code,
                    
                    // where to redirect to after login
                    RedirectUris = {
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.DocumentaryProcedure, isDevelopmnent), "signin-oidc")
                    },

                    // where to redirect to after logout
                    PostLogoutRedirectUris = {
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.DocumentaryProcedure, isDevelopmnent), "signout-callback-oidc")
                    },

                    AllowedScopes = new List<string>
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        "roles"
                    },
                    FrontChannelLogoutUri = Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.DocumentaryProcedure, isDevelopmnent), "fc-logout"),
                    AlwaysIncludeUserClaimsInIdToken = true,
                    RequireConsent = false
                },

                new Client
                {
                    ClientId = "administration",
                    ClientName = "ADMINISTRACIÓN",
                    ClientSecrets = { new Secret("secret".Sha256()) },
                    ClientUri = CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Administration, isDevelopmnent),

                    AllowedGrantTypes = GrantTypes.Code,
                    
                    // where to redirect to after login
                    RedirectUris = {
                        //"http://localhost:50974/signin-oidc"
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Administration, isDevelopmnent), "signin-oidc")
                    },

                    // where to redirect to after logout
                    PostLogoutRedirectUris = {
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Administration, isDevelopmnent), "signout-callback-oidc")
                    },

                    AllowedScopes = new List<string>
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        "roles"
                    },
                    FrontChannelLogoutUri = Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Administration, isDevelopmnent), "fc-logout"),
                    AlwaysIncludeUserClaimsInIdToken = true,
                    RequireConsent = false
                },

                new Client
                {
                    ClientId = "degree",
                    ClientName = "GRADOS y TÍTULOS",
                    ClientSecrets = { new Secret("secret".Sha256()) },
                    ClientUri = CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Degree, isDevelopmnent),

                    AllowedGrantTypes = GrantTypes.Code,
                    
                    // where to redirect to after login
                    RedirectUris = {
                        //"http://localhost:5000/signin-oidc"
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Degree, isDevelopmnent), "signin-oidc")
                    },

                    // where to redirect to after logout
                    PostLogoutRedirectUris = {
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Degree, isDevelopmnent), "signout-callback-oidc")
                    },

                    AllowedScopes = new List<string>
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        "roles"
                    },
                    FrontChannelLogoutUri = Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Degree, isDevelopmnent), "fc-logout"),
                    AlwaysIncludeUserClaimsInIdToken = true,
                    RequireConsent = false
                },

                 new Client
                {
                    ClientId = "escalafon",
                    ClientName = "ESCALAFÓN",
                    ClientSecrets = { new Secret("secret".Sha256()) },
                    ClientUri = CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Escalafon, isDevelopmnent),

                    AllowedGrantTypes = GrantTypes.Code,
                    
                    // where to redirect to after login
                    RedirectUris = {
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Escalafon, isDevelopmnent), "signin-oidc")
                    },

                    // where to redirect to after logout
                    PostLogoutRedirectUris = {
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Escalafon, isDevelopmnent), "signout-callback-oidc")
                    },

                    AllowedScopes = new List<string>
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        "roles"
                    },
                    FrontChannelLogoutUri = Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Escalafon, isDevelopmnent), "fc-logout"),
                    AlwaysIncludeUserClaimsInIdToken = true,
                    RequireConsent = false
                },

                new Client
                {
                    ClientId = "institutionalwelfare",
                    ClientName = "BIENESTAR INSTITUCIONAL",
                    ClientSecrets = { new Secret("secret".Sha256()) },
                    ClientUri = CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.InstitutionalWelfare, isDevelopmnent),

                    AllowedGrantTypes = GrantTypes.Code,
                    
                    // where to redirect to after login
                    RedirectUris = {
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.InstitutionalWelfare, isDevelopmnent), "signin-oidc")
                    },

                    // where to redirect to after logout
                    PostLogoutRedirectUris = {
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.InstitutionalWelfare, isDevelopmnent), "signout-callback-oidc")
                    },

                    AllowedScopes = new List<string>
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        "roles"
                    },
                    FrontChannelLogoutUri = Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.InstitutionalWelfare, isDevelopmnent), "fc-logout"),
                    AlwaysIncludeUserClaimsInIdToken = true,
                    RequireConsent = false
                },
                new Client
                {
                    ClientId = "interestgroup",
                    ClientName = "GRUPOS DE INTERÉS",
                    ClientSecrets = { new Secret("secret".Sha256()) },
                    ClientUri = CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.InterestGroup, isDevelopmnent),

                    AllowedGrantTypes = GrantTypes.Code,
                    
                    // where to redirect to after login
                    RedirectUris = {
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.InterestGroup, isDevelopmnent), "signin-oidc")
                    },

                    // where to redirect to after logout
                    PostLogoutRedirectUris = {
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.InterestGroup, isDevelopmnent), "signout-callback-oidc")
                    },

                    AllowedScopes = new List<string>
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        "roles"
                    },
                    FrontChannelLogoutUri = Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.InterestGroup, isDevelopmnent), "fc-logout"),
                    AlwaysIncludeUserClaimsInIdToken = true,
                    RequireConsent = false
                },

                 new Client
                {
                    ClientId = "transparencyportal",
                    ClientName = "PORTAL DE TRANSPARENCIA",
                    ClientSecrets = { new Secret("secret".Sha256()) },
                    ClientUri = CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.TransparencyPortal, isDevelopmnent),

                    AllowedGrantTypes = GrantTypes.Code,
                    
                    // where to redirect to after login
                    RedirectUris = {
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.TransparencyPortal, isDevelopmnent), "signin-oidc")
                    },

                    // where to redirect to after logout
                    PostLogoutRedirectUris = {
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.TransparencyPortal, isDevelopmnent), "signout-callback-oidc")
                    },

                    AllowedScopes = new List<string>
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        "roles"
                    },
                    FrontChannelLogoutUri = Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.TransparencyPortal, isDevelopmnent), "fc-logout"),
                    AlwaysIncludeUserClaimsInIdToken = true,
                    RequireConsent = false
                },

                new Client
                {
                    ClientId = "sisco",
                    ClientName = "SISTEMAS DE INFORMACIÓN",
                    ClientSecrets = { new Secret("secret".Sha256()) },
                    ClientUri = CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Sisco, isDevelopmnent),

                    AllowedGrantTypes = GrantTypes.Code,
                    
                    // where to redirect to after login
                    RedirectUris = {
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Sisco, isDevelopmnent), "signin-oidc")
                    },

                    // where to redirect to after logout
                    PostLogoutRedirectUris = {
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Sisco, isDevelopmnent), "signout-callback-oidc")
                    },

                    AllowedScopes = new List<string>
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        "roles"
                    },
                    FrontChannelLogoutUri = Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Sisco, isDevelopmnent), "fc-logout"),
                    AlwaysIncludeUserClaimsInIdToken = true,
                    RequireConsent = false
                },

                 new Client
                {
                    ClientId = "indicators",
                    ClientName = "GESTIÓN DE INDICADORES",
                    ClientSecrets = { new Secret("secret".Sha256()) },
                    ClientUri = CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Indicators, isDevelopmnent),

                    AllowedGrantTypes = GrantTypes.Code,
                    
                    // where to redirect to after login
                    RedirectUris = {
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Indicators, isDevelopmnent), "signin-oidc")
                    },

                    // where to redirect to after logout
                    PostLogoutRedirectUris = {
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Indicators, isDevelopmnent), "signout-callback-oidc")
                    },

                    AllowedScopes = new List<string>
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        "roles"
                    },
                    FrontChannelLogoutUri = Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Indicators, isDevelopmnent), "fc-logout"),
                    AlwaysIncludeUserClaimsInIdToken = true,
                    RequireConsent = false
                },

                 new Client
                {
                    ClientId = "evaluation",
                    ClientName = "RESPONSABILIDAD SOCIAL UNIVERSITARIA",
                    ClientSecrets = { new Secret("secret".Sha256()) },
                    ClientUri = CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Evaluation, isDevelopmnent),

                    AllowedGrantTypes = GrantTypes.Code,
                    
                    // where to redirect to after login
                    RedirectUris = {
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Evaluation, isDevelopmnent), "signin-oidc")
                    },

                    // where to redirect to after logout
                    PostLogoutRedirectUris = {
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Evaluation, isDevelopmnent), "signout-callback-oidc")
                    },

                    AllowedScopes = new List<string>
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        "roles"
                    },
                    FrontChannelLogoutUri = Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Evaluation, isDevelopmnent), "fc-logout"),
                    AlwaysIncludeUserClaimsInIdToken = true,
                    RequireConsent = false
                },

                 new Client
                {
                    ClientId = "continuingeducation",
                    ClientName = "EDUCACIÓN CONTINUA",
                    ClientSecrets = { new Secret("secret".Sha256()) },
                    ClientUri = CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.ContinuousTraining, isDevelopmnent),

                    AllowedGrantTypes = GrantTypes.Code,
                    
                    // where to redirect to after login
                    RedirectUris = {
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.ContinuousTraining, isDevelopmnent), "signin-oidc")
                    },

                    // where to redirect to after logout
                    PostLogoutRedirectUris = {
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.ContinuousTraining, isDevelopmnent), "signout-callback-oidc")
                    },

                    AllowedScopes = new List<string>
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        "roles"
                    },
                    FrontChannelLogoutUri = Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.ContinuousTraining, isDevelopmnent), "fc-logout"),
                    AlwaysIncludeUserClaimsInIdToken = true,
                    RequireConsent = false
                },

                new Client
                {
                    ClientId = "academicexchange",
                    ClientName = "GESTIÓN DE COOPERACIÓN INTERNACIONAL E INTERCAMBIO ACADÉMICO",
                    ClientSecrets = { new Secret("secret".Sha256()) },
                    ClientUri = CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.AcademicExchange, isDevelopmnent),

                    AllowedGrantTypes = GrantTypes.Code,
                    
                    // where to redirect to after login
                    RedirectUris = {
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.AcademicExchange, isDevelopmnent), "signin-oidc")
                    },

                    // where to redirect to after logout
                    PostLogoutRedirectUris = {
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.AcademicExchange, isDevelopmnent), "signout-callback-oidc")
                    },

                    AllowedScopes = new List<string>
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        "roles"
                    },
                    FrontChannelLogoutUri = Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.AcademicExchange, isDevelopmnent), "fc-logout"),
                    AlwaysIncludeUserClaimsInIdToken = true,
                    RequireConsent = false
                },

                new Client
                {
                    ClientId = "preprofessionalpractice",
                    ClientName = "PRÁCTICAS PRE-PROFESIONALES",
                    ClientSecrets = { new Secret("secret".Sha256()) },
                    ClientUri = CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.PreProfessionalPractice, isDevelopmnent),

                    AllowedGrantTypes = GrantTypes.Code,
                    
                    // where to redirect to after login
                    RedirectUris = {
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.PreProfessionalPractice, isDevelopmnent), "signin-oidc")
                    },

                    // where to redirect to after logout
                    PostLogoutRedirectUris = {
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.PreProfessionalPractice, isDevelopmnent), "signout-callback-oidc")
                    },

                    AllowedScopes = new List<string>
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        "roles"
                    },
                    FrontChannelLogoutUri = Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.PreProfessionalPractice, isDevelopmnent), "fc-logout"),
                    AlwaysIncludeUserClaimsInIdToken = true,
                    RequireConsent = false
                },

                new Client
                {
                    ClientId = "resolutiveacts",
                    ClientName = "GESTIÓN DE ACTOS RESOLUTIVOS INSTITUCIONALES",
                    ClientSecrets = { new Secret("secret".Sha256()) },
                    ClientUri = CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.ResolutiveActs, isDevelopmnent),

                    AllowedGrantTypes = GrantTypes.Code,
                    
                    // where to redirect to after login
                    RedirectUris = {
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.ResolutiveActs, isDevelopmnent), "signin-oidc")
                    },

                    // where to redirect to after logout
                    PostLogoutRedirectUris = {
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.ResolutiveActs, isDevelopmnent), "signout-callback-oidc")
                    },

                    AllowedScopes = new List<string>
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        "roles"
                    },
                    FrontChannelLogoutUri = Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.ResolutiveActs, isDevelopmnent), "fc-logout"),
                    AlwaysIncludeUserClaimsInIdToken = true,
                    RequireConsent = false
                },
                new Client
                {
                    ClientId = "visitmanagement",
                    ClientName = "Gestión de Visitas",
                    ClientSecrets = { new Secret("secret".Sha256()) },
                    ClientUri = CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.VisitManagement, isDevelopmnent),

                    AllowedGrantTypes = GrantTypes.Code,
                    
                    // where to redirect to after login
                    RedirectUris = {
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.VisitManagement, isDevelopmnent), "signin-oidc")
                    },

                    // where to redirect to after logout
                    PostLogoutRedirectUris = {
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.VisitManagement, isDevelopmnent), "signout-callback-oidc")
                    },

                    AllowedScopes = new List<string>
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        "roles"
                    },
                    FrontChannelLogoutUri = Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.VisitManagement, isDevelopmnent), "fc-logout"),
                    AlwaysIncludeUserClaimsInIdToken = true,
                    RequireConsent = false
                },
                new Client
                {
                    ClientId = "teacherinvestigation",
                    ClientName = "Sistema de Investigación",
                    ClientSecrets = { new Secret("secret".Sha256()) },
                    ClientUri = CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.TeacherInvestigation, isDevelopmnent),

                    AllowedGrantTypes = GrantTypes.Code,
                    
                    // where to redirect to after login
                    RedirectUris = {
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.TeacherInvestigation, isDevelopmnent), "signin-oidc")
                    },

                    // where to redirect to after logout
                    PostLogoutRedirectUris = {
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.TeacherInvestigation, isDevelopmnent), "signout-callback-oidc")
                    },

                    AllowedScopes = new List<string>
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        "roles"
                    },
                    FrontChannelLogoutUri = Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.TeacherInvestigation, isDevelopmnent), "fc-logout"),
                    AlwaysIncludeUserClaimsInIdToken = true,
                    RequireConsent = false
                },
                new Client
                {
                    ClientId = "teacherhiring",
                    ClientName = "Sistema de Contratación Docente",
                    ClientSecrets = { new Secret("secret".Sha256()) },
                    ClientUri = CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.TeacherHiring, isDevelopmnent),

                    AllowedGrantTypes = GrantTypes.Code,
                    
                    // where to redirect to after login
                    RedirectUris = {
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.TeacherHiring, isDevelopmnent), "signin-oidc")
                    },

                    // where to redirect to after logout
                    PostLogoutRedirectUris = {
                        Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.TeacherHiring, isDevelopmnent), "signout-callback-oidc")
                    },

                    AllowedScopes = new List<string>
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,
                        "roles"
                    },
                    FrontChannelLogoutUri = Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.TeacherHiring, isDevelopmnent), "fc-logout"),
                    AlwaysIncludeUserClaimsInIdToken = true,
                    RequireConsent = false
                },
            };
    }
}
