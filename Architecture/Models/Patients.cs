using System.ComponentModel.DataAnnotations;

namespace Architecture.Models
{
    public class Patients
    {
        [Key]
        public int PatientsId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public long Mobile { get; set; }
        public int Bill { get; set; }
    }
}
