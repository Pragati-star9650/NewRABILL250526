namespace RABillProject.Models
{
    public class WorkStages
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public int Sequence { get; set; }   // % Complete

        public int WorkTypeId { get; set; }
        public int PropertyTypeId { get; set; }
        public int UnitTypeId { get; set; }
    }
}
