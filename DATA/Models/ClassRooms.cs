using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TASKK.DATA.Models
{
    public class ClassRooms
    {
        [Key]
        public int ClassRoomId { get; set; }
        public string Building { get; set; }
        public string RoomNumber { get; set; }
        public int Capacity { get; set; }
      public ICollection<CourseScheduels> CourseScheduels { get; set; }=new HashSet<CourseScheduels>();

    }
}
