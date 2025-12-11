using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Identity;

using Microsoft.AspNetCore.Http;


namespace AspNetIdentity.WebApi.Infrastructure
{
    public class ApplicationRoleManager : RoleManager<Microsoft.AspNetCore.Identity.IdentityRole>
    {
        public ApplicationRoleManager(IRoleStore<Microsoft.AspNetCore.Identity.IdentityRole> roleStore)
            : base(roleStore, null, null, null, null)
        {
        }

        // These objects are now typically setup for dependency injection, and if needed outside the class they can be fetched from the service collection.
        //public static ApplicationRoleManager Create(IdentityFactoryOptions<ApplicationRoleManager> options, HttpContext context)
        //{
        //    var appRoleManager = new ApplicationRoleManager(new RoleStore<IdentityRole>(context.Get<ApplicationDbContext>()));
        //
        //    return appRoleManager;
        //}
    }
}
