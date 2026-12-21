
using LibraryManagementAPI.DTOs;
using LibraryManagementAPI.Interfaces;
using LibraryManagementAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace LibraryManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BorrowingController : ControllerBase
    {
        private readonly IBorrowingService _borrowingService;

        public BorrowingController(IBorrowingService borrowingService)
        {
            _borrowingService = borrowingService;
        }

        // POST - Add Borrowing
        [HttpPost]
        public IActionResult AddBorrowing(Borrowing borrowing)
        {
            try
            {
                var result = _borrowingService.AddBorrowing(borrowing);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET - All Borrowings
        [HttpGet]
        public IActionResult GetBorrowings()
        {
            var result = _borrowingService.GetBorrowings();
            return Ok(result);
        }

        // GET - By ID
        [HttpGet("{id}")]
        public IActionResult GetBorrowingById(int id)
        {
            var result = _borrowingService.GetBorrowingById(id);

            if (result == null)
                return NotFound("Borrowing record not found.");

            return Ok(result);
        }

        // PUT - Update Borrowing
        [HttpPut("{id}")]
        public IActionResult UpdateBorrowing(int id, Borrowing borrowing)
        {
            try
            {
                var result = _borrowingService.UpdateBorrowing(id, borrowing);

                if (result == null)
                    return NotFound("Borrowing record not found.");

                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE - Borrowing
        [HttpDelete("{id}")]
        public IActionResult DeleteBorrowing(int id)
        {
            bool result = _borrowingService.DeleteBorrowing(id);

            if (!result)
                return NotFound("Borrowing record not found.");

            return Ok("Borrowing record deleted successfully.");
        }

        // POST - Issue Book using Stored Procedure
        [HttpPost("issue")]
        public IActionResult IssueBook(IssueBookRequest request)
        {
            try
            {
                string result = _borrowingService.IssueBook(
                    request.MemberId,
                    request.BookId);

                return Ok(result);
            }
            catch (SqlException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("return")]
        public IActionResult ReturnBook(ReturnBookRequest request)
        {
            try
            {
                string result = _borrowingService.ReturnBook(request.BorrowId);

                return Ok(result);
            }
            catch (SqlException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("available-copies/{bookId}")]
        public IActionResult CheckAvailableCopies(int bookId)
        {
            try
            {
                int result = _borrowingService.CheckAvailableCopies(bookId);

                return Ok(new
                {
                    BookId = bookId,
                    AvailableCopies = result
                });
            }
            catch (SqlException ex)
            {
                return BadRequest(ex.Message);
            }
        }


    }
}
