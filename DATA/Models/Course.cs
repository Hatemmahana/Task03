using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TASKK.DATA.Models
{
    public class Course
    {
        public int courseId { get; set; }
        public string Title { get; set; }
        public int Credits { get; set; }
        public Department Department { get; set; }
        public int DepartmentId { get; set; }
      public  ICollection<Enrollment> Enrollments { get; set; }=new HashSet<Enrollment>();
         public ICollection<CourseScheduels> CourseScheduels { get; set; }=new HashSet<CourseScheduels>();
         public ICollection<Exam> Exams { get; set; }=new HashSet<Exam>();
        public ICollection<Assignment> Assignments { get; set; }=new HashSet<Assignment>();
   

    }
}
