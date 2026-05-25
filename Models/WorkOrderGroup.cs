namespace RABillProject.Models
{
    public class WorkOrderGroup
    {
        public int Id { get; set; }
        public int WorkOrderId { get; set; }
        public string Name { get; set; } = string.Empty; // e.g., Studio, 1.5 BHK, 2 BHK, Wardrobe
        public string Category { get; set; } = string.Empty; // e.g., Kitchen, Wardrobe
        public string UnitType { get; set; } = string.Empty; // Nos., etc.
    }
}
