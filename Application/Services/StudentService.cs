using Application.Interfaces;
using Application.models;
using Application.models.Request;
using Application.StudentData;
using Domain.Data.Interfaces;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;
        public StudentService(IStudentRepository studentRepository) {
            _studentRepository = studentRepository;
        }

        public List<StudentDTO> GetStudents()
        {
            var students = _studentRepository.GetAllStudents();

            List<StudentDTO> studentsList = new();
            foreach (var student in students)
            {
                var dto = new StudentDTO();
                dto.Surname = student.Surname;
                dto.Name = student.Name;
                dto.Email = student.Email;
                dto.PhoneNumber = student.PhoneNumber;
                dto.FileNumber = student.FileNumber;

                studentsList.Add(dto);
            }

            return studentsList;
        }

        public void AddStudent(StudentCreateDTO student)
        {
            var entity = new Student();

            entity.Surname = student.Surname;
            entity.Name = student.Name;
            entity.Email = student.Email;
            entity.PhoneNumber = student.PhoneNumber;
            entity.FileNumber = student.FileNumber;
            entity.Password = student.Password;

            _studentRepository.AddStudent(entity);
        }
    }
}
