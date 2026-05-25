namespace RABillProject.Models
{
    public class WorkOrderSection
    {
        public int Id { get; set; }
        public int WorkOrderGroupId { get; set; }
        public string Name { get; set; } = string.Empty; // Supply, Installation, Delivery, Handover
        public decimal BreakupPercent { get; set; } // optional: percent of item rate
    }
}
