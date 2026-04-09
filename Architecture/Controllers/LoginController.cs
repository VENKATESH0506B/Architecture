using Architecture.Models;
using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Architecture.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly DapperContext context;
        public LoginController(DapperContext context)
        {
            this.context = context;
        }

        [HttpPost]
        public IActionResult Post(Login login)
        {
            var data = context.Connection().QueryFirstOrDefault<Login>("select * from Login where Username=@Username and Password=@Password",login);
            if (data == null) { 
            return Unauthorized("Invalid username or password");
            }
            HttpContext.Session.SetString("Role",data.Roles);
            return Ok();
        }
    }
}
