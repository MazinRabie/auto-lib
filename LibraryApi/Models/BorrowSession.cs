using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LibraryApi.Models
{
    public class BorrowSession
    {
        public int BorrowSessionId { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public DateTime StartTime { get; set; } = DateTime.UtcNow;
        public DateTime? EndTime { get; set; }
        public bool IsActive { get; set; } = true;

        public ICollection<BorrowedBook> BorrowedBooks { get; set; }
    }

}