using Microsoft.AspNetCore.Mvc;
using SchoolAPI.Data;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace SchoolAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly ApplicationDbContext _dbcontext;

        public StudentController(ApplicationDbContext dbContext)
        {
            _dbcontext = dbContext;
        }

        // GET: api/<StudentController>
        [HttpGet]
        public ActionResult<IEnumerable<Student>> Get()
        {
            return Ok(_dbcontext.Students.ToList());
        }

        // GET api/<StudentController>/5
        [HttpGet("{id}")]
        public ActionResult<Student> Get(int id)
        {
            var student = _dbcontext.Students.Find(id);
            if (student == null) return NotFound();
            return Ok(student);
        }

        // POST api/<StudentController>
        [HttpPost]
        public ActionResult<Student> Post([FromBody] Student student)
        {
            _dbcontext.Students.Add(student);
            _dbcontext.SaveChanges();
            return CreatedAtAction(nameof(Get), new { id = student.Id }, student);
        }

        // PUT api/<StudentController>/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Student updated)
        {
            var student = _dbcontext.Students.Find(id);
            if (student == null) return NotFound();
            student.Name = updated.Name;
            student.Age = updated.Age;
            _dbcontext.SaveChanges();
            return Ok(_dbcontext.Students.ToList());
        }

        // DELETE api/<StudentController>/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var student = _dbcontext.Students.Find(id);
            if (student == null) return NotFound();
            _dbcontext.Students.Remove(student);
            _dbcontext.SaveChanges();
            return Ok(_dbcontext.Students.ToList());
        }
    }
}
