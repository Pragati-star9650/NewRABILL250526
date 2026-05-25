using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RABillProject.Data;
using RABillProject.Models;
using RABillProject.Models.ViewModels;

namespace RABillProject.Controllers
{
    public class PropertyWorkStatusController : Controller
    {
        private readonly AppDbContext _context;
        public PropertyWorkStatusController(AppDbContext context) { _context = context; }

        private bool IsLoggedIn() => !string.IsNullOrEmpty(HttpContext.Session.GetString("UserRole"));

        public IActionResult List() => View();

        [HttpGet]
        public IActionResult GetPWSList()
        {
            // Only show WOs whose abstract has at least one section AND one detail row
            // (meaning the abstract is properly filled with stages and breakdown items)
            var woIdsReady = _context.WorkOrderAbstractRows
                .Where(r => r.RowType == "section" || r.RowType == "detail")
                .GroupBy(r => r.WorkOrderId)
                .Where(g => g.Any(r => r.RowType == "section") && g.Any(r => r.RowType == "detail"))
                .Select(g => g.Key)
                .ToList();

            var wos = _context.WorkOrders
                .Where(w => w.Status != "Cancelled" && w.Status != "Canceled"
                         && woIdsReady.Contains(w.Id))
                .OrderByDescending(w => w.Id)
                .Select(w => new {
                    w.Id, w.WorkOrderNo, w.Client, w.Project,
                    w.ScopeOfWork, w.Contractor, w.Status,
                    Date = w.Date.HasValue ? w.Date.Value.ToString("dd-MM-yy") : "—",
                    HasPWS = _context.PropertyWorkStatus.Any(p => p.WorkOrderId == w.Id)
                }).ToList();
            return Json(wos);
        }

        public IActionResult Index(int? woId)
        {
            ViewBag.WoId = woId ?? 0;
            var companyId = HttpContext.Session.GetInt32("CompanyId")
                         ?? _context.Companies.Select(x => x.Id).FirstOrDefault();

            var tabs = _context.Tabs
                .Where(x => x.CompanyId == companyId && x.IsActive)
                .OrderBy(x => x.DisplayOrder).ToList();

            return View(new PropertyWorkStatusVM { Tabs = tabs });
        }

        // ── GET WORK ORDERS WITH ABSTRACTS (for PWS dropdown) ────
        [HttpGet]
        public IActionResult GetWorkOrders()
        {
            try
            {
                var orders = _context.WorkOrders
                    .Where(w => _context.WorkOrderAbstractRows.Any(r => r.WorkOrderId == w.Id && r.RowType == "section"))
                    .OrderByDescending(w => w.Id)
                    .Select(w => new {
                        w.Id,
                        w.WorkOrderNo,
                        w.Client,
                        w.Project,
                        w.ScopeOfWork,
                        w.Contractor,
                        w.BillNo,
                        w.Status
                    })
                    .ToList();
                return Json(orders);
            }
            catch (Exception)
            {
                // Fallback before migration runs
                var woIdsWithAbstract = _context.WorkOrderAbstractRows
                    .Select(a => a.WorkOrderId).Distinct().ToList();

                var orders = _context.WorkOrders
                    .Where(w => woIdsWithAbstract.Contains(w.Id))
                    .OrderByDescending(w => w.Id)
                    .Select(w => new {
                        w.Id,
                        w.WorkOrderNo,
                        w.Client,
                        w.Project,
                        w.ScopeOfWork,
                        w.Contractor,
                        w.BillNo,
                        w.Status
                    })
                    .ToList();
                return Json(orders);
            }
        }


        // ── GET abstract info for a WO: which activity types and property types have abstract rows ──
        [HttpGet]
        public IActionResult GetAbstractInfo(int workOrderId)
        {
            // Group rows in the abstract hold the property type label as their Description
            // RowType = 'group' → property type block (e.g. "Studio", "1.5 BHK")
            // RowType = 'main'  → scope row whose Description contains "kitchen" or "wardrobe"
            var rows = _context.WorkOrderAbstractRows
                .Where(r => r.WorkOrderId == workOrderId)
                .OrderBy(r => r.SortOrder)
                .Select(r => new { r.RowType, r.Description })
                .ToList();

            // Collect property type labels from group rows in order
            var propertyTypes = rows
                .Where(r => r.RowType == "group")
                .Select(r => r.Description.Trim())
                .Where(d => !string.IsNullOrEmpty(d))
                .Distinct()
                .ToList();

            // Detect activity types from main/section descriptions (keywords: kitchen, wardrobe/ward)
            var hasKitchen  = rows.Any(r => (r.RowType == "main" || r.RowType == "section")
                                          && r.Description.ToLower().Contains("kitchen"));
            var hasWardrobe = rows.Any(r => (r.RowType == "main" || r.RowType == "section")
                                          && (r.Description.ToLower().Contains("wardrobe")
                                           || r.Description.ToLower().Contains("ward")));

            // Also check GROUP rows — Ward property types (StudioWard, 1.5 Ward, 2 Ward)
            // are stored as group row descriptions, not in main/section text
            if (!hasWardrobe)
                hasWardrobe = rows.Any(r => r.RowType == "group"
                                         && (r.Description.ToLower().Contains("ward")
                                          || r.Description.ToLower().Contains("wardrobe")));

            if (!hasKitchen)
                hasKitchen = rows.Any(r => r.RowType == "group"
                                        && !r.Description.ToLower().Contains("ward")
                                        && !r.Description.ToLower().Contains("wardrobe")
                                        && !string.IsNullOrWhiteSpace(r.Description));

            var hasSections = rows.Any(r => r.RowType == "section");
            var hasAnyRows  = rows.Any();

            // If sections exist but no keyword found → default Kitchen
            if (hasSections && !hasKitchen && !hasWardrobe) hasKitchen = true;

            // If only main/group rows (no sections yet) → still show Kitchen so WO is accessible
            if (!hasSections && hasAnyRows && !hasKitchen && !hasWardrobe) hasKitchen = true;

            // Only completely hide if there are literally no abstract rows at all
            if (!hasAnyRows) { hasKitchen = false; hasWardrobe = false; }

            return Json(new
            {
                propertyTypes,                                                            // all (for backwards compat)
                kitchenPropertyTypes  = propertyTypes.Where(t => !t.ToLower().Contains("ward")).ToList(),
                wardrobePropertyTypes = propertyTypes.Where(t =>  t.ToLower().Contains("ward")).ToList(),
                hasKitchen,
                hasWardrobe
            });
        }

        // ── SAVE rows for a specific activity + property type + WO ─
        [HttpPost]
        public IActionResult SaveActivity([FromBody] SaveActivityRequest req)
        {
            if (req == null) return BadRequest();

            var existing = _context.PropertyWorkStatus
                .Where(x => x.ActivityType == req.ActivityType
                          && x.PropertyTypeLabel == req.PropertyTypeLabel
                          && x.WorkOrderId == req.WorkOrderId)
                .ToList();

            _context.PropertyWorkStatus.RemoveRange(existing);
            if (req.Rows != null) _context.PropertyWorkStatus.AddRange(req.Rows);
            _context.SaveChanges();
            return Json(new { success = true });
        }

        // ── GET rows for a specific activity + property type + WO ──
        [HttpGet]
        public IActionResult GetActivity(string activityType, string propertyTypeLabel, int? workOrderId)
        {
            var data = _context.PropertyWorkStatus
                .Where(x => x.ActivityType == activityType
                          && x.PropertyTypeLabel == propertyTypeLabel
                          && x.WorkOrderId == workOrderId)
                .OrderBy(x => x.SNo)
                .ToList();
            return Json(data);
        }

        // ── Legacy endpoints (kept for backward compat) ─────────
        [HttpPost]
        public IActionResult Save([FromBody] List<PropertyWorkStatus> data)
        {
            _context.PropertyWorkStatus.RemoveRange(_context.PropertyWorkStatus);
            if (data != null) _context.PropertyWorkStatus.AddRange(data);
            _context.SaveChanges();
            return Json(new { success = true });
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Json(_context.PropertyWorkStatus.ToList());
        }
    }

    // ── Request DTO ────────────────────────────────────────────────
    public class SaveActivityRequest
    {
        public string? ActivityType { get; set; }
        public string? PropertyTypeLabel { get; set; }
        public int? WorkOrderId { get; set; }
        public List<PropertyWorkStatus>? Rows { get; set; }
    }
}
