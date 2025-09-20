using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace CollegeWiseStudentMultiple.Models
{
    public class College
    {
        [Key]
        [DisplayName("ID")]
        public int College_ID { get; set; }
        [Required]
        [DisplayName("College Name")]
        public string College_Name { get; set; }
    }
}
