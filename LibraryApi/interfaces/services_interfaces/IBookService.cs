using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LibraryApi.Models;

namespace LibraryApi.interfaces.services_interfaces
{
    public interface IBookService
    {
        Task<Book> AddBookAsync(Book book);
        Task<Book> GetByIdAsync(int id);
        Task<IEnumerable<Book>> GetAllAsync();
        Task<bool> UpdateBookAsync(Book book);
        Task<bool> DeleteBookAsync(int id);

        Task<Book> GetByRfidTagAsync(string rfidTag, bool includeBorrowedBooks);
    }


}