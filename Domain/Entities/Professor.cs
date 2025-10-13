using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Professor : User
    {

        public List<Consultation> Consultations { get; set; }
        public List<Subject> Subjects { get; set; }
        public Response Response { get; set; }
    }
}
