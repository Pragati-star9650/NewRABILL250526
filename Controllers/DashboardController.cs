using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RABillProject.Data;

namespace RABillProject.Controllers
{
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.TotalProperties = _context.PropertyTypes.Count();
            ViewBag.TotalWorkOrders = _context.WorkOrders.Count();
            ViewBag.TotalWorkStatus = _context.PropertyWorkStatus.Count();

            ViewBag.RecentWorkOrders = _context.WorkOrders
                .Select(x => new
                {
                    x.Id,
                    PropertyName = x.Project,
                    Status = "Active"
                })
                .Take(5)
                .ToList();

            return View();
        }
    }
    }

