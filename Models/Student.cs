using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CollegeWiseStudentMultiple.Models
{
    public class Student
    {
        [Key]
        [DisplayName("ID")]
        public int Student_ID { get; set; }
        [Required, StringLength(100)]
        [DisplayName("Student Name")]
        public string Student_Name { get; set; }
        [Required, Range(18, 35)]
        [DisplayName("Age")]
        public int Student_Age { get; set; }
        [Required, StringLength(100)]
        [DisplayName("Gender")]
        public string Gender { get; set; }
        [Required, StringLength(100)]
        [DisplayName("Mobile No")]
        public string Mobile_No { get; set; }

        [ForeignKey("College")]
        [Required(ErrorMessage ="Please Select a College")]
        public int College_ID { get; set; }
        public College? College { get; set; }
    }
}
