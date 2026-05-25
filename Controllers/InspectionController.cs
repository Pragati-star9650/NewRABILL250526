using Microsoft.AspNetCore.Mvc;
using RABillProject.Data;
using RABillProject.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RABillProject.Controllers
{
    public class InspectionController : Controller
    {
        private readonly AppDbContext _context;
        public InspectionController(AppDbContext context) { _context = context; }

        public IActionResult Index()
        {
            ViewBag.WorkOrders = _context.WorkOrders.OrderByDescending(w => w.Id).Take(50).ToList();
            var entries = _context.InspectionEntries.OrderByDescending(e => e.Date).Take(100).ToList();
            return View(entries);
        }

        [HttpPost]
        public async Task<IActionResult> Create(int workOrderId, int workOrderSectionId, DateTime date, string inspector, string status, decimal progressPercent, string notes)
        {
            var e = new InspectionEntry
            {
                WorkOrderId = workOrderId,
                WorkOrderSectionId = workOrderSectionId,
                Date = date,
                Inspector = inspector ?? "",
                Status = status ?? "Pending",
                ProgressPercent = progressPercent,
                Notes = notes ?? ""
            };
            _context.InspectionEntries.Add(e);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
