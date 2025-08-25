using Masters.Application.Interface;
using Masters.Domain.Models;
using Masters.Infrasructure.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Masters.Infrasructure.Service
{
    public class TokenService : IToken
    {

        ApplicationDbContext db;
        IConfiguration config;
        public TokenService(ApplicationDbContext db, IConfiguration config)
        {
            this.db = db;
            this.config = config;
        }

        public string GenerateToken(Users user)
        {
            var cfg = config.GetSection("JwtSettings");
            var key = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(cfg["SecretKey"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            //extracting the roles is done in this part
            var rolename = user.userRoles
                              .Select(ur => ur.Role.RoleName)
                              .Distinct()
                              .FirstOrDefault();

            var claims = new List<Claim>()
            {
                new Claim(JwtRegisteredClaimNames.Sub,user.UserId.ToString()),
                new Claim(JwtRegisteredClaimNames.UniqueName,user.UserName.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.Role,rolename)
            };


            var token = new JwtSecurityToken(
            issuer: cfg["Issuer"],
            audience: cfg["Audience"],
            claims: claims
            );

            return new JwtSecurityTokenHandler().WriteToken(token);


        }
    }
}
