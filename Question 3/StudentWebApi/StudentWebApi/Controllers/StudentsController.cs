using Microsoft.AspNetCore.Mvc;
using StudentWebApi.Models;


namespace StudentWebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private static readonly List<Student> _students = new()
{
new Student { Rn = 1, Name = "Aakash", Batch = "B1", Marks = 85 },
new Student { Rn = 2, Name = "Priya", Batch = "B2", Marks = 78 }
};


        [HttpGet]
        public ActionResult<IEnumerable<Student>> Get() => Ok(_students);


        [HttpGet("{rn}")]
        public ActionResult<Student?> Get(int rn)
        {
            var s = _students.FirstOrDefault(x => x.Rn == rn);
            return s is null ? NotFound() : Ok(s);
        }


        [HttpPost]
        public ActionResult<Student> Post(Student student)
        {
            _students.Add(student);
            return CreatedAtAction(nameof(Get), new { rn = student.Rn }, student);
        }


        [HttpPut("{rn}")]
        public IActionResult Put(int rn, Student updated)
        {
            var s = _students.FirstOrDefault(x => x.Rn == rn);
            if (s is null) return NotFound();
            s.Name = updated.Name;
            s.Batch = updated.Batch;
            s.Marks = updated.Marks;
            return NoContent();
        }


        [HttpDelete("{rn}")]
        public IActionResult Delete(int rn)
        {
            var s = _students.FirstOrDefault(x => x.Rn == rn);
            if (s is null) return NotFound();
            _students.Remove(s);
            return NoContent();
        }
    }
}