using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TASKK.DATA.Models
{
    public class Library
    {
        public int LibrariesId { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }

        public ICollection<Book> Books { get; set; } = new HashSet<Book>();
    }
}
