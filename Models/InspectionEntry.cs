using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace RABillProject.Models
{
    public class InspectionEntry
    {
        public int Id { get; set; }
        public int WorkOrderId { get; set; }
        public int WorkOrderSectionId { get; set; }
        public DateTime Date { get; set; }
        public string Inspector { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";
        [Column(TypeName = "decimal(5,2)")]
        public decimal ProgressPercent { get; set; }
        public string Notes { get; set; } = string.Empty;
    }
}
