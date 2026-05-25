using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RABillProject.Data;
using RABillProject.Models;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace RABillProject.Controllers
{
    public class JobController : Controller
    {
        private readonly AppDbContext _context;
        public JobController(AppDbContext context) { _context = context; }

        public IActionResult Index()
        {
            ViewBag.WorkOrders = _context.WorkOrders.OrderByDescending(w => w.Id).Take(50).ToList();
            var tasks = _context.JobTasks.OrderByDescending(t => t.Id).Take(50).ToList();
            return View(tasks);
        }

        [HttpPost]
        public async Task<IActionResult> Create(int workOrderId, int workOrderSectionId, string title, string assignedTo, decimal progressPercent, string status, string priority, DateTime startDate, DateTime dueDate, string remarks)
        {
            var t = new JobTask
            {
                WorkOrderId = workOrderId,
                WorkOrderSectionId = workOrderSectionId,
                Title = title ?? "",
                AssignedTo = assignedTo ?? "",
                ProgressPercent = progressPercent,
                Status = status ?? "Pending",
                Priority = priority ?? "Normal",
                StartDate = startDate,
                DueDate = dueDate,
                Remarks = remarks ?? ""
            };
            _context.JobTasks.Add(t);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
