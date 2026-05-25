using System.ComponentModel.DataAnnotations.Schema;

namespace RABillProject.Models
{
    /// <summary>Simple line-item rows stored for the Work Order create/edit overlay.</summary>
    public class WorkOrderItem
    {
        public int Id { get; set; }

        /// <summary>FK back to the parent Work Order.</summary>
        public int WorkOrderId { get; set; }

        /// <summary>Display order inside the work order.</summary>
        public int SortOrder { get; set; }

        public string PropType { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Unit { get; set; } = "Nos.";

        [Column(TypeName = "decimal(18,2)")]
        public decimal Qty { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Rate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal BreakupPercent { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PrevBillQty { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ThisBillQty { get; set; }

        [NotMapped]
        public decimal Total => Qty * Rate;
    }
}
