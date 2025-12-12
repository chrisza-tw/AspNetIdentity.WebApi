using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Identity;


namespace AspNetIdentity.WebApi.Validators
{
    public class MyCustomPasswordValidator : PasswordValidator<IdentityUser>
    {

        public override async Task<IdentityResult> ValidateAsync(UserManager<IdentityUser> manager, IdentityUser user, string password)
        {

            IdentityResult result = await base.ValidateAsync(manager, user, password);

            if (password.Contains("abcdef") || password.Contains("123456"))
            {
                var errors = result.Errors.ToList();
                errors.Add(new IdentityError { Description = "Password can not contain sequence of chars" });
                result = IdentityResult.Failed(errors.ToArray());
            }

            return result;
        }

    }
}
