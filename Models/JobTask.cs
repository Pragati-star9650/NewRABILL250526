using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace RABillProject.Models
{
    public class JobTask
    {
        public int Id { get; set; }
        public int WorkOrderId { get; set; }
        public int WorkOrderSectionId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string AssignedTo { get; set; } = string.Empty;
        [Column(TypeName = "decimal(5,2)")]
        public decimal ProgressPercent { get; set; }
        public string Status { get; set; } = "Pending";
        public string Priority { get; set; } = "Normal";
        public DateTime StartDate { get; set; }
        public DateTime DueDate { get; set; }
        public string Remarks { get; set; } = string.Empty;
    }
}
