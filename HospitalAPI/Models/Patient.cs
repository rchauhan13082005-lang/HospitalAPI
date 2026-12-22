using System.ComponentModel.DataAnnotations;
using System.Data;

namespace HospitalAPI.Models
{
    public class Patient
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Range(0, 120)]
        public int Age { get; set; }

        public string Gender { get; set; }
        public ICollection<Appointment> Appointment { get; set; }
    }

    
}
