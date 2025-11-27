using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LibraryApi.Models;

namespace LibraryApi.Repositories
{

    public interface IUserRepository
    {
        Task<User> GetByCardUidAsync(string cardUid);
        Task<User> GetByIdAsync(int userId);
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<User> GetUserWithBorrowHistoryAsync(string UserRfid);
        Task AddUserAsync(User user);
        Task UpdateUserAsync(User user);
        Task DeleteUserByidAsync(string UserRfid);
    }

}