using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LibraryApi.interfaces.repositories_interfaces;
using LibraryApi.interfaces.services_interfaces;
using LibraryApi.Models;

namespace LibraryApi.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepo;

        public BookService(IBookRepository bookRepo)
        {
            _bookRepo = bookRepo;
        }

        public async Task<Book> GetByRfidTagAsync(string rfidTag, bool includeBorrowedBooks)
        {
            return await _bookRepo.GetByRfidTagAsync(rfidTag, includeBorrowedBooks);
        }

        public async Task<Book> AddBookAsync(Book book)
        {
            await _bookRepo.AddBookAsync(book);
            return book;
        }

        public async Task<Book> GetByIdAsync(int id)
        {
            return await _bookRepo.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            return await _bookRepo.GetAllAsync();
        }

        public async Task<bool> UpdateBookAsync(Book book)
        {
            try
            {
                await _bookRepo.UpdateBookAsync(book);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteBookAsync(int id)
        {
            try
            {
                await _bookRepo.DeleteBookAsync(id);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }

}