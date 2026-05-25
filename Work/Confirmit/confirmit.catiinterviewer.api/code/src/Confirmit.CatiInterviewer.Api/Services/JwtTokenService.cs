using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Confirmit.CatiInterviewer.Api.Services
{
    public class JwtTokenService
    {
        private readonly ITimeService _timeService;
        private readonly IConfiguration _configuration;

        public const string CompanyIdClaimType = "cid";
        public const string PersonIdClaimType = "pid";

        public JwtTokenService(ITimeService timeService, IConfiguration configuration)
        {
            _timeService = timeService;
            _configuration = configuration;
        }
        public string GenerateJwtToken(Person person)
        {
            var claims = new Claim[]
            {
                new Claim(CompanyIdClaimType, person.CompanyId.ToString()),
                new Claim(PersonIdClaimType, person.Id.ToString())
            };

            var utcNow = _timeService.GetUtcNow();

            var jwt = new JwtSecurityToken(
                issuer: _configuration["Confirmit:Authentication:Jwt:Issuer"],
                audience: _configuration["Confirmit:Authentication:Jwt:Audience"],
                notBefore: utcNow,
                claims: claims,
                expires: utcNow.Add(_configuration.GetValue<TimeSpan>("Confirmit:Authentication:Jwt:Lifetime")),
                signingCredentials: new SigningCredentials(
                    new SymmetricSecurityKey(Convert.FromBase64String(_configuration["Confirmit:Authentication:Jwt:Secret"])),
                    SecurityAlgorithms.HmacSha256));

            return new JwtSecurityTokenHandler().WriteToken(jwt);
        }

        public ClaimsPrincipal ValidateJwtToken(string token)
        {
            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = _configuration["Confirmit:Authentication:Jwt:Issuer"],
                ValidateAudience = true,
                ValidAudience = _configuration["Confirmit:Authentication:Jwt:Audience"],
                ValidateLifetime = true,
                IssuerSigningKey = new SymmetricSecurityKey(Convert.FromBase64String(_configuration["Confirmit:Authentication:Jwt:Secret"]))
            };

            return new JwtSecurityTokenHandler().ValidateToken(token, validationParameters, out _);
        }

    }
}
