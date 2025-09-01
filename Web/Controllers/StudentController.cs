using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers
{
    [Route("/StudentController")]
    public class StudentController : Controller
    {
        [HttpGet]
        [Route("/")]
        public Student GetStudent()
        {
            return new Student();
        } 
    }
}
