using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TASKK.DATA.Models
{
    public class Student
    {
        public int StudentId { get; set; }
        public string FullName { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        public DateOnly BirthDate { get; set; }

        public string Address { get; set; }
        public Department Department { get; set; }
        
        public int DepartmentId { get; set; }
        public ICollection<Enrollment> Enrollments { get; set; } = new HashSet<Enrollment>();
       public ICollection<BookLoans> bookLoans { get; set; } = new HashSet<BookLoans>();
        public ICollection< ExamResult> ExamResults { get; set; } = new HashSet<ExamResult>();
        public ICollection<Submission> submissions { get; set; }=new HashSet<Submission>();







    }
}
