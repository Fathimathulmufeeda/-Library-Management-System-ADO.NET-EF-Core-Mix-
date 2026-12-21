
namespace LibraryManagementAPI.Models
{
    public class Borrowing
    {
        public int BorrowId { get; set; }

        public int MemberId { get; set; }

        public int BookId { get; set; }

        public DateTime BorrowDate { get; set; }

        public DateTime? ReturnDate { get; set; }

        public string Status { get; set; }

        public Book? Book { get; set; }

        public Member? Member { get; set; }
    }
}
