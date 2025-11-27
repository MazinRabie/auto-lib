using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LibraryApi.DTOs;
using LibraryApi.interfaces.repositories_interfaces;
using LibraryApi.interfaces.services_interfaces;
using LibraryApi.Models;
using LibraryApi.Repositories;

namespace LibraryApi.Services
{
    public class BorrowService : IBorrowService
    {
        private readonly IUserRepository _userRepo;
        private readonly IBookRepository _bookRepo;
        private readonly IBorrowSessionRepository _sessionRepo;
        private readonly IBorrowedBookRepository _borrowedBookRepo;

        public BorrowService(
            IUserRepository userRepo,
            IBookRepository bookRepo,
            IBorrowSessionRepository sessionRepo,
            IBorrowedBookRepository borrowedBookRepo)
        {
            _userRepo = userRepo;
            _bookRepo = bookRepo;
            _sessionRepo = sessionRepo;
            _borrowedBookRepo = borrowedBookRepo;
        }

        public async Task<BorrowSession> StartBorrowSessionAsync(string userCardUid)
        {
            var user = await _userRepo.GetByCardUidAsync(userCardUid);
            if (user == null || !user.IsInsideLibrary)
                return null;

            return await _sessionRepo.CreateSessionAsync(user.UserId);
        }
        // to be modified
        public async Task<bool> AddBookToSessionAsync(string bookRfid)
        {
            // var user = await _userRepo.GetByCardUidAsync(userCardUid);
            // if (user == null) return false;

            var session = await _sessionRepo.GetActiveSession();
            if (session == null) return false;

            var book = await _bookRepo.GetByRfidTagAsync(bookRfid, false);
            if (book == null || book.IsBorrowed) return false;

            var borrowed = new BorrowedBook
            {
                BorrowSessionId = session.BorrowSessionId,
                BookId = book.BookId,
                BorrowedAt = DateTime.UtcNow
            };

            book.IsBorrowed = true;

            await _borrowedBookRepo.AddBorrowedBookAsync(borrowed);
            await _bookRepo.UpdateBookAsync(book);

            return true;
        }
        public async Task<bool> IsBorrowingSessionHappening()
        {
            return await _sessionRepo.IsBorrowingSessionHappening();
        }
        public async Task<User> GetLastBorrowerByBookRfidAsync(string rfid)
        {
            return await _borrowedBookRepo.GetLastBorrowerByBookRfidAsync(rfid);
        }
        public async Task<BorrowSession> GetActiveSession()
        {
            return await _sessionRepo.GetActiveSession();
        }
        public async Task<bool> returnBorrowedBookAsync(Book borrowedBook, int userId)
        {
            var succ = await _borrowedBookRepo.returnBorrowedBookAsync(borrowedBook);
            if (succ)
            {
                var borrowedRecord = borrowedBook.BorrowedBooks.OrderByDescending(x => x.ReturnedAt).FirstOrDefault();
                var user = await _userRepo.GetByIdAsync(userId);
                // var total_time = ((TimeSpan)(borrowedRecord.ReturnedAt - borrowedRecord.BorrowedAt)).TotalMinutes;
                var total_time = ((TimeSpan)(borrowedRecord.ReturnedAt - borrowedRecord.BorrowedAt)).TotalSeconds;
                var chargeUnit = 5;
                user.TotalCharges += (decimal)(total_time * chargeUnit);
                await _userRepo.UpdateUserAsync(user);
            }
            return succ;
        }

        public async Task<bool> EndBorrowSessionAsync(string userCardUid)
        {
            var user = await _userRepo.GetByCardUidAsync(userCardUid);
            if (user == null) return false;

            var session = await _sessionRepo.GetActiveSessionByUserIdAsync(user.UserId);
            if (session == null) return false;

            await _sessionRepo.EndSessionAsync(session);

            return true;
        }
        public async Task<string?> isUserOrBook(string rfid)
        {
            return await _sessionRepo.isUserOrBook(rfid);
        }

        public async Task<List<BorrowRecordDto>> GetAllRecords()
        {
            return await _borrowedBookRepo.GetAllRecords();
        }
    }

}