
using LibraryManagementAPI.Models;

namespace LibraryManagementAPI.Interfaces
{
    public interface IBorrowingService
    {
        Borrowing AddBorrowing(Borrowing borrowing);
        List<Borrowing> GetBorrowings();
        Borrowing? GetBorrowingById(int id);
        Borrowing? UpdateBorrowing(int id, Borrowing borrowing);
        bool DeleteBorrowing(int id);

        string IssueBook(int memberId, int bookId);

        string ReturnBook(int borrowId);

        int CheckAvailableCopies(int bookId);
    }
}
