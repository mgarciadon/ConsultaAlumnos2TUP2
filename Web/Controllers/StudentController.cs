using Application.Interfaces;
using Application.models;
using Application.models.Request;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers;

    [ApiController]
    [Route("api/students")]
public class StudentController : Controller
    {
        private readonly IStudentService _studentService;
        public StudentController(IStudentService studentService) {
            _studentService = studentService;
        }

        [HttpGet]
        [Authorize]
        public ActionResult<List<StudentDTO>> GetStudents()
        {
            return Ok(_studentService.GetStudents());
        }

        [HttpPost]
        public IActionResult AddStudent(StudentCreateDTO student)
        {
            if (student == null)
            {
                throw new ArgumentNullException(nameof(student));
            }

            _studentService.AddStudent(student);

            return Created();
        }
    }
