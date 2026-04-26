namespace EF_Core_Assigment_02.Models
{
    public class Attendee
    {
        public int Id { get; set; }

        public string FullName { get; set; }
        public string Email { get; set; }

        public Address Address { get; set; }

        public Badge Badge { get; set; }

        public ICollection<Registration> Registrations { get; set; }
    }
}
