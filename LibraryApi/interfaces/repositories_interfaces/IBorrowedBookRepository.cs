using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LibraryApi.DTOs;
using LibraryApi.Models;

namespace LibraryApi.interfaces.repositories_interfaces
{
    public interface IBorrowedBookRepository
    {
        Task<User> GetLastBorrowerByBookRfidAsync(string rfid);
        Task AddBorrowedBookAsync(BorrowedBook borrowedBook);
        Task<bool> returnBorrowedBookAsync(Book borrowedBook);
        Task<List<BorrowRecordDto>> GetAllRecords();
        Task<IEnumerable<BorrowedBook>> GetBorrowedBooksBySessionAsync(int sessionId);
        Task UpdateBorrowedBookAsync(BorrowedBook borrowedBook);
    }
}