using System;
using System.Collections.Generic;
using System.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Configuration;


namespace AspNetIdentity.WebApi.Providers
{
    public class CustomJwtFormat : ISecureDataFormat<AuthenticationTicket>
    {

        private readonly string _issuer = string.Empty;
        private readonly IConfiguration _configuration;

        public CustomJwtFormat(string issuer, IConfiguration configuration)
        {
            _issuer = issuer;
            _configuration = configuration;
        }

        public string Protect(AuthenticationTicket data)
        {
            return Protect(data, null);
        }

        public string Protect(AuthenticationTicket data, string? purpose)
        {
            if (data == null)
            {
                throw new ArgumentNullException("data");
            }

            string audienceId = _configuration["as:AudienceId"];

            string symmetricKeyAsBase64 = _configuration["as:AudienceSecret"];

            var keyByteArray = WebEncoders.Base64UrlDecode(symmetricKeyAsBase64);

            var securityKey = new SymmetricSecurityKey(keyByteArray);
            var signingKey = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var issued = data.Properties.IssuedUtc;

            var expires = data.Properties.ExpiresUtc;

            var token = new JwtSecurityToken(_issuer, audienceId, data.Principal.Claims, issued.Value.UtcDateTime, expires.Value.UtcDateTime, signingKey);

            var handler = new JwtSecurityTokenHandler();

            var jwt = handler.WriteToken(token);

            return jwt;
        }

        public AuthenticationTicket Unprotect(string? protectedText)
        {
            throw new NotImplementedException();
        }

        public AuthenticationTicket Unprotect(string? protectedText, string? purpose)
        {
            throw new NotImplementedException();
        }
    }
}
