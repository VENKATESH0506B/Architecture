using Architecture.Models;
using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Architecture.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientJWTController : ControllerBase
    {
        private readonly DapperContext connect;
        public PatientJWTController(DapperContext connect)
        {
            this.connect = connect;

        }
        [HttpGet]
        //[Authorize(Roles ="Admin,User")]
        [Authorize(Policy ="AdminorUser")]
        public IActionResult Get()
        {
            var data = connect.Connection().Query<Patients>("select * from patients");
            return Ok(data);
        }
        [HttpPost]
        //[Authorize(Roles = "Admin,User")]
        [Authorize(Policy = "AdminorUser")]
        public IActionResult Create(Patients patient)
        {
            var data = connect.Connection().Execute("INSERT INTO Patients (Name, Age,Mobile, Bill) VALUES (@Name,@Age,@Mobile,@Bill)", patient);
            return Ok();
        }
        [HttpDelete("{id}")]
        //[Authorize(Roles = "Admin")]
        [Authorize(Policy = "Adminonly")]
        public IActionResult Delete(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }
            var data = connect.Connection().Execute("Delete from Patients where PatientsId=@id", new { id = id });
            return Ok();
        }
        [HttpPut("{id}")]
        [Authorize(Policy ="AdminOnly")]
        public IActionResult Update(Patients patient,int id)
        {
            patient.PatientsId = id;
            if (id == 0)
            {
                return NotFound();
            }
            
            var data = connect.Connection().Execute("Update Patients set Name=@Name, Age=@Age,Mobile=@Mobile, Bill=@Bill where PatientsId=@id", patient);
            return Ok();
        }



    }
}
