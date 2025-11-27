using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LibraryApi.DTOs;
using LibraryApi.interfaces.services_interfaces;
using LibraryApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApi.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;
        private readonly IBorrowService _borrowService;

        public BooksController(IBookService bookService, IBorrowService borrowService)
        {
            _bookService = bookService;
            _borrowService = borrowService;
        }

        // -------------------- Admin CRUD --------------------

        [HttpGet("id/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var book = await _bookService.GetByIdAsync(id);
            if (book == null) return NotFound(new { message = "Book not found" });
            var returnedbook = new
            {
                Id = book.BookId,
                Title = book.Title,
                Author = book.Author,
                RfidTag = book.RfidTag,
                IsBorrowed = book.IsBorrowed
            };
            return Ok(returnedbook);
        }
        [HttpGet("all-books")]

        public async Task<IActionResult> GetAll()
        {
            var books = (await _bookService.GetAllAsync()).Select(b => new
            {
                Id = b.BookId,
                Title = b.Title,
                Author = b.Author,
                RfidTag = b.RfidTag,
                IsBorrowed = b.IsBorrowed
            }).ToList();
            return Ok(books);
        }

        [HttpPost]
        public async Task<IActionResult> AddBook([FromBody] BookDto dto)
        {
            var book = new Book
            {
                Title = dto.Title,
                Author = dto.Author,
                RfidTag = dto.RfidTag,
                IsBorrowed = false,

            };

            await _bookService.AddBookAsync(book);
            return Ok(book);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(int id, [FromBody] BookDto dto)
        {
            var existing = await _bookService.GetByIdAsync(id);
            if (existing == null) return NotFound(new { message = "Book not found" });

            existing.Title = dto.Title;
            existing.Author = dto.Author;
            existing.RfidTag = dto.RfidTag;
            existing.IsBorrowed = dto.IsBorrowed;

            var result = await _bookService.UpdateBookAsync(existing);
            if (!result) return BadRequest(new { message = "Failed to update book" });

            return Ok(existing);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            var result = await _bookService.DeleteBookAsync(id);
            if (!result) return NotFound(new { message = "Book not found or cannot delete" });

            return Ok(new { message = "Book deleted successfully" });
        }


        [HttpGet("rfid/{rfid}")]
        public async Task<IActionResult> GetByRfid(string rfid, bool includeBorrowedBooks)
        {
            var book = await _bookService.GetByRfidTagAsync(rfid, includeBorrowedBooks);
            if (book == null) return NotFound(new { message = "Book not found" });

            return Ok(book);
        }

        [HttpGet("all-records")]
        public async Task<IActionResult> GetAllRecords()
        {

            var records = await _borrowService.GetAllRecords();
            return Ok(records);

        }

    }



}