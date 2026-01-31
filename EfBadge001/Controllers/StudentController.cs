using EfBadge001.Models;
using EfBadge001.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EfBadge001.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _service;

        public StudentController(IStudentService service)
        {

            _service = service;
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_service.GetAll());
        }
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var student = _service.GetById(id);
            return Ok(student);
        }
        [HttpPost]
        public IActionResult Add(Student student)
        {
            var creat = _service.Add(student);
            return Ok(creat);
        }
        [HttpPut]
        public IActionResult Update(int id, Student student)
        {
            if (id == null)
            {
                return BadRequest();
            }
            var upd = _service.Update(student);
            return Ok(upd);
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {

            var delete = _service.Delete(id);
            return Ok(delete);
        }
    }
}