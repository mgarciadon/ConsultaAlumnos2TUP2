using Application.models;
using Application.models.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IStudentService
    {
        List<StudentDTO> GetStudents();
        void AddStudent(StudentCreateDTO student);
    }
}
