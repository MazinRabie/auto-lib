using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LibraryApi.Datastore;
using LibraryApi.interfaces.repositories_interfaces;
using LibraryApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Repositories
{


    public class BookRepository : IBookRepository
    {
        private readonly LibraryDbContext _context;

        public BookRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<Book> GetByRfidTagAsync(string rfidTag, bool includeBorrowedBooks)
        {
            if (includeBorrowedBooks)
            {
                return await _context.Books.Include(x => x.BorrowedBooks).ThenInclude(bb => bb.BorrowSession).FirstOrDefaultAsync(b => b.RfidTag == rfidTag);

            }
            return await _context.Books.FirstOrDefaultAsync(b => b.RfidTag == rfidTag);
        }

        public async Task<Book> GetByIdAsync(int bookId)
        {
            return await _context.Books.FindAsync(bookId);
        }

        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            return await _context.Books.ToListAsync();
        }

        public async Task AddBookAsync(Book book)
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateBookAsync(Book book)
        {
            _context.Books.Update(book);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteBookAsync(int id)
        {
            var book = await GetByIdAsync(id);
            if (book != null)
            {
                _context.Remove(book);
                await _context.SaveChangesAsync();
            }
        }
    }

}