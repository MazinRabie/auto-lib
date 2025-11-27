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


    public class BorrowSessionRepository : IBorrowSessionRepository
    {
        private readonly LibraryDbContext _context;

        public BorrowSessionRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<BorrowSession> CreateSessionAsync(int userId)
        {
            var session = new BorrowSession
            {
                UserId = userId,
                StartTime = DateTime.UtcNow,
                IsActive = true
            };
            _context.BorrowSessions.Add(session);
            await _context.SaveChangesAsync();
            return session;
        }
        public async Task<bool> IsBorrowingSessionHappening()
        {
            var session = await _context.BorrowSessions.OrderByDescending(x => x.StartTime).FirstOrDefaultAsync();
            if (session == null) return false;
            if (session.IsActive)
            {
                return true;
            }
            else
                return false;
        }
        public async Task<BorrowSession> GetActiveSession()
        {
            var isSessionOn = await IsBorrowingSessionHappening();
            if (!isSessionOn) return null;
            else
            {
                var session = await _context.BorrowSessions.OrderByDescending(x => x.StartTime).FirstOrDefaultAsync();
                return session;
            }

        }

        public async Task<BorrowSession> GetActiveSessionByUserIdAsync(int userId)
        {
            return await _context.BorrowSessions
                .Include(s => s.BorrowedBooks)
                .ThenInclude(bb => bb.Book)
                .FirstOrDefaultAsync(s => s.UserId == userId && s.IsActive);
        }

        public async Task EndSessionAsync(BorrowSession session)
        {
            session.IsActive = false;
            session.EndTime = DateTime.UtcNow;
            _context.BorrowSessions.Update(session);
            await _context.SaveChangesAsync();
        }
        public async Task<string?> isUserOrBook(string rfid)
        {
            var isUser = await _context.Users.FirstOrDefaultAsync(x => x.CardUid == rfid);
            if (isUser != null) return "u";

            var isBook = await _context.Books.FirstOrDefaultAsync(x => x.RfidTag == rfid);
            if (isBook != null) return "b";
            return null;

        }
    }


}