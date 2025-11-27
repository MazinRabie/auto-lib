using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LibraryApi.DTOs;
using LibraryApi.Models;

namespace LibraryApi.interfaces.services_interfaces
{
    public interface IUserService
    {
        Task<User> AddUserAsync(CreateUserDto user);
        Task<User> GetByIdAsync(int id);
        Task<bool> UpdateUserAsync(User user);
        Task<bool> DeleteUserAsync(string UserRfid);

        Task<UserDto> GetByCardUidAsync(string cardUid);
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<bool> EnterLibraryAsync(string cardUid);
        Task<bool> ExitLibraryAsync(string cardUid);
        Task<bool> IsUserInsideAsync(string cardUid);
        Task<UserBorrowHistoryDto> GetUserBorrowHistoryAsync(string UserRfid);
    }


}