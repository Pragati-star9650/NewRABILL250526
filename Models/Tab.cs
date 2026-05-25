namespace RABillProject.Models
{
    public class Tab
    {
        public int Id { get; set; }

        public string TabName { get; set; } = string.Empty;

        public string TabKey { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public int DisplayOrder { get; set; }

        public int CompanyId { get; set; }
    }
}