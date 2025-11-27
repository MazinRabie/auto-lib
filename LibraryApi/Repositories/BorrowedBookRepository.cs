using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LibraryApi.Datastore;
using LibraryApi.DTOs;
using LibraryApi.interfaces.repositories_interfaces;
using LibraryApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Repositories
{

    public class BorrowedBookRepository : IBorrowedBookRepository
    {
        private readonly LibraryDbContext _context;

        public BorrowedBookRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task AddBorrowedBookAsync(BorrowedBook borrowedBook)
        {
            _context.BorrowedBooks.Add(borrowedBook);
            await _context.SaveChangesAsync();
        }



        public async Task<IEnumerable<BorrowedBook>> GetBorrowedBooksBySessionAsync(int sessionId)
        {
            return await _context.BorrowedBooks
                .Include(bb => bb.Book)
                .Where(bb => bb.BorrowSessionId == sessionId)
                .ToListAsync();
        }
        public async Task<User> GetLastBorrowerByBookRfidAsync(string rfid)
        {
            var user = await _context.BorrowedBooks
                .Include(bb => bb.BorrowSession)
                    .ThenInclude(bs => bs.User)
                .Include(bb => bb.Book)
                .Where(bb => bb.Book.RfidTag == rfid)
                .OrderByDescending(bb => bb.BorrowedAt)
                .Select(bb => bb.BorrowSession.User)
                .FirstOrDefaultAsync();
            return user;
        }

        public async Task UpdateBorrowedBookAsync(BorrowedBook borrowedBook)
        {
            _context.BorrowedBooks.Update(borrowedBook);
            await _context.SaveChangesAsync();
        }
        public async Task<bool> returnBorrowedBookAsync(Book borrowedBook)
        {
            try
            {
                borrowedBook.IsBorrowed = false;
                borrowedBook.BorrowedBooks.OrderByDescending(x => x.BorrowedAt).FirstOrDefault().ReturnedAt = DateTime.UtcNow;
                _context.Books.Update(borrowedBook);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        public async Task<List<BorrowRecordDto>> GetAllRecords()
        {
            var fee = 5;
            var records = await _context.BorrowedBooks
        .Include(bb => bb.Book)
        .Include(bb => bb.BorrowSession)
            .ThenInclude(bs => bs.User)
        .Select(bb => new BorrowRecordDto
        {
            BorrowedBookId = bb.BorrowedBookId,
            UserName = bb.BorrowSession.User.Name,
            UserCardUid = bb.BorrowSession.User.CardUid,

            BookTitle = bb.Book.Title,
            BookRfid = bb.Book.RfidTag,

            BorrowedAt = bb.BorrowedAt,
            ReturnedAt = bb.ReturnedAt,

            BorrowSessionId = bb.BorrowSessionId,
            Charge = bb.ReturnedAt == null
        ? 0
        : (decimal)(bb.ReturnedAt.Value - bb.BorrowedAt).TotalSeconds * fee
        })
        .ToListAsync();

            return records;
        }
    }

}