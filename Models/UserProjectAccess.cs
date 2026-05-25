namespace RABillProject.Models
{
    /// <summary>
    /// Controls which users can access which Work Orders (projects).
    /// Admin always has full access — this table is only for non-admin users.
    /// </summary>
    public class UserProjectAccess
    {
        public int Id { get; set; }

        // The user being granted access
        public int UserId { get; set; }
        public User? User { get; set; }

        // The Work Order (project) they can access
        public int WorkOrderId { get; set; }
        public WorkOrder? WorkOrder { get; set; }

        // Permission level
        public bool CanView   { get; set; } = true;
        public bool CanEdit   { get; set; } = false;

        // Audit
        public DateTime GrantedAt { get; set; } = DateTime.Now;
        public string GrantedBy  { get; set; } = string.Empty;
    }
}
