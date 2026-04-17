using Microsoft.AspNetCore.Mvc;
using SchoolAPI.Data;
using SchoolAPI.Repository;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace SchoolAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public IRepository<Teacher> TeacherRepository { get; }

        public TeacherController(ApplicationDbContext dbContext)
        {
            _context = dbContext;
            TeacherRepository = new Repository<Teacher>(dbContext);
            
        }

        // GET: api/<TeacherController>
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var results = await TeacherRepository.GetAllAsync();                            
            return Ok(results);  
            
        }

        // GET api/<TeacherController>/5
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
             var result = await TeacherRepository.GetByIdAsync(id);
            if (result != null) return Ok(result);
            else return NotFound();

        }

        // POST api/<TeacherController>
        [HttpPost]
       
        public async Task<IActionResult> Post([FromBody] Teacher teacher)
        {
            await TeacherRepository.AddAsync(teacher);
            return Ok(await TeacherRepository.GetAllAsync());
        }

        // PUT api/<TeacherController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Teacher teacher)
        {
            await TeacherRepository.UpdateAsync(teacher);
            return Ok(await TeacherRepository.GetByIdAsync(id));
        }

        // DELETE api/<TeacherController>/5
        [HttpDelete("{id}")]
        public async Task <IActionResult> Delete(int id)
        {
            await TeacherRepository.DeleteAsync(id);
            return Ok(await TeacherRepository.GetAllAsync());
        }
    }
}
