using System;
using System.ComponentModel.DataAnnotations;
namespace LoanApi.Models
{
    public class LoanRequest
    {
        [Required, StringLength(100)]
        public string CustomerName { get; set; }
        [Required, EmailAddress, StringLength(150)]
        public string Email { get; set; }
        [Range(typeof(decimal), "0.01", "1000000")]
        public decimal Amount { get; set; }
        [Range(1, 360)]
        public int TermMonths { get; set; }
        [Required, RegularExpression("^(Pending|Approved|Rejected)$")]
        public string Status { get; set; }
    }
    public class LoanApplication : LoanRequest
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
