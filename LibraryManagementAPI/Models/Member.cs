
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementAPI.Models
{
    public class Member
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Phone]
        [StringLength(15)]
        public string? Phone { get; set; }

        public ICollection<Borrowing> Borrowings { get; set; }
            = new List<Borrowing>();
    }
}
