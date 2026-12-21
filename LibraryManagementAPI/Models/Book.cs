
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementAPI.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int AuthorId { get; set; }

        [StringLength(100)]
        public string? Category { get; set; }

        [Range(1, 10000)]
        public int TotalCopies { get; set; }

        [Range(0, 10000)]
        public int AvailableCopies { get; set; }

        public Author? Author { get; set; }

        public ICollection<Borrowing> Borrowings { get; set; }
            = new List<Borrowing>();
    }
}
