using System.ComponentModel.DataAnnotations;
namespace AspNetCoreCrudApp.Models
{
    public class student
    {
        [Key]
        [Display(Name="Student ID")]
        public  int StudentID { get; set; }
        [Required]
        [Display(Name ="Student Name")]
        public string StudentName { get; set; }
        public string StudentEmail { get; set; }
        public string StudentPhone { get; set; }
        public string courses { get; set; }

        [Display(Name = " EnrollmentDate")]
        public DateTime EnrollmentDate { get; set; }
    }
}
