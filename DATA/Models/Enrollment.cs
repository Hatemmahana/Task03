using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TASKK.DATA.Models
{
    
    public class Enrollment

    {
        [Key]
        public int EnrollmentId { get; set; }

        public string Grade { get; set; }
        public Student student { get; set; }    

        public int StudentId { get; set; }
        public Course course { get; set; }
        public int CourseId { get; set; }

    }
}
