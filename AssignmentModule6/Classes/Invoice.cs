using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace AssignmentModule6.Classes
{
    public class Invoice
    {
        public long Id { get; set; }
        [Required(ErrorMessage = "InvoiceNumber is required.")]
        [RegularExpression(@"^INV.*", ErrorMessage = "InvoiceNumber must start with 'INV'.")]
        public string InvoiceNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "CustomerId is required.")]
        [Range(0, int.MaxValue, ErrorMessage = "CustomerId must be greater than or equal zero.")]
        public long CustomerId { get; set; }

        public DateTime InvoiceDate { get; set; }

        // [Range(typeof(decimal), "0.01", "79228162514264337593543950335", ErrorMessage = "Amount must be a positive value.")]
        public decimal Amount { get; set; }

        public Invoice() { }

    }
}
