namespace RABillProject.Models
{
    /// <summary>
    /// Module-level permission for a user.
    /// Admin always has full access — this table covers non-admin users only.
    /// </summary>
    public class UserPermission
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }

        // Module name: "WorkOrder" | "Abstract" | "PropertyWorkStatus" |
        //              "Dashboard" | "Master" | "Inspection" | "Job"
        public string Module { get; set; } = string.Empty;

        public bool CanView   { get; set; } = false;
        public bool CanEdit   { get; set; } = false;
        public bool CanDelete { get; set; } = false;

        public DateTime GrantedAt { get; set; } = DateTime.Now;
        public string   GrantedBy { get; set; } = string.Empty;
    }

    /// <summary>Well-known module keys used throughout the app.</summary>
    public static class Modules
    {
        public const string Dashboard          = "Dashboard";
        public const string WorkOrder          = "WorkOrder";
        public const string Abstract           = "Abstract";
        public const string PropertyWorkStatus = "PropertyWorkStatus";
        public const string Master             = "Master";
        public const string Inspection         = "Inspection";
        public const string Job                = "Job";

        public static readonly string[] All =
        [
            Dashboard, WorkOrder, Abstract, PropertyWorkStatus, Master, Inspection, Job
        ];

        public static readonly Dictionary<string, string> Labels = new()
        {
            [Dashboard]          = "Dashboard",
            [WorkOrder]          = "Work Order (RA Bill)",
            [Abstract]           = "Abstract",
            [PropertyWorkStatus] = "Property Work Status",
            [Master]             = "Master Data",
            [Inspection]         = "Inspection",
            [Job]                = "Job / Task",
        };

        public static readonly Dictionary<string, string> Icons = new()
        {
            [Dashboard]          = "bi-speedometer2",
            [WorkOrder]          = "bi-file-earmark-ruled",
            [Abstract]           = "bi-table",
            [PropertyWorkStatus] = "bi-building-check",
            [Master]             = "bi-database-gear",
            [Inspection]         = "bi-clipboard-check",
            [Job]                = "bi-briefcase",
        };
    }
}
