using AspNetIdentity.WebApi.Infrastructure;
using AspNetIdentity.WebApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;


namespace AspNetIdentity.WebApi.Controllers
{
    [Authorize(Roles="Admin")]
    [Route("api/roles")]
    [ApiController]
    [Route("[controller]")]
    public class RolesController :ControllerBase    {

        private readonly RoleManager<Microsoft.AspNetCore.Identity.IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ModelFactory _modelFactory;

        public RolesController(RoleManager<Microsoft.AspNetCore.Identity.IdentityRole> roleManager, UserManager<ApplicationUser> userManager, ModelFactory modelFactory)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _modelFactory = modelFactory;
        }

        private ModelFactory TheModelFactory => _modelFactory;

        private IActionResult GetErrorResult(IdentityResult result)
        {
            if (result == null)
            {
                return StatusCode(500);
            }

            if (!result.Succeeded)
            {
                if (result.Errors != null)
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                }

                if (ModelState.IsValid)
                {
                    return BadRequest();
                }

                return BadRequest(ModelState);
            }

            return null;
        }

        [Route("{id:guid}", Name = "GetRoleById")]
        public async Task<IActionResult> GetRole(string Id)
        {
            var role = await _roleManager.FindByIdAsync(Id);

            if (role != null)
            {
                return Ok(role);
            }

            return NotFound();

        }

        [Route("", Name = "GetAllRoles")]
        public IActionResult GetAllRoles()
        {
            var roles = _roleManager.Roles;

            return Ok(roles);
        }

        [Route("create")]
        public async Task<IActionResult> Create(CreateRoleBindingModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var role = new Microsoft.AspNetCore.Identity.IdentityRole { Name = model.Name };

            var result = await _roleManager.CreateAsync(role);

            if (!result.Succeeded)
            {
                return GetErrorResult(result);
            }

            Uri locationHeader = new Uri(Url.Link("GetRoleById", new { id = role.Id }));

            return Created(locationHeader, role);

        }

        [Route("{id:guid}")]
        public async Task<IActionResult> DeleteRole(string Id)
        {

            var role = await _roleManager.FindByIdAsync(Id);

            if (role != null)
            {
                IdentityResult result = await _roleManager.DeleteAsync(role);

                if (!result.Succeeded)
                {
                    return GetErrorResult(result);
                }

                return Ok();
            }

            return NotFound();

        }

        [Route("ManageUsersInRole")]
        public async Task<IActionResult> ManageUsersInRole(UsersInRoleModel model)
        {
            var role = await _roleManager.FindByIdAsync(model.Id);

            if (role == null)
            {
                ModelState.AddModelError("", "Role does not exist");
                return BadRequest(ModelState);
            }

            foreach (string user in model.EnrolledUsers)
            {
                var appUser = await _userManager.FindByIdAsync(user);

                if (appUser == null)
                {
                    ModelState.AddModelError("", String.Format("User: {0} does not exists", user));
                    continue;
                }

                if (!await _userManager.IsInRoleAsync(appUser, role.Name))
                {
                    IdentityResult result = await _userManager.AddToRoleAsync(appUser, role.Name);

                    if (!result.Succeeded)
                    {
                        ModelState.AddModelError("", String.Format("User: {0} could not be added to role", user));
                    }

                }
            }

            foreach (string user in model.RemovedUsers)
            {
                var appUser = await _userManager.FindByIdAsync(user);

                if (appUser == null)
                {
                    ModelState.AddModelError("", String.Format("User: {0} does not exists", user));
                    continue;
                }

                IdentityResult result = await _userManager.RemoveFromRoleAsync(appUser, role.Name);

                if (!result.Succeeded)
                {
                    ModelState.AddModelError("", String.Format("User: {0} could not be removed from role", user));
                }
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            return Ok();
        }
    }
}
