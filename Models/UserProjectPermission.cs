namespace RABillProject.Models
{
    /// <summary>
    /// Per-project module permissions.
    /// Admin always has full access. This covers non-admin users only.
    /// </summary>
    public class UserProjectPermission
    {
        public int Id { get; set; }

        public int UserId      { get; set; }
        public User? User      { get; set; }

        public int WorkOrderId       { get; set; }
        public WorkOrder? WorkOrder  { get; set; }

        // Module: "WorkOrder" | "Abstract" | "PropertyWorkStatus" | "Inspection" | "Job"
        public string Module    { get; set; } = string.Empty;

        public bool CanView     { get; set; } = false;
        public bool CanEdit     { get; set; } = false;
        public bool CanDelete   { get; set; } = false;

        public DateTime GrantedAt { get; set; } = DateTime.Now;
        public string   GrantedBy { get; set; } = string.Empty;
    }

    /// <summary>Modules that are project-specific vs global.</summary>
    public static class ModuleGroups
    {
        /// <summary>Modules tied to a specific project/WorkOrder.</summary>
        public static readonly string[] ProjectModules =
        [
            Modules.WorkOrder,
            Modules.Abstract,
            Modules.PropertyWorkStatus,
            Modules.Inspection,
            Modules.Job
        ];

        /// <summary>Modules that are app-wide (not project-specific).</summary>
        public static readonly string[] GlobalModules =
        [
            Modules.Dashboard,
            Modules.Master
        ];
    }
}
