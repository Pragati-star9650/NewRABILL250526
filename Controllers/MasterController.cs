using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RABillProject.Data;
using RABillProject.Models;
using RABillProject.Models.ViewModels;
using System.Collections.Generic;
using System.Linq;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Model;

namespace RABillProject.Controllers
{
    public class MasterController : Controller
    {
        private readonly AppDbContext _context;

        public MasterController(AppDbContext context)
        {
            _context = context;
        }

        // ===================== DASHBOARD =====================
        public IActionResult Index()
        {
            return View();
        }

        // ===================== PROPERTY TYPE =====================
        public IActionResult PropertyType()
        {
            var data = _context.PropertyTypes.ToList();
            return View(data);
        }

        [HttpPost]
        public IActionResult PropertyType(PropertyType model)
        {
            if (_context.PropertyTypes.Any(x => x.Name == model.Name))
            {
                TempData["Error"] = "Already exists!";
            }
            else
            {
                _context.PropertyTypes.Add(model);
                _context.SaveChanges();
                TempData["Success"] = "Added successfully!";
            }

            return RedirectToAction("PropertyType");
        }

        public IActionResult DeletePropertyType(int id)
        {
            var data = _context.PropertyTypes.Find(id);
            if (data != null)
            {
                _context.PropertyTypes.Remove(data);
                _context.SaveChanges();
                TempData["Success"] = "Deleted successfully!";
            }
            return RedirectToAction("PropertyType");
        }

        public IActionResult EditPropertyType(int id, string? name, string? activityType)
        {
            var data = _context.PropertyTypes.Find(id);
            if (data == null) return RedirectToAction("PropertyType");
            if (!string.IsNullOrEmpty(name))
            {
                data.Name = name.Trim();
                data.ActivityType = string.IsNullOrEmpty(activityType) ? "Kitchen" : activityType.Trim();
                _context.PropertyTypes.Update(data);
                _context.SaveChanges();
                TempData["Success"] = "Updated successfully!";
                return RedirectToAction("PropertyType");
            }
            return View(data);
        }

        [HttpPost]
        public IActionResult EditPropertyType(PropertyType model)
        {
            _context.PropertyTypes.Update(model);
            _context.SaveChanges();
            TempData["Success"] = "Updated successfully!";
            return RedirectToAction("PropertyType");
        }

        // ===================== PROPERTY WORK STATUS =====================
        public IActionResult PropertyWorkStatus()
        {
            return RedirectToAction("Index", "PropertyWorkStatus");
        }

        // ===================== WORK TYPE =====================
        public IActionResult WorkType()
        {
            var data = _context.WorkTypes.ToList();
            return View(data);
        }

        [HttpPost]
        public IActionResult WorkType(WorkType model)
        {
            _context.WorkTypes.Add(model);
            _context.SaveChanges();
            TempData["Success"] = "Added successfully!";
            return RedirectToAction("WorkType");
        }

        public IActionResult DeleteWorkType(int id)
        {
            var data = _context.WorkTypes.Find(id);
            if (data != null)
            {
                _context.WorkTypes.Remove(data);
                _context.SaveChanges();
                TempData["Success"] = "Deleted successfully!";
            }
            return RedirectToAction("WorkType");
        }

        public IActionResult EditWorkType(int id)
        {
            var data = _context.WorkTypes.Find(id);
            return View(data);
        }

        [HttpPost]
        public IActionResult EditWorkType(WorkType model)
        {
            _context.WorkTypes.Update(model);
            _context.SaveChanges();
            TempData["Success"] = "Updated successfully!";
            return RedirectToAction("WorkType");
        }

        // ===================== WORK STAGES =====================
        public IActionResult WorkStages()
        {
            ViewBag.WorkTypes = _context.WorkTypes.ToList();
            var data = _context.WorkStages.ToList();
            return View(data);
        }

        [HttpPost]
        public IActionResult WorkStages(WorkStages model)
        {
            _context.WorkStages.Add(model);
            _context.SaveChanges();
            TempData["Success"] = "Added successfully!";
            return RedirectToAction("WorkStages");
        }

        public IActionResult DeleteWorkStages(int id)
        {
            var data = _context.WorkStages.Find(id);
            if (data != null)
            {
                _context.WorkStages.Remove(data);
                _context.SaveChanges();
                TempData["Success"] = "Deleted successfully!";
            }
            return RedirectToAction("WorkStages");
        }

        public IActionResult EditWorkStages(int id)
        {
            var data = _context.WorkStages.Find(id);
            ViewBag.WorkTypes = _context.WorkTypes.ToList();
            return View(data);
        }

        [HttpPost]
        public IActionResult EditWorkStages(WorkStages model)
        {
            _context.WorkStages.Update(model);
            _context.SaveChanges();
            TempData["Success"] = "Updated successfully!";
            return RedirectToAction("WorkStages");
        }
        private void LoadDropdowns(PropertyWorkStatusVM model)
        {
            model.PropertyTypes = _context.PropertyTypes
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.Name
                }).ToList();
        }

        // ===================== AUTOCOMPLETE APIs =====================

        /// <summary>Returns all Property Types as JSON list for autocomplete.</summary>
        [HttpGet]
        public JsonResult GetPropertyTypes()
        {
            var list = _context.PropertyTypes
                .OrderBy(x => x.ActivityType).ThenBy(x => x.Name)
                .Select(x => new { x.Id, x.Name, x.ActivityType })
                .ToList();
            return Json(list);
        }

        /// <summary>Returns all Work Types as JSON list for autocomplete.</summary>
        [HttpGet]
        public JsonResult GetWorkTypes()
        {
            var list = _context.WorkTypes
                .OrderBy(x => x.Name)
                .Select(x => x.Name)
                .ToList();
            return Json(list);
        }

        /// <summary>Returns distinct clients from WorkOrders for autocomplete.</summary>
        [HttpGet]
        public JsonResult GetClients()
        {
            var list = _context.WorkOrders
                .Where(x => x.Client != null && x.Client != "")
                .Select(x => x.Client)
                .Distinct()
                .OrderBy(x => x)
                .ToList();
            return Json(list);
        }

        /// <summary>Returns distinct projects from WorkOrders for autocomplete.</summary>
        [HttpGet]
        public JsonResult GetProjects()
        {
            var list = _context.WorkOrders
                .Where(x => x.Project != null && x.Project != "")
                .Select(x => x.Project)
                .Distinct()
                .OrderBy(x => x)
                .ToList();
            return Json(list);
        }

        /// <summary>Returns distinct contractors from WorkOrders for autocomplete.</summary>
        [HttpGet]
        public JsonResult GetContractors()
        {
            var list = _context.WorkOrders
                .Where(x => x.Contractor != null && x.Contractor != "")
                .Select(x => x.Contractor)
                .Distinct()
                .OrderBy(x => x)
                .ToList();
            return Json(list);
        }

        /// <summary>Returns all Work Stages as JSON list for autocomplete/validation.</summary>
        [HttpGet]
        public JsonResult GetWorkStages()
        {
            var list = _context.WorkStages
                .OrderBy(x => x.Sequence)
                .Select(x => x.Name)
                .ToList();
            return Json(list);
        }

        /// <summary>Returns distinct scope of work entries from WorkOrders for autocomplete.</summary>
        [HttpGet]
        public JsonResult GetScopeList()
        {
            var list = _context.WorkOrders
                .Where(x => x.ScopeOfWork != null && x.ScopeOfWork != "")
                .Select(x => x.ScopeOfWork)
                .Distinct()
                .OrderBy(x => x)
                .ToList();
            return Json(list);
        }
    }
}