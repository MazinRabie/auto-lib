using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LibraryApi.Models;

namespace LibraryApi.interfaces.repositories_interfaces
{
    public interface IBookRepository
    {
        Task<Book> GetByRfidTagAsync(string rfidTag, bool includeBorrowedBooks);
        Task<Book> GetByIdAsync(int bookId);
        Task<IEnumerable<Book>> GetAllAsync();
        Task AddBookAsync(Book book);
        Task UpdateBookAsync(Book book);
        Task DeleteBookAsync(int id);


    }
}