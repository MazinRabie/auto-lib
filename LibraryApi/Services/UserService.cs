using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LibraryApi.DTOs;
using LibraryApi.interfaces.services_interfaces;
using LibraryApi.Models;
using LibraryApi.Repositories;

namespace LibraryApi.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepo;

        public UserService(IUserRepository userRepo)
        {
            _userRepo = userRepo;
        }


        public async Task<User> AddUserAsync(CreateUserDto dto)
        {
            var user = new User
            {
                CardUid = dto.CardUid,
                Name = dto.Name,
                Email = dto.Email,
                TotalCharges = dto.TotalCharges
            };
            await _userRepo.AddUserAsync(user);
            return user;
        }

        public async Task<User> GetByIdAsync(int id)
        {
            return await _userRepo.GetByIdAsync(id);

        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _userRepo.GetAllUsersAsync();
        }

        public async Task<bool> UpdateUserAsync(User user)
        {
            try
            {
                await _userRepo.UpdateUserAsync(user);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteUserAsync(string UserRfid)
        {
            try
            {
                await _userRepo.DeleteUserByidAsync(UserRfid);
                return true;
            }
            catch
            {
                return false;
            }
        }


        public async Task<UserDto> GetByCardUidAsync(string cardUid)
        {
            var user = await _userRepo.GetByCardUidAsync(cardUid);


            var dto = new UserDto
            {
                UserId = user.UserId,
                CardUid = user.CardUid,
                Name = user.Name,
                Email = user.Email,
                TotalCharges = user.TotalCharges,
                IsInsideLibrary = user.IsInsideLibrary
            };
            return dto;



        }

        public async Task<bool> EnterLibraryAsync(string cardUid)
        {
            var user = await _userRepo.GetByCardUidAsync(cardUid);
            if (user == null) return false;
            if (user.IsInsideLibrary) return false;

            user.IsInsideLibrary = true;
            await _userRepo.UpdateUserAsync(user);
            return true;
        }

        public async Task<bool> ExitLibraryAsync(string cardUid)
        {
            var user = await _userRepo.GetByCardUidAsync(cardUid);
            if (user == null) return false;
            if (!user.IsInsideLibrary) return false;

            user.IsInsideLibrary = false;
            await _userRepo.UpdateUserAsync(user);
            return true;
        }

        public async Task<bool> IsUserInsideAsync(string cardUid)
        {
            var user = await _userRepo.GetByCardUidAsync(cardUid);
            if (user == null) return false;
            return user.IsInsideLibrary;
        }

        public async Task<UserBorrowHistoryDto> GetUserBorrowHistoryAsync(string UserRfid)
        {
            var user = await _userRepo.GetUserWithBorrowHistoryAsync(UserRfid);

            if (user == null)
                return null;

            return new UserBorrowHistoryDto
            {
                UserId = user.UserId,
                UserName = user.Name,

                BorrowedBooks = user.BorrowSessions
                    .SelectMany(s => s.BorrowedBooks)
                    .Select(bb => new BorrowedBookHistoryItemDto
                    {
                        BorrowedBookId = bb.BorrowedBookId,
                        BookId = bb.BookId,
                        Title = bb.Book.Title,
                        Author = bb.Book.Author,
                        BorrowedAt = bb.BorrowedAt,
                        ReturnedAt = bb.ReturnedAt,
                        Status = bb.ReturnedAt == null ? "Borrowing" : "Returned"
                    })
                    .OrderByDescending(x => x.BorrowedAt)
                    .ToList()
            };
        }

    }


}