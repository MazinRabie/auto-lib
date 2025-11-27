using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsumeAPi_library_frontend.Models.DTOs
{
    public class UserDto
    {
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string CardUid { get; set; }
        public decimal? TotalCharges { get; set; } = 0;
        public bool IsInsideLibrary { get; set; } = false;


    }

    public class CreateUserDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string CardUid { get; set; }
        public decimal? TotalCharges { get; set; } = 0;

    }




    public class BookDto
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string RfidTag { get; set; }
        public bool IsBorrowed { get; set; }
    }

    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string RfidTag { get; set; }
        public bool IsBorrowed { get; set; } = false;
    }

    public class StartBorrowSessionDto
    {
        public string UserCardUid { get; set; }
    }

    public class AddBookToSessionDto
    {
        public string UserCardUid { get; set; }
        public string BookRfid { get; set; }
    }

    public class EndBorrowSessionDto
    {
        public string UserCardUid { get; set; }
    }

    public class GateScanDto
    {
        public string CardUid { get; set; }
    }

    public class GateBookScanDto
    {
        public string UserCardUid { get; set; }
        public string BookRfid { get; set; }
    }

    public class UserBorrowHistoryDto
    {
        public int UserId { get; set; }
        public string UserName { get; set; }

        public List<BorrowedBookHistoryItemDto> BorrowedBooks { get; set; }
    }
    public class BorrowedBookHistoryItemDto
    {
        public int BorrowedBookId { get; set; }
        public int BookId { get; set; }

        public string Title { get; set; }
        public string Author { get; set; }

        public DateTime BorrowedAt { get; set; }
        public DateTime? ReturnedAt { get; set; }

        public string Status { get; set; } // "Borrowing" or "Returned"
    }

    public class BorrowRecordDto
    {
        public int BorrowedBookId { get; set; }

        public string UserName { get; set; }
        public string UserCardUid { get; set; }

        public string BookTitle { get; set; }
        public string BookRfid { get; set; }

        public DateTime BorrowedAt { get; set; }
        public DateTime? ReturnedAt { get; set; }

        public bool IsReturned => ReturnedAt.HasValue;
        public decimal Charge { get; set; }
        public int BorrowSessionId { get; set; }
    }


}