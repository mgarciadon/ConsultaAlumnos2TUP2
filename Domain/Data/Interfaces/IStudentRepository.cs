using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Data.Interfaces
{
    public interface IStudentRepository
    {
        void AddStudent(Student student);
        Student GetStudentById(int id);
        List<Student> GetAllStudents();
        void UpdateStudent(Student student);
        void DeleteStudent(int id);
    }
}
