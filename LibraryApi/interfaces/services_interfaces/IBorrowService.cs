using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LibraryApi.DTOs;
using LibraryApi.Models;

namespace LibraryApi.interfaces.services_interfaces
{
    public interface IBorrowService
    {
        Task<BorrowSession> StartBorrowSessionAsync(string userCardUid);
        Task<bool> AddBookToSessionAsync(string bookRfid);
        Task<bool> EndBorrowSessionAsync(string userCardUid);
        Task<bool> IsBorrowingSessionHappening();
        Task<BorrowSession> GetActiveSession();
        Task<List<BorrowRecordDto>> GetAllRecords();
        Task<string?> isUserOrBook(string rfid);
        Task<bool> returnBorrowedBookAsync(Book borrowedBook, int userId);
        Task<User> GetLastBorrowerByBookRfidAsync(string rfid);


    }

}