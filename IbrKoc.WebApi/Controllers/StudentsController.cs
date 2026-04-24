using IbrKoc.Application.Services;
using IbrKoc.Domain;
using Microsoft.AspNetCore.Mvc;

namespace IbrKoc.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly StudentService _service;

        public StudentsController()
        {
            _service = new StudentService();
        }

        [HttpGet]
        public IActionResult Get()
        {
            var result = _service.GetStudents();

            if (result.Errors.Count != 0)
                return BadRequest(result.Errors);

            return Ok(result.Rows);
        }

        [HttpPost]
        public IActionResult Post([FromBody] Student student)
        {
            _service.AddStudent(student.FirstName, student.LastName);
            return Ok();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var result = _service.DeleteStudent(id);

            if (result.Errors.Any())
                return BadRequest(result.Errors);

            return Ok();
        }
    }
}
