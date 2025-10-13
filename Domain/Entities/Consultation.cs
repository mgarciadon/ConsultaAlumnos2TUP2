using Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Consultation
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public ConsultationState State { get; set; }
        public List<Student> Students { get; set; }
        public Professor Professor { get; set; }
        public List<Response> Responses { get; set; }
        public Subject Subject { get; set; }
    }
}
