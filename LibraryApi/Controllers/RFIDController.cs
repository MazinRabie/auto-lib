using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LibraryApi.DTOs;
using LibraryApi.interfaces.services_interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApi.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class RFIDController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IBookService _bookService;
        private readonly IBorrowService _borrowService;

        public RFIDController(IUserService userService, IBookService bookService, IBorrowService borrowService)
        {
            _userService = userService;
            _bookService = bookService;
            _borrowService = borrowService;
        }

        // 1-scan the rfid card it can be user or a book 
        // 2-check if is it a user
        // 3- check if it's entering or exiting by checking the user status IsinsideLibrary
        // 4- if he's entering then open gate and update the user state to be in the library
        // 5- if he's exiting then open the gate and update the user state (outside library)

        [HttpPost("gate-scan/{rfid}")]
        public async Task<IActionResult> ScanGate(string rfid)
        {
            var user = await _userService.GetByCardUidAsync(rfid);
            if (user != null)
            {
                if (!user.IsInsideLibrary)
                {
                    await _userService.EnterLibraryAsync(user.CardUid);
                }
                else
                {
                    await _userService.ExitLibraryAsync(user.CardUid);
                }
                return Ok(true);

            }
            return Ok(false);

        }

        // borrowing process
        //0-scan if a borrowing session is going or not, if not
        // 1-scan the user card check he's a user 
        // 2-then if he is we should start a borrowing session 
        // 3-if a borrowing session is going on right now
        // 4- then the next scan could be either a user card to end the scan or a book to add it to the borrowed books
        // 5- first check if it's a user card if it's then end the session
        // 6- if it's a book then add it to the borrowed books

        [HttpPost("borrow-scan/{rfid}")]
        public async Task<IActionResult> BorrowScan(string rfid)
        {
            var isSessionOn = await _borrowService.IsBorrowingSessionHappening();
            if (!isSessionOn)
            {
                var session = await _borrowService.StartBorrowSessionAsync(rfid);
                if (session == null) return BadRequest(new { message = "User not inside or invalid card" });
                return Ok("session created");
            }
            else
            {
                var cardType = await _borrowService.isUserOrBook(rfid);
                if (cardType == null) return BadRequest("undefiend rfid card");
                if (cardType == "u")
                {
                    await _borrowService.EndBorrowSessionAsync(rfid);
                    return Ok("end");
                }
                else
                {
                    // tobefalse
                    var book = await _bookService.GetByRfidTagAsync(rfid, true);
                    //fails here

                    if (!book.IsBorrowed)
                    {
                        await _borrowService.AddBookToSessionAsync(rfid);
                        return Ok("add");
                    }
                    else
                    {
                        var userId = (await _borrowService.GetLastBorrowerByBookRfidAsync(rfid)).UserId;
                        var succcess = await _borrowService.returnBorrowedBookAsync(book, userId);
                        if (succcess)
                            return Ok("return");
                        else return BadRequest("failed to return ");
                    }
                }

            }
        }

    }

}