using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LibraryApi.Models
{
    public class BorrowedBook
    {
        public int BorrowedBookId { get; set; }

        // FKs
        public int BorrowSessionId { get; set; }
        public BorrowSession BorrowSession { get; set; }

        public int BookId { get; set; }
        public Book Book { get; set; }

        public DateTime BorrowedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ReturnedAt { get; set; }
    }

}