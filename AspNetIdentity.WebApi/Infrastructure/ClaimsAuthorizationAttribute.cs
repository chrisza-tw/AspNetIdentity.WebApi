using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Net.Http;

namespace AspNetIdentity.WebApi.Infrastructure
{

    public class ClaimsAuthorizationAttribute : Attribute, IAsyncAuthorizationFilter
    {
        public string ClaimType { get; set; }
        public string ClaimValue { get; set; }

        public Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {

            var principal = context.HttpContext.User as ClaimsPrincipal;

            if (!principal.Identity.IsAuthenticated)
            {
                context.Result = new UnauthorizedResult();
                return Task.CompletedTask;
            }

            if (!(principal.HasClaim(x => x.Type == ClaimType && x.Value == ClaimValue)))
            {
                context.Result = new UnauthorizedResult();
                return Task.CompletedTask;
            }

            //User is Authorized, complete execution
            return Task.CompletedTask;

        }
    }
}
