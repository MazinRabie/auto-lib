using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LibraryApi.Models
{
    public class Book
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string RfidTag { get; set; }
        public bool IsBorrowed { get; set; } = false;

        public ICollection<BorrowedBook> BorrowedBooks { get; set; }
    }
}