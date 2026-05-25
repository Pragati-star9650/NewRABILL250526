using System.ComponentModel.DataAnnotations.Schema;

namespace RABillProject.Models
{
    public class WorkOrderLine
    {
        public int Id { get; set; }
        public int WorkOrderSectionId { get; set; }

        public string Description { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Qty { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Rate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PrevBillQty { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ThisBillQty { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal BreakupPercent { get; set; }

        [NotMapped]
        public decimal Amount => Qty * Rate;
        [NotMapped]
        public decimal CumulativeQty => PrevBillQty + ThisBillQty;
        [NotMapped]
        public decimal PrevBillAmount => PrevBillQty * Rate;
        [NotMapped]
        public decimal ThisBillAmount => ThisBillQty * Rate;
        [NotMapped]
        public decimal CumulativeAmount => PrevBillAmount + ThisBillAmount;
    }
}
