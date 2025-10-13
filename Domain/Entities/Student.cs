using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Student : User
    {
        public List<Consultation> Consultations {  get; set; }
        public List<Subject> Subjects { get; set; }
        public List<Response> Responses { get; set; }

        public Student()
        {
            Consultations = new List<Consultation>();
            Subjects = new List<Subject>();
            Responses = new List<Response>();
        }
    }
}
