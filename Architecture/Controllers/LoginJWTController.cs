using Architecture.Models;
using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Architecture.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class LoginJWTController : ControllerBase
    {

        private readonly DapperContext connect;
        private readonly IConfiguration config;
        public LoginJWTController(DapperContext connect, IConfiguration config)
        {
            this.connect = connect;
            this.config = config;
        }

        [HttpPost]
        public IActionResult Login(Login login)
        {
            var data = connect.Connection().QueryFirstOrDefault<Login>("Select * from Login where Username=@Username and Password=@Password", login);
            if (data == null)
            {
                return Unauthorized();

            }
            var claims = new[]
            {
                new Claim(ClaimTypes.Name,data.Username),
                 new Claim(ClaimTypes.Role, data.Roles)
            };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["jwt:key"]));

            var creds=new SigningCredentials(key,SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                    issuer: config["jwt:Issuer"],
                    claims: claims,
                    audience: config["jwt:Audience"],
                    expires: DateTime.Now.AddMinutes(60),
                    signingCredentials:creds
                );
            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token)
            });
        }



    }
}
