using System.ComponentModel.DataAnnotations;

namespace InvoiceApplication.Models
{
    public class InvoiceDto
    {
        [Required]
        public string Number { get; set; } = "";
        [Required]
        public string Status { get; set; } = "";
        public DateOnly IssueDate { get; set; }
        public DateOnly DueDate { get; set; }


        //service details
        [Required]
        public string Service { get; set; } = "";
        [Required,Display(Name ="Unit Price")]
        public decimal UnitPrice { get; set; }
        [Required]
        public int Quantity { get; set; }

        //client details
        [Required, Display(Name="Client Name")]
        public string ClientName { get; set; } = "";
        [Required, EmailAddress]
        public string Email { get; set; } = "";
        [Required, Phone]
        public string Phone { get; set; } = "";
        [Required]
        public string ?Address { get; set; } 
    }
}
