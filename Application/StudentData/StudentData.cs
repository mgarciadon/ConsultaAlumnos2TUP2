using Application.models;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.StudentData
{
    public static class StudentData
    {
        public static List<Student> students = new List<Student>();

        public static List<Student> GetStudents() { return students; }

        public static void CreateStudent(Student student)
        {
            students.Add(student);
        }

        public static void UpdateStudent(int id, UpdateStudentDTO studentDTO) {
            var entity = students.Where(entity => entity.Id == id).FirstOrDefault();

            if (entity == null)
            {
                throw new Exception("Entity not found");
            }

            entity.Name = studentDTO.Name;
            entity.Surname = studentDTO.Surname;

        }

        public static void DeleteStudent(int id) {
            var entity = students.Where(student => student.Id == id).FirstOrDefault();

            if (entity == null)
            {
                throw new Exception("Entity not found");
            }

            students.Remove(entity); 
        }
    }
}
