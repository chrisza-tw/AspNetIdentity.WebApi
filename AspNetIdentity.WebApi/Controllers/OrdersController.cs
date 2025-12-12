using AspNetIdentity.WebApi.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;


namespace AspNetIdentity.WebApi.Controllers
{
    [Route("api/orders")]
    [ApiController]
    [Route("[controller]")]
    public class OrdersController :ControllerBase    {
        [Authorize(Roles = "IncidentResolvers")]
        [HttpPut]
        [Route("refund/{orderId}")]
        public IActionResult RefundOrder([FromRoute]string orderId)
        {
            return Ok();
        }

        [ClaimsAuthorization(ClaimType="FTE", ClaimValue="1")]
        [Route("")]
        public IActionResult Get()
        {
            return Ok();
        }
    }
}
