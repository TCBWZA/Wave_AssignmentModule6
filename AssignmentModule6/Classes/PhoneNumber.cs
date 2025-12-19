using System.ComponentModel.DataAnnotations;

namespace AssignmentModule6.Classes
{
    public class PhoneNumber
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "CustomerId is required.")]
        [Range(0, int.MaxValue, ErrorMessage = "CustomerID must be greater than or equal zero.")]
        public long CustomerId { get; set; }
        [RegularExpression("^(Mobile|Work|DirectDial)$", ErrorMessage = "Type must be Mobile, Work, or DirectDial.")]
        public string? Type { get; set; }
        public string? Number { get; set; }
        public PhoneNumber() { }
    }
}
