using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TASKK.DATA.Models
{
    public class Book
    {
     
        public int BookId { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }

        public Library Libraries { get; set; }
        public int libraryId { get; set; }

        public ICollection<BookLoan> BookLoans { get; set; } = new HashSet<BookLoan>();
    }
}
