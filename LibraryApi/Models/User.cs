using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LibraryApi.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public decimal? TotalCharges { get; set; } = 0;
        public string CardUid { get; set; }
        public bool IsInsideLibrary { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<BorrowSession> BorrowSessions { get; set; }
    }
}