
using LibraryManagementAPI.Models;

namespace LibraryManagementAPI.Interfaces
{
    public interface IAuthorService
    {
        // Add Author
        Author AddAuthor(Author author);

        // Get All Authors
        List<Author> GetAuthors();

        // Get Author By Id
        Author GetAuthorById(int id);

        // Update Author
        Author UpdateAuthor(int id, Author author);

        // Delete Author
        bool DeleteAuthor(int id);
    }
}
