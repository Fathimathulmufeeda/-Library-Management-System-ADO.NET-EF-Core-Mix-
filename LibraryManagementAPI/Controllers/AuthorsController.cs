
using LibraryManagementAPI.Interfaces;
using LibraryManagementAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {
        private readonly IAuthorService _authorService;

        public AuthorsController(IAuthorService authorService)
        {
            _authorService = authorService;
        }

        // POST
        [HttpPost]
        public IActionResult AddAuthor(Author author)
        {
            var result = _authorService.AddAuthor(author);
            return Ok(result);
        }

        // GET ALL
        [HttpGet]
        public IActionResult GetAuthors()
        {
            var result = _authorService.GetAuthors();
            return Ok(result);
        }

        // GET BY ID
        [HttpGet("{id}")]
        public IActionResult GetAuthorById(int id)
        {
            var result = _authorService.GetAuthorById(id);

            if (result == null)
                return NotFound("Author not found");

            return Ok(result);
        }

        // PUT
        [HttpPut("{id}")]
        public IActionResult UpdateAuthor(int id, Author author)
        {
            var result = _authorService.UpdateAuthor(id, author);

            if (result == null)
                return NotFound("Author not found");

            return Ok(result);
        }

        // DELETE
        [HttpDelete("{id}")]
        public IActionResult DeleteAuthor(int id)
        {
            bool result = _authorService.DeleteAuthor(id);

            if (!result)
                return NotFound("Author not found");

            return Ok("Author deleted successfully");
        }
    }
}
