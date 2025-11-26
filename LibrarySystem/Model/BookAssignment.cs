using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Model
{
    public class BookAssignment
    {
        public int StudentId {  get; set; }
        public int BookId { get; set; }
        public DateTime IssuedDate { get; set; }
        public DateTime Returned { get; set; }
        public decimal PendingDue { get; set; }
    }
}
