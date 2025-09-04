using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TASKK.DATA.Models
{
    public class Libraries
    {
        [Key]
        public int LibrarieId { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
       public ICollection<Books> Books { get; set; }

    }
}
