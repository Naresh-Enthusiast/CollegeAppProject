using CollegeApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace CollegeApp.Controllers
{


    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        [HttpGet("All", Name = "GetAllStudents")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<StudentDTO>> GetStudents()
        {
            var students = CollegeRepository.Students.Select(s => new StudentDTO()
            {
                Id = s.Id,
                StudentName = s.StudentName,
                Email = s.Email,
                Address = s.Address,

            });

            //Ok - 200 - Success
            return Ok(students);
        }


        [HttpGet]
        [Route("{id:int}", Name = "GetStudentById")]



        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<StudentDTO> GetStudentById(int id)
        {
            //BadRequest - 400 - BadRequest - Client error
            if (id <= 0)
                BadRequest();

            var student = CollegeRepository.Students.Where(n => n.Id == id).FirstOrDefault();

            //NotFound - 404 - NotFound - Client error

            if (student == null)
                return NotFound($" the studetn with id {id} not found");

            var studentDTO = new StudentDTO()
            {
                Id = student.Id,
                StudentName = student.StudentName,
                Email = student.Email
            };
            // Ok - 200 - Success
            return Ok(studentDTO);
        }



        [HttpGet]
        [Route("{name:alpha}", Name = "GetStudentByName")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<StudentDTO>> getStudentByName(string name)
        {
            //BadRequest - 400 - BadRequest - Client error
            if (string.IsNullOrEmpty(name))
                BadRequest();

            var student = CollegeRepository.Students.Where(n => n.StudentName == name).FirstOrDefault();

            //NotFound - 404 - NotFound - Client error

            if (student == null)
                return NotFound($" the studetn with name {name} not found");

            var studentDTO = new StudentDTO()
            {
                Id = student.Id,
                StudentName = student.StudentName,
                Email = student.Email
            };
            // Ok - 200 - Success
            return Ok(studentDTO);

        }

        [HttpPost]
        [Route("Create")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<IEnumerable<StudentDTO>> CreateStudent([FromBody] StudentDTO model)
        {

            if (model == null)
                return BadRequest();
            if (model.AdmissionDate < DateTime.Now)
            {
                // 1. Directly Adding error message to modelstate
                // 2. Using Custom attribute
                ModelState.AddModelError("AdmissionError", "Admission date must be greater than or equal to todays date");
                return BadRequest(ModelState);
            }

            int newId = CollegeRepository.Students.LastOrDefault().Id + 1;
            Student student = new Student
            {
                Id = newId,
                StudentName = model.StudentName,
                Email = model.Email,
                Address = model.Address
            };
            CollegeRepository.Students.Add(student);
            model.Id = student.Id;
            return CreatedAtRoute("GetStudentById", new { id = model.Id }, model);

        }

        [HttpPut]
        public ActionResult UpdateStudent([FromBody] StudentDTO model)
        {
            if (model == null || model.Id <= 0)
                BadRequest();
            var existingStudent = CollegeRepository.Students.Where(s => s.Id == model.Id).FirstOrDefault();


            if (existingStudent == null)
                BadRequest();

            existingStudent.StudentName = model.StudentName;
            existingStudent.Email = model.Email;
            existingStudent.Address = model.Address;

            return NoContent();
        }



        [HttpDelete("{id}", Name = "DeleteById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<bool> DeleteById(int id)
        {
            //BadRequest - 400 - BadRequest - Client error
            if (id <= 0)
                BadRequest();

            var student = CollegeRepository.Students.Where(n => n.Id == id).FirstOrDefault();

            //NotFound - 404 - NotFound - Client error

            if (student == null)
                return NotFound($" the studetn with id {id} not found");


            // Ok - 200 - Success
            CollegeRepository.Students.Remove(student);
            return Ok(true);
        }
    }
}
