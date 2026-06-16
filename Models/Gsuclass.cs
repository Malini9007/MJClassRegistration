using System.ComponentModel.DataAnnotations;

namespace MJClassRegistration.Models
{
    public class GSUClass
    {
        [Key]
        public int CourseId { get; set; }

        [Required(ErrorMessage = "Class Name is required")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Class Number is required")]
        public string Number { get; set; }

        [Required(ErrorMessage = "Department is required")]
        public string Department { get; set; }

        [Required(ErrorMessage = "Credit is required")]
        public int Credit { get; set; }

        [Required(ErrorMessage = "Capacity is required")]
        public int Capacity { get; set; }
    }
}