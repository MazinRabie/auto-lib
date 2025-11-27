using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LibraryApi.Datastore;
using LibraryApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Repositories
{

    public class UserRepository : IUserRepository
    {
        private readonly LibraryDbContext _context;

        public UserRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<User> GetByCardUidAsync(string cardUid)
        {
            return await _context.Users
                                 .Include(u => u.BorrowSessions)
                                 .FirstOrDefaultAsync(u => u.CardUid == cardUid);


        }

        public async Task<User> GetByIdAsync(int userId)
        {
            return await _context.Users
                                 .Include(u => u.BorrowSessions)
                                 .FirstOrDefaultAsync(u => u.UserId == userId);
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _context.Users
                                 .ToListAsync();

        }

        public async Task AddUserAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateUserAsync(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteUserByidAsync(string UserRfid)
        {
            var user = await GetByCardUidAsync(UserRfid);
            if (user != null)
            {
                _context.Remove(user);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<User> GetUserWithBorrowHistoryAsync(string UserRfid)
        {
            return await _context.Users
                .Include(u => u.BorrowSessions)
                    .ThenInclude(bs => bs.BorrowedBooks)
                        .ThenInclude(bb => bb.Book)
                .FirstOrDefaultAsync(u => u.CardUid == UserRfid);
        }
    }

}