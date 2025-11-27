using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LibraryApi.Models;

namespace LibraryApi.interfaces.repositories_interfaces
{
    public interface IBorrowSessionRepository
    {
        Task<BorrowSession> CreateSessionAsync(int userId);
        Task<bool> IsBorrowingSessionHappening();
        Task<BorrowSession> GetActiveSession();
        Task<BorrowSession> GetActiveSessionByUserIdAsync(int userId);
        Task EndSessionAsync(BorrowSession session);
        Task<string?> isUserOrBook(string rfid);
    }
}