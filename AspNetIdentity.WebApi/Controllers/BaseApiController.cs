using AspNetIdentity.WebApi.Infrastructure;
using AspNetIdentity.WebApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net.Http;
using Microsoft.AspNetCore.Identity;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;


namespace AspNetIdentity.WebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BaseApiController :ControllerBase    {

        private ModelFactory _modelFactory;
        private ApplicationUserManager _AppUserManager = null;
        private ApplicationRoleManager _AppRoleManager = null;
        private readonly LinkGenerator _linkGenerator;

        protected ApplicationUserManager AppUserManager
        {
            get
            {
                // These objects are now typically setup for dependency injection, and if needed outside the class they can be fetched from the service collection.
                return _AppUserManager; // ?? Request.GetOwinContext().GetUserManager<ApplicationUserManager>();
            }
        }

        protected ApplicationRoleManager AppRoleManager
        {
            get
            {
                // These objects are now typically setup for dependency injection, and if needed outside the class they can be fetched from the service collection.
                return _AppRoleManager; // ?? Request.GetOwinContext().GetUserManager<ApplicationRoleManager>();
            }
        }

        public BaseApiController(LinkGenerator linkGenerator)
        {
            _linkGenerator = linkGenerator;
        }

        protected ModelFactory TheModelFactory
        {
            get
            {
                if (_modelFactory == null)
                {
                    _modelFactory = new ModelFactory(_linkGenerator, this.AppUserManager);
                }
                return _modelFactory;
            }
        }

        protected IActionResult GetErrorResult(IdentityResult result)
        {
            if (result == null)
            {
                return Problem();
            }

            if (!result.Succeeded)
            {
                if (result.Errors != null)
                {
                    foreach (IdentityError error in result.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                }

                if (ModelState.IsValid)
                {
                    // No ModelState errors are available to send, so just return an empty BadRequest.
                    return BadRequest();
                }

                return BadRequest(ModelState);
            }

            return null;
        }
    }
}
