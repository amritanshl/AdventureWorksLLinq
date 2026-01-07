using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdventureWorksLLinq.Models
{
    [Table("CallLog", Schema = "SalesLT")]
    public class CallLogs
    {
        [Key]
        public int CallId { get; set; }
        public DateTime CallTime { get; set; }
        public string SalesPerson { get; set; } = null!;
        public int CustomerId { get; set; }
        public string PhoneNumber { get; set; } = null!;
        public string? Notes { get; set; }
    }
}