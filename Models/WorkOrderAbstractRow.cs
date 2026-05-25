using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RABillProject.Models
{
    public class WorkOrderAbstractRow
    {
        public int Id { get; set; }

        public int WorkOrderId { get; set; }

        /// <summary>detail | group | section | item</summary>
        public string RowType { get; set; } = "detail";

        public int SortOrder { get; set; }

        [Required]
        public string Description { get; set; } = string.Empty;

        public decimal BreakupPercent { get; set; }

        public string Unit { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Qty { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Rate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PrevBillQty { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ThisBillQty { get; set; }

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
