using System.ComponentModel.DataAnnotations.Schema;

namespace RABillProject.Models
{
    public class WorkOrder
    {
        public int Id { get; set; }
        public string Client { get; set; } = string.Empty;
        public string Project { get; set; } = string.Empty;
        public string ScopeOfWork { get; set; } = string.Empty;
        public string WorkOrderNo { get; set; } = string.Empty;
        public string Contractor { get; set; } = string.Empty;

        // ── Added for Work Orders list / overlay panel ──
        public string BillNo { get; set; } = string.Empty;
        public string BillPeriod { get; set; } = string.Empty;
        public DateTime? Date { get; set; }

        /// <summary>Open | Closed | Cancelled</summary>
        public string Status { get; set; } = "Open";

        /// <summary>True only after the user explicitly saves the Abstract (not just pre-loaded)</summary>
        [NotMapped]
        public bool IsAbstractSaved { get; set; } = false;

        // ── Financial fields saved from overlay panel ──
        public decimal? GstRate { get; set; }
        public decimal? TdsRate { get; set; }
        public decimal? OtherDeduction { get; set; }
        public decimal? Hold { get; set; }
    }
}
