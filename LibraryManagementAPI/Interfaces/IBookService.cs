
using LibraryManagementAPI.Models;
using LibraryManagementAPI.DTOs;

namespace LibraryManagementAPI.Interfaces
{
    public interface IBookService
    {
        Book AddBook(Book book);

        PagedResult<Book> GetBooks(
            string? search,
            int pageNumber,
            int pageSize);

        Book? GetBookById(int id);

        Book? UpdateBook(int id, Book book);

        bool DeleteBook(int id);
    }
}
