using AspNetIdentity.WebApi.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Routing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;

namespace AspNetIdentity.WebApi.Models
{
    public class ModelFactory
    {

        private LinkGenerator _LinkGenerator;
        private ApplicationUserManager _AppUserManager;

        public ModelFactory(LinkGenerator linkGenerator, ApplicationUserManager appUserManager)
        {
            _LinkGenerator = linkGenerator;
            _AppUserManager = appUserManager;
        }

        public UserReturnModel Create(ApplicationUser appUser)
        {
            return new UserReturnModel
            {
                Url = _LinkGenerator.GetPathByName("GetUserById", new { id = appUser.Id }),
                Id = appUser.Id,
                UserName = appUser.UserName,
                FullName = string.Format("{0} {1}", appUser.FirstName, appUser.LastName),
                Email = appUser.Email,
                EmailConfirmed = appUser.EmailConfirmed,
                Level = appUser.Level,
                JoinDate = appUser.JoinDate,
                Roles = _AppUserManager.GetRolesAsync(appUser).Result,
                Claims = _AppUserManager.GetClaimsAsync(appUser).Result
            };

        }

        public RoleReturnModel Create(IdentityRole appRole) {

            return new RoleReturnModel
           {
               Url = _LinkGenerator.GetPathByName("GetRoleById", new { id = appRole.Id }),
               Id = appRole.Id,
               Name = appRole.Name
           };

        }
    }

    public class UserReturnModel
    {

        public string Url { get; set; }
        public string Id { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public bool EmailConfirmed { get; set; }
        public int Level { get; set; }
        public DateTime JoinDate { get; set; }
        public IList<string> Roles { get; set; }
        public IList<System.Security.Claims.Claim> Claims { get; set; }

    }

    public class RoleReturnModel
    {
        public string Url { get; set; }
        public string Id { get; set; }
        public string Name { get; set; }
    }
}
