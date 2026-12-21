
using LibraryManagementAPI.Data;
using LibraryManagementAPI.Interfaces;
using LibraryManagementAPI.Models;
using LibraryManagementAPI.DTOs;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementAPI.Services
{
    public class BookService : IBookService
    {
        private readonly AppDbContext _context;

        public BookService(AppDbContext context)
        {
            _context = context;
        }

        // POST - Add Book
        public Book AddBook(Book book)
        {
            if (book.TotalCopies < 1)
                throw new InvalidOperationException(
                    "Total copies must be at least 1.");

            bool authorExists = _context.Authors
                .Any(a => a.Id == book.AuthorId);

            if (!authorExists)
                throw new InvalidOperationException("Author not found.");

            // Initially all copies are available
            book.AvailableCopies = book.TotalCopies;

            _context.Books.Add(book);
            _context.SaveChanges();

            return book;
        }

        // GET - Search Books + Pagination
        public PagedResult<Book> GetBooks(
            string? search,
            int pageNumber,
            int pageSize)
        {
            pageNumber = Math.Max(pageNumber, 1);
            pageSize = Math.Clamp(pageSize, 1, 100);

            IQueryable<Book> query = _context.Books;

            // Search by Title or Author Name
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(b =>
                    b.Title.Contains(search) ||
                    _context.Authors.Any(a =>
                        a.Id == b.AuthorId &&
                        a.Name.Contains(search)));
            }

            int totalRecords = query.Count();

            List<Book> books = query
                .OrderBy(b => b.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return new PagedResult<Book>
            {
                Items = books,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalRecords = totalRecords
            };
        }

        // GET - Book By Id
        public Book? GetBookById(int id)
        {
            return _context.Books
                .FirstOrDefault(b => b.Id == id);
        }

        // PUT - Update Book
        public Book? UpdateBook(int id, Book book)
        {
            var existingBook = _context.Books.Find(id);

            if (existingBook == null)
                return null;

            if (book.TotalCopies < 1)
                throw new InvalidOperationException(
                    "Total copies must be at least 1.");

            bool authorExists = _context.Authors
                .Any(a => a.Id == book.AuthorId);

            if (!authorExists)
                throw new InvalidOperationException("Author not found.");

            int borrowedCopies =
                existingBook.TotalCopies -
                existingBook.AvailableCopies;

            if (book.TotalCopies < borrowedCopies)
                throw new InvalidOperationException(
                    "Total copies cannot be less than borrowed copies.");

            existingBook.Title = book.Title;
            existingBook.AuthorId = book.AuthorId;
            existingBook.Category = book.Category;
            existingBook.TotalCopies = book.TotalCopies;

            existingBook.AvailableCopies =
                book.TotalCopies - borrowedCopies;

            _context.SaveChanges();

            return existingBook;
        }

        // DELETE - Book
        public bool DeleteBook(int id)
        {
            var book = _context.Books.Find(id);

            if (book == null)
                return false;

            _context.Books.Remove(book);
            _context.SaveChanges();

            return true;
        }
    }
}
