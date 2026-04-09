using Architecture.Models;
using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Architecture.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReferstokenController : ControllerBase
    {
        private readonly DapperContext connect;
        private readonly IConfiguration config;
        public ReferstokenController(IConfiguration config, DapperContext connect)
        {
            this.connect = connect;
            this.config = config;
        }
        [HttpPost]
        public IActionResult Login(RefreshToken token)
        {
            var data = connect.Connection().QueryFirstOrDefault<RefreshToken>("select * from Login where Usernmae=@Username and Password=@Password", token);
            if (data == null)
            {
                return Unauthorized("Invalid Credentials....!");
            }
            var claims = new[]
            {
                new Claim(ClaimTypes.Name,data.Username),
                new Claim(ClaimTypes.Role,data.Role),

            };
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var accessToken = new JwtSecurityToken(

                    issuer: config["jwt:Issuer"],
                    claims: claims,
                    audience: config["jwt:Audience"],
                    expires: DateTime.Now.AddMinutes(60),
                    signingCredentials: creds

                );
        }




    }
}
