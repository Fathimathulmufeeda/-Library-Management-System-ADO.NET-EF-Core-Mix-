
using LibraryManagementAPI.Interfaces;
using LibraryManagementAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        // POST
        [HttpPost]
        public IActionResult AddBook(Book book)
        {
            try
            {
                var result = _bookService.AddBook(book);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET - Search + Pagination
        [HttpGet]
        public IActionResult GetBooks(
            [FromQuery] string? search,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            var result = _bookService.GetBooks(
                search, pageNumber, pageSize);

            return Ok(result);
        }

        // GET BY ID
        [HttpGet("{id}")]
        public IActionResult GetBookById(int id)
        {
            var result = _bookService.GetBookById(id);

            if (result == null)
                return NotFound("Book not found.");

            return Ok(result);
        }

        // PUT
        [HttpPut("{id}")]
        public IActionResult UpdateBook(int id, Book book)
        {
            try
            {
                var result = _bookService.UpdateBook(id, book);

                if (result == null)
                    return NotFound("Book not found.");

                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE
        [HttpDelete("{id}")]
        public IActionResult DeleteBook(int id)
        {
            try
            {
                bool result = _bookService.DeleteBook(id);

                if (!result)
                    return NotFound("Book not found.");

                return Ok("Book deleted successfully.");
            }
            catch (DbUpdateException)
            {
                return Conflict(
                    "Cannot delete this book because borrowing records exist.");
            }
        }
    }
}
