using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RABillProject.Data;
using RABillProject.Helpers;
using RABillProject.Models;

namespace RABillProject.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        public AdminController(AppDbContext context) { _context = context; }

        private bool IsLoggedIn() => !string.IsNullOrEmpty(HttpContext.Session.GetString("UserRole"));
        private bool IsAdmin()    => HttpContext.Session.GetString("UserRole") == "Admin";

        // ═══ LOGIN ═══════════════════════════════════════════════════════════

        [HttpGet]
        public IActionResult Login()
        {
            if (IsLoggedIn()) return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string Username, string Password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Username == Username && u.Password == Password);
            if (user == null) { ViewBag.Error = "Invalid username or password."; return View(); }

            HttpContext.Session.SetString("UserRole", user.Role);
            HttpContext.Session.SetString("Username", user.Username);
            HttpContext.Session.SetInt32("UserId", user.Id);

            // Load module permissions into session for non-admin users
            if (user.Role != "Admin")
            {
                var perms = _context.UserPermissions.Where(p => p.UserId == user.Id).ToList();
                PermHelper.LoadIntoSession(HttpContext.Session, perms);
            }

            if (HttpContext.Session.GetInt32("CompanyId") == null)
            {
                var first = _context.Companies.OrderBy(c => c.Id).FirstOrDefault();
                if (first != null) HttpContext.Session.SetInt32("CompanyId", first.Id);
            }

            return RedirectToAction("Index", "Home");
        }

        // ═══ LOGOUT ══════════════════════════════════════════════════════════

        public IActionResult Logout() { HttpContext.Session.Clear(); return RedirectToAction("Login"); }

        // ═══ SIGNUP (Admin only) ═════════════════════════════════════════════

        [HttpGet]
        public IActionResult Signup()
        {
            if (!IsAdmin()) { TempData["Error"] = "Only administrators can create accounts."; return RedirectToAction("Login"); }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Signup(string FirstName, string LastName, string Username,
                                    string Email, string Role, string Password, string ConfirmPassword)
        {
            if (!IsAdmin()) { TempData["Error"] = "Only administrators can create accounts."; return RedirectToAction("Login"); }
            if (Password != ConfirmPassword)      { ViewBag.Error = "Passwords do not match."; return View(); }
            if (_context.Users.Any(u => u.Username == Username)) { ViewBag.Error = "Username already exists."; return View(); }

            _context.Users.Add(new User { Username = Username, Password = Password, Role = Role });
            _context.SaveChanges();
            ViewBag.Success = $"Account '{Username}' created successfully!";
            return View();
        }

        // ═══ COMPANY ═════════════════════════════════════════════════════════

        public IActionResult SelectCompany()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login");
            if (!IsAdmin())    return RedirectToAction("Index", "Home");
            return View(_context.Companies.ToList());
        }

        [HttpPost]
        public IActionResult SelectCompany(int companyId)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login");
            HttpContext.Session.SetInt32("CompanyId", companyId);
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public IActionResult CreateCompany(string CompanyName)
        {
            if (!IsAdmin()) return RedirectToAction("Login");
            if (_context.Companies.Any(x => x.CompanyName == CompanyName))
            { TempData["Error"] = "Company already exists!"; return RedirectToAction("SelectCompany"); }
            _context.Companies.Add(new Company { CompanyName = CompanyName });
            _context.SaveChanges();
            TempData["Success"] = "Company added.";
            return RedirectToAction("SelectCompany");
        }

        // ═══ ADMIN PANEL INDEX ════════════════════════════════════════════════

        public IActionResult Index()
        {
            if (!IsAdmin()) return RedirectToAction("Login");
            var companyId = HttpContext.Session.GetInt32("CompanyId");
            if (companyId == null) return RedirectToAction("SelectCompany");

            ViewBag.CompanyName = _context.Companies.FirstOrDefault(x => x.Id == companyId)?.CompanyName;
            ViewBag.Users       = _context.Users.OrderBy(u => u.Username).ToList();
            ViewBag.Permissions = _context.UserPermissions.Include(p => p.User).ToList();
            ViewBag.WorkOrders  = _context.WorkOrders.OrderBy(w => w.WorkOrderNo).ToList();
            ViewBag.Companies   = _context.Companies.OrderBy(c => c.CompanyName).ToList();

            return View();
        }

        // ═══ USER MANAGEMENT ═════════════════════════════════════════════════

        [HttpPost]
        public IActionResult DeleteUser(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login");
            if (id == (HttpContext.Session.GetInt32("UserId") ?? 0))
            { TempData["Error"] = "You cannot delete your own account."; return RedirectToAction("Index"); }

            var user = _context.Users.Find(id);
            if (user != null)
            {
                _context.UserPermissions.RemoveRange(_context.UserPermissions.Where(p => p.UserId == id));
                _context.UserProjectAccess.RemoveRange(_context.UserProjectAccess.Where(a => a.UserId == id));
                _context.Users.Remove(user);
                _context.SaveChanges();
                TempData["Success"] = $"User '{user.Username}' deleted.";
            }
            return RedirectToAction("Index");
        }

        // ═══ MODULE PERMISSIONS ═══════════════════════════════════════════════

        [HttpPost]
        public IActionResult SetPermission(int userId, string module, bool canView, bool canEdit, bool canDelete)
        {
            if (!IsAdmin()) return Json(new { ok = false, msg = "Not authorized" });
            if (!Modules.All.Contains(module)) return Json(new { ok = false, msg = "Unknown module" });

            var admin = HttpContext.Session.GetString("Username") ?? "admin";
            var ex    = _context.UserPermissions.FirstOrDefault(p => p.UserId == userId && p.Module == module);

            if (ex != null)
            { ex.CanView = canView; ex.CanEdit = canEdit; ex.CanDelete = canDelete; ex.GrantedAt = DateTime.Now; ex.GrantedBy = admin; }
            else
            _context.UserPermissions.Add(new UserPermission
            {
                UserId = userId, Module = module,
                CanView = canView, CanEdit = canEdit, CanDelete = canDelete,
                GrantedAt = DateTime.Now, GrantedBy = admin
            });

            _context.SaveChanges();
            return Json(new { ok = true });
        }

        [HttpPost]
        public IActionResult GrantAllModules(int userId)
        {
            if (!IsAdmin()) return RedirectToAction("Index");
            var admin = HttpContext.Session.GetString("Username") ?? "admin";
            foreach (var mod in Modules.All)
            {
                var ex = _context.UserPermissions.FirstOrDefault(p => p.UserId == userId && p.Module == mod);
                if (ex == null) _context.UserPermissions.Add(new UserPermission
                { UserId = userId, Module = mod, CanView = true, CanEdit = true, CanDelete = true, GrantedAt = DateTime.Now, GrantedBy = admin });
                else { ex.CanView = true; ex.CanEdit = true; ex.CanDelete = true; }
            }
            _context.SaveChanges();
            TempData["Success"] = "Full access granted to all modules.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult RevokeAllModules(int userId)
        {
            if (!IsAdmin()) return RedirectToAction("Index");
            _context.UserPermissions.RemoveRange(_context.UserPermissions.Where(p => p.UserId == userId));
            _context.SaveChanges();
            TempData["Success"] = "All module permissions revoked.";
            return RedirectToAction("Index");
        }

        // ═══ PROJECT PERMISSIONS (per WorkOrder) ══════════════════════════════

        [HttpGet]
        public IActionResult GetProjectPermissions(int workOrderId)
        {
            if (!IsAdmin()) return Json(new { ok = false });
            var users = _context.Users.Where(u => u.Role != "Admin").OrderBy(u => u.Username).ToList();
            var perms = _context.UserProjectPermissions.Where(p => p.WorkOrderId == workOrderId).ToList();
            // Only RA Bill modules shown in the authorization card
            var raBillModules = new[] { "WorkOrder", "Abstract", "PropertyWorkStatus" };

            var result = users.Select(u => new {
                userId   = u.Id,
                username = u.Username,
                role     = u.Role,
                modules  = raBillModules.Select(m => {
                    var p = perms.FirstOrDefault(x => x.UserId == u.Id && x.Module == m);
                    return new { module = m, canView = p?.CanView ?? false, canEdit = p?.CanEdit ?? false, canDelete = p?.CanDelete ?? false };
                }).ToList()
            }).ToList();
            return Json(new { ok = true, users = result, modules = ModuleGroups.ProjectModules });
        }

        [HttpPost]
        public IActionResult SetProjectPermission(int userId, int workOrderId, string module,
                                                   bool canView, bool canEdit, bool canDelete)
        {
            if (!IsAdmin()) return Json(new { ok = false, msg = "Not authorized" });
            var admin = HttpContext.Session.GetString("Username") ?? "admin";
            var ex = _context.UserProjectPermissions
                .FirstOrDefault(p => p.UserId == userId && p.WorkOrderId == workOrderId && p.Module == module);
            if (ex != null)
            { ex.CanView = canView; ex.CanEdit = canEdit; ex.CanDelete = canDelete; ex.GrantedAt = DateTime.Now; ex.GrantedBy = admin; }
            else _context.UserProjectPermissions.Add(new UserProjectPermission
            { UserId = userId, WorkOrderId = workOrderId, Module = module, CanView = canView, CanEdit = canEdit, CanDelete = canDelete, GrantedAt = DateTime.Now, GrantedBy = admin });
            _context.SaveChanges();
            return Json(new { ok = true });
        }

        [HttpPost]
        public IActionResult GrantAllProjectAccess(int userId, int workOrderId)
        {
            if (!IsAdmin()) return Json(new { ok = false });
            var admin = HttpContext.Session.GetString("Username") ?? "admin";
            foreach (var mod in ModuleGroups.ProjectModules)
            {
                var ex = _context.UserProjectPermissions
                    .FirstOrDefault(p => p.UserId == userId && p.WorkOrderId == workOrderId && p.Module == mod);
                if (ex == null) _context.UserProjectPermissions.Add(new UserProjectPermission
                { UserId = userId, WorkOrderId = workOrderId, Module = mod, CanView = true, CanEdit = true, CanDelete = true, GrantedAt = DateTime.Now, GrantedBy = admin });
                else { ex.CanView = true; ex.CanEdit = true; ex.CanDelete = true; }
            }
            _context.SaveChanges();
            return Json(new { ok = true });
        }

        [HttpPost]
        public IActionResult RevokeAllProjectAccess(int userId, int workOrderId)
        {
            if (!IsAdmin()) return Json(new { ok = false });
            _context.UserProjectPermissions.RemoveRange(
                _context.UserProjectPermissions.Where(p => p.UserId == userId && p.WorkOrderId == workOrderId));
            _context.SaveChanges();
            return Json(new { ok = true });
        }

        [HttpPost]
        public IActionResult GrantAccess(int userId, int workOrderId, bool canEdit)
        {
            if (!IsAdmin()) return Json(new { ok = false });
            var admin = HttpContext.Session.GetString("Username") ?? "admin";
            var ex = _context.UserProjectAccess.FirstOrDefault(a => a.UserId == userId && a.WorkOrderId == workOrderId);
            if (ex != null) { ex.CanEdit = canEdit; ex.GrantedAt = DateTime.Now; }
            else _context.UserProjectAccess.Add(new UserProjectAccess
            { UserId = userId, WorkOrderId = workOrderId, CanView = true, CanEdit = canEdit, GrantedAt = DateTime.Now, GrantedBy = admin });
            _context.SaveChanges();
            return Json(new { ok = true });
        }

        [HttpPost]
        public IActionResult RevokeAccess(int userId, int workOrderId)
        {
            if (!IsAdmin()) return Json(new { ok = false });
            var g = _context.UserProjectAccess.FirstOrDefault(a => a.UserId == userId && a.WorkOrderId == workOrderId);
            if (g != null) { _context.UserProjectAccess.Remove(g); _context.SaveChanges(); }
            return Json(new { ok = true });
        }

        [HttpPost]
        public IActionResult GrantAllAccess(int userId, bool canEdit)
        {
            if (!IsAdmin()) return RedirectToAction("Index");
            var admin = HttpContext.Session.GetString("Username") ?? "admin";
            foreach (var wo in _context.WorkOrders.ToList())
            {
                var ex = _context.UserProjectAccess.FirstOrDefault(a => a.UserId == userId && a.WorkOrderId == wo.Id);
                if (ex == null) _context.UserProjectAccess.Add(new UserProjectAccess
                { UserId = userId, WorkOrderId = wo.Id, CanView = true, CanEdit = canEdit, GrantedAt = DateTime.Now, GrantedBy = admin });
                else ex.CanEdit = canEdit;
            }
            _context.SaveChanges();
            TempData["Success"] = "Full WO access granted.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult RevokeAllAccess(int userId)
        {
            if (!IsAdmin()) return RedirectToAction("Index");
            _context.UserProjectAccess.RemoveRange(_context.UserProjectAccess.Where(a => a.UserId == userId));
            _context.SaveChanges();
            TempData["Success"] = "All WO access revoked.";
            return RedirectToAction("Index");
        }

        // ═══ TABS (used by project pages, not shown in admin panel) ══════════

        public IActionResult AddTab()  { if (!IsAdmin()) return RedirectToAction("Login"); return View(); }

        [HttpPost]
        public IActionResult AddTab(Tab tab)
        {
            if (!IsAdmin()) return RedirectToAction("Login");
            var companyId = HttpContext.Session.GetInt32("CompanyId");
            if (companyId == null) return RedirectToAction("SelectCompany");
            tab.CompanyId    = companyId.Value;
            tab.DisplayOrder = _context.Tabs.Count(x => x.CompanyId == companyId) + 1;
            _context.Tabs.Add(tab); _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult EditTab(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login");
            var companyId = HttpContext.Session.GetInt32("CompanyId");
            var tab = _context.Tabs.FirstOrDefault(x => x.Id == id && x.CompanyId == companyId);
            if (tab == null) return NotFound();
            return View(tab);
        }

        [HttpPost]
        public IActionResult EditTab(Tab tab)
        {
            if (!IsAdmin()) return RedirectToAction("Login");
            var companyId = HttpContext.Session.GetInt32("CompanyId");
            if (companyId == null) return RedirectToAction("SelectCompany");
            tab.CompanyId = companyId.Value;
            _context.Tabs.Update(tab); _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult DeleteTab(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login");
            var companyId = HttpContext.Session.GetInt32("CompanyId");
            if (companyId == null) return RedirectToAction("SelectCompany");
            var tab = _context.Tabs.FirstOrDefault(x => x.Id == id && x.CompanyId == companyId);
            if (tab != null) { tab.IsActive = false; _context.SaveChanges(); }
            return RedirectToAction("Index");
        }
    }
}
