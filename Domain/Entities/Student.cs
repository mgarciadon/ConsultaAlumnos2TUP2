using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Student : User
    {
        public int Id { get; set; }
        public List<Consultation> Consultations {  get; set; }
        public List<Subject> Subjects { get; set; }
    }
}
