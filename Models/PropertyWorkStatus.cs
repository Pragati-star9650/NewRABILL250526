namespace RABillProject.Models
{
    public class PropertyWorkStatus
    {
        public int Id { get; set; }

        // ── Tracking fields ──────────────────────────────────────
        public string? ActivityType { get; set; }  // "kitchen" | "wardrobe"
        public string? PropertyTypeLabel { get; set; }  // "Studio" | "1.5 BHK" | "2 BHK" …
        public int? WorkOrderId { get; set; }  // FK to WorkOrders (nullable)

        // ── Row data ─────────────────────────────────────────────
        public int SNo { get; set; }
        public string? Floor { get; set; }
        public string? Apartment { get; set; }
        public string? BHK { get; set; }
        public string? Remark { get; set; }  // wardrobe remark

        // ── Kitchen / Wardrobe columns (reused for both) ─────────
        public int LowerCarcase { get; set; }   // W1 Carcase  (wardrobe)
        public int LowerShutter { get; set; }   // W1 Shutter  (wardrobe)
        public int UpperCarcase { get; set; }   // W2 Carcase  (wardrobe)
        public int UpperShutter { get; set; }   // W2 Shutter  (wardrobe)
        public int Hinges { get; set; }
        public int Channel { get; set; }
        public int Stone { get; set; }   // Filler      (wardrobe)
        public int Apoxy { get; set; }   // Handel      (wardrobe)
        public int Poll { get; set; }
        public int Skirting { get; set; }
        public int Profile { get; set; }
    }
}
