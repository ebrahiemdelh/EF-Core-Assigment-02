using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EF_Core_Assigment_02.Models
{

    public class OrganizerProfile
    {
        [Key, ForeignKey("Organizer")]
        public int OrganizerId { get; set; }

        [MaxLength(500)]
        public string Bio { get; set; }

        public string Website { get; set; }

        public string LogoUrl { get; set; }

        public Organizer Organizer { get; set; }
    }
}