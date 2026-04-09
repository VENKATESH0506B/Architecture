using Architecture.Models;
using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace Architecture.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientsController : ControllerBase
    {
        private readonly DapperContext context;
        public PatientsController(DapperContext context)
        {
            this.context = context;
        }
        [HttpGet]
      
        public IActionResult Get()
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "Admin" && role != "User")
            {
                return Unauthorized("Invalid Credentials...!");
            }
            
            var data = context.Connection().Query<Patients>("select * from patients");
            return Ok(data);

        }
            
        [HttpPost]
        
        public IActionResult Post(Patients patients)
        {
            var role = HttpContext.Session.GetString("Role");
            if (role == "Admin" || role == "User")
            {
                return Unauthorized("Invalid Credentials...!");
            }
            var data = context.Connection().Execute("insert into patients(name,age,mobile,bill) values(@Name,@Age,@Mobile,@Bill)", patients);
            return Ok(data);
        }
        [HttpDelete]
       
        public IActionResult Delete(int id)
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "Admin" )
            {
                return Unauthorized("Invalid Credentials...!");
            }
            context.Connection().Execute("delete from Patients where PatientsId=@id", new { id = id });
            return Ok();
        }
        [HttpPut]
       
        public IActionResult Put(Patients patients,int Id)
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "Admin" )
            {
                return Unauthorized("Invalid Credentials...!");
            }
            patients.PatientsId = Id;
            context.Connection().Execute("update Patients set Name=@Name,Age=@Age,mobile=@Mobile,Bill=@Bill where PatientsId=@Id", patients);
            return Ok();
        }
    }
}
