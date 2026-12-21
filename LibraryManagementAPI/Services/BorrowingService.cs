
using LibraryManagementAPI.Data;
using LibraryManagementAPI.Interfaces;
using LibraryManagementAPI.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace LibraryManagementAPI.Services
{
    public class BorrowingService : IBorrowingService
    {
        private readonly AppDbContext _context;
        private readonly DbConnection _dbConnection;

        public BorrowingService(
            AppDbContext context,
            DbConnection dbConnection)
        {
            _context = context;
            _dbConnection = dbConnection;
        }

        public Borrowing AddBorrowing(Borrowing borrowing)
        {
            bool memberExists = _context.Members
                .Any(m => m.Id == borrowing.MemberId);

            if (!memberExists)
                throw new InvalidOperationException("Member not found.");

            bool bookExists = _context.Books
                .Any(b => b.Id == borrowing.BookId);

            if (!bookExists)
                throw new InvalidOperationException("Book not found.");

            borrowing.BorrowId = 0;

            _context.Borrowings.Add(borrowing);
            _context.SaveChanges();

            return borrowing;
        }

        public List<Borrowing> GetBorrowings()
        {
            return _context.Borrowings.ToList();
        }

        public Borrowing? GetBorrowingById(int id)
        {
            return _context.Borrowings
                .FirstOrDefault(b => b.BorrowId == id);
        }

        public Borrowing? UpdateBorrowing(int id, Borrowing borrowing)
        {
            var existingBorrowing = _context.Borrowings.Find(id);

            if (existingBorrowing == null)
                return null;

            bool memberExists = _context.Members
                .Any(m => m.Id == borrowing.MemberId);

            if (!memberExists)
                throw new InvalidOperationException("Member not found.");

            bool bookExists = _context.Books
                .Any(b => b.Id == borrowing.BookId);

            if (!bookExists)
                throw new InvalidOperationException("Book not found.");

            existingBorrowing.MemberId = borrowing.MemberId;
            existingBorrowing.BookId = borrowing.BookId;
            existingBorrowing.BorrowDate = borrowing.BorrowDate;
            existingBorrowing.ReturnDate = borrowing.ReturnDate;
            existingBorrowing.Status = borrowing.Status;

            _context.SaveChanges();

            return existingBorrowing;
        }

        public bool DeleteBorrowing(int id)
        {
            var borrowing = _context.Borrowings.Find(id);

            if (borrowing == null)
                return false;

            _context.Borrowings.Remove(borrowing);
            _context.SaveChanges();

            return true;
        }

        // ISSUE BOOK - Stored Procedure
        public string IssueBook(int memberId, int bookId)
        {
            using (SqlConnection connection = _dbConnection.GetConnection())
            {
                connection.Open();

                using (SqlCommand command =
                    new SqlCommand("IssueBook", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("@MemberId", SqlDbType.Int).Value = memberId;
                    command.Parameters.Add("@BookId", SqlDbType.Int).Value = bookId;

                    object result = command.ExecuteScalar();

                    return result?.ToString() ?? "Book issued successfully.";
                }
            }
        }

        // RETURN BOOK - Stored Procedure
        public string ReturnBook(int borrowId)
        {
            using (SqlConnection connection = _dbConnection.GetConnection())
            {
                connection.Open();

                using (SqlCommand command =
                    new SqlCommand("ReturnBook", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("@BorrowId", SqlDbType.Int).Value = borrowId;

                    object result = command.ExecuteScalar();

                    return result?.ToString() ?? "Book returned successfully.";
                }
            }
        }

        public int CheckAvailableCopies(int bookId)
        {
            using (SqlConnection connection = _dbConnection.GetConnection())
            {
                connection.Open();

                using (SqlCommand command =
                    new SqlCommand("CheckAvailableCopies", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("@BookId", SqlDbType.Int).Value = bookId;

                    object result = command.ExecuteScalar();

                    return Convert.ToInt32(result);
                }
            }
        }

    }
}
