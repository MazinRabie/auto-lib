using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LibraryApi.DTOs;
using LibraryApi.interfaces.services_interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApi.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using LibraryApi.interfaces.services_interfaces;
    using LibraryApi.Models;
    using LibraryApi.DTOs;

    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }


        [HttpGet("{rfid}")]
        public async Task<IActionResult> GetByRfid(string rfid)
        {
            var user = await _userService.GetByCardUidAsync(rfid);
            if (user == null)
                return NotFound(new { message = "User not found" });

            return Ok(user);
        }
        [HttpGet("all-Users")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(users);
        }

        [HttpPost]
        public async Task<IActionResult> AddUser([FromBody] CreateUserDto dto)
        {
            var user = await _userService.AddUserAsync(dto);
            return Ok(user);
        }

        [HttpGet("{UserRfid}/borrow-history")]
        public async Task<IActionResult> GetBorrowHistory(string UserRfid)
        {
            var result = await _userService.GetUserBorrowHistoryAsync(UserRfid);

            if (result == null)
                return NotFound("User not found.");

            return Ok(result);
        }

        [HttpPut("{UserRfid}")]
        public async Task<IActionResult> UpdateUser(string UserRfid, [FromBody] UserDto dto)
        {
            var existing = await _userService.GetByCardUidAsync(UserRfid);
            var user = await _userService.GetByIdAsync(existing.UserId);
            if (user == null) return NotFound(new { message = "User not found" });

            user.Name = dto.Name;
            user.Email = dto.Email;
            user.CardUid = dto.CardUid;
            user.TotalCharges = dto.TotalCharges;
            user.IsInsideLibrary = dto.IsInsideLibrary;

            var result = await _userService.UpdateUserAsync(user);
            if (!result) return BadRequest(new { message = "Failed to update user" });

            return Ok(existing);
        }

        [HttpDelete("{UserRfid}")]
        public async Task<IActionResult> DeleteUser(string UserRfid)
        {
            var result = await _userService.DeleteUserAsync(UserRfid);
            if (!result) return NotFound(new { message = "User not found or cannot delete" });

            return Ok(new { message = "User deleted successfully" });
        }



        [HttpPost("enter")]
        public async Task<IActionResult> EnterLibrary([FromBody] GateScanDto dto)
        {
            var allowed = await _userService.EnterLibraryAsync(dto.CardUid);
            if (!allowed) return Forbid("User not allowed to enter (invalid card or already inside).");

            return Ok(new { allowed = true, message = "User entered successfully" });
        }

        [HttpPost("exit")]
        public async Task<IActionResult> ExitLibrary([FromBody] GateScanDto dto)
        {
            var success = await _userService.ExitLibraryAsync(dto.CardUid);
            if (!success) return BadRequest(new { message = "User not inside or invalid card" });

            return Ok(new { allowed = true, message = "User exited successfully" });
        }

        [HttpGet("isInside/{cardUid}")]
        public async Task<IActionResult> IsUserInside(string cardUid)
        {
            var inside = await _userService.IsUserInsideAsync(cardUid);
            return Ok(new { cardUid, inside });
        }
    }


}