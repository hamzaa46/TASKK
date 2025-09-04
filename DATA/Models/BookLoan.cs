using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TASKK.DATA.Models
{
    public class BookLoan
    {
        
        public int LoanId { get; set; }
        public DateOnly LoanDate { get; set; }
        public DateOnly ReturnDate { get; set; }

        public Book Book { get; set; }
        public int BookId { get; set; }

        public Student Student { get; set; }
        public int StudentId { get; set; }
    }
}
