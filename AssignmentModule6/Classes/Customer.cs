using AssignmentModule6;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace AssignmentModule6.Classes
{
    public class Customer
    {
        [Required(ErrorMessage = "Id is required.")]
        [Range(0, long.MaxValue, ErrorMessage = "Id must be greater than or equal zero.")]
        public long Id { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public List<Invoice>? Invoices { get; set; } = new List<Invoice>();
        public decimal Balance => Invoices?.Sum(i => i.Amount) ?? 0;
        public List<PhoneNumber>? PhoneNumbers { get; set; } = new List<PhoneNumber>();

    }
}
