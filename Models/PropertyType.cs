namespace RABillProject.Models
{
    public class PropertyType
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        /// <summary>"Kitchen" or "Wardrobe"</summary>
        public string ActivityType { get; set; } = "Kitchen";
    }
}
