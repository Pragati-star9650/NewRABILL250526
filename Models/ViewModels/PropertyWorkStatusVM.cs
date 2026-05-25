using Microsoft.AspNetCore.Mvc.Rendering;

namespace RABillProject.Models.ViewModels
{
    public class PropertyWorkStatusVM
    {
        public string? Name { get; set; }

        public int? PropertyTypeId { get; set; }

        public List<SelectListItem>? PropertyTypes { get; set; }

        public string FloorName { get; set; } = string.Empty;
        public string ApartmentName { get; set; } = string.Empty;
        public string NoOfBHK { get; set; } = string.Empty;

        public List<Tab> Tabs { get; set; } = new List<Tab>();

        public List<DynamicFieldVM> Fields { get; set; } = new();   // ✅ FIXED
    }

    public class DynamicFieldVM
    {
        public string? FieldName { get; set; }
        public string? FieldValue { get; set; }

        public List<SubFieldVM> SubFields { get; set; } = new();   // ✅ FIXED
    }

    public class SubFieldVM
    {
        public string? SubFieldName { get; set; }
        public string? SubFieldValue { get; set; }
    }
}