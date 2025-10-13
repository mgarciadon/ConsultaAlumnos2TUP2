using System.ComponentModel.DataAnnotations;
using System.Xml;

namespace Domain.Entities
{
    public abstract class User
    {

        public int Id { get; set; }
        public int FileNumber {  get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string PhoneNumber { get; set; }
    }
}
