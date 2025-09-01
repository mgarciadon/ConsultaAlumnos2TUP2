namespace Domain.Entities
{
    public abstract class User
    {
        public int FileNumber {  get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string PhoneNumber { get; set; }
        public Response Response { get; set; }
    }
}
