using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RABillProject.Data;
using RABillProject.Helpers;
using RABillProject.Models;

namespace RABillProject.Controllers
{
    public class WorkOrderController : Controller
    {
        private readonly AppDbContext _context;
        public WorkOrderController(AppDbContext context) => _context = context;

        private bool IsLoggedIn() => !string.IsNullOrEmpty(HttpContext.Session.GetString("UserRole"));
        private IActionResult DenyAccess(string module) {
            TempData["Error"] = $"You do not have access to the {module} module. Contact your administrator.";
            return RedirectToAction("Index","Home");
        }

        // ── LIST PAGE (new) ───────────────────────────────────────────────

        /// <summary>Work Orders index — filterable list + overlay create/view/edit.</summary>
        public IActionResult Index() => RedirectToAction("Hub");

        public IActionResult Hub() {
            if(!IsLoggedIn()) return RedirectToAction("Login","Admin");
            if(!PermHelper.CanView(HttpContext.Session, Modules.WorkOrder)) return DenyAccess("Work Order");
            return View();
        }

        public IActionResult List() {
            if(!IsLoggedIn()) return RedirectToAction("Login","Admin");
            if(!PermHelper.CanView(HttpContext.Session, Modules.WorkOrder)) return DenyAccess("Work Order");
            return View();
        }

        /// <summary>Returns all work orders as JSON for the list page.</summary>
        [HttpGet]
        public IActionResult GetAll()
        {
            var list = _context.WorkOrders
                .OrderByDescending(w => w.Id)
                .Select(w => new {
                    w.Id,
                    w.WorkOrderNo,
                    w.Client,
                    w.Project,
                    w.ScopeOfWork,
                    w.Contractor,
                    w.BillNo,
                    w.BillPeriod,
                    Date = w.Date.HasValue ? w.Date.Value.ToString("dd-MM-yy") : "—",
                    DateIso = w.Date.HasValue ? w.Date.Value.ToString("yyyy-MM-dd") : "",
                    w.Status,
                    w.GstRate,
                    w.TdsRate,
                    w.OtherDeduction,
                    w.Hold
                }).ToList();
            return Json(list);
        }

        /// <summary>Create a new work order from the overlay panel.</summary>
        [HttpPost]
        public async Task<IActionResult> CreateWO([FromBody] WORequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Client))
                return BadRequest("Client is required.");

            var wo = new WorkOrder
            {
                Client = req.Client.Trim(),
                Project = req.Project?.Trim() ?? "",
                Contractor = req.Contractor?.Trim() ?? "",
                ScopeOfWork = req.ScopeOfWork?.Trim() ?? "",
                BillNo = req.BillNo?.Trim() ?? "",
                BillPeriod = req.BillPeriod?.Trim() ?? "",
                Date = req.Date,
                Status = "Open",
                GstRate = req.GstRate,
                TdsRate = req.TdsRate,
                OtherDeduction = req.OtherDeduction,
                Hold = req.Hold,
                WorkOrderNo = "WO-" + (_context.WorkOrders.Count() + 1).ToString("D4")
            };
            _context.WorkOrders.Add(wo);
            await _context.SaveChangesAsync();
            return Ok(MapWO(wo));
        }

        /// <summary>Update an existing work order from the overlay edit panel.</summary>
        [HttpPost]
        public async Task<IActionResult> UpdateWO([FromBody] WORequest req)
        {
            var wo = await _context.WorkOrders.FindAsync(req.Id);
            if (wo == null) return NotFound();
            wo.Client = req.Client?.Trim() ?? wo.Client;
            wo.Project = req.Project?.Trim() ?? wo.Project;
            wo.Contractor = req.Contractor?.Trim() ?? wo.Contractor;
            wo.ScopeOfWork = req.ScopeOfWork?.Trim() ?? wo.ScopeOfWork;
            wo.BillNo = req.BillNo?.Trim() ?? wo.BillNo;
            wo.BillPeriod = req.BillPeriod?.Trim() ?? wo.BillPeriod;
            if (req.Date.HasValue) wo.Date = req.Date;
            if (!string.IsNullOrWhiteSpace(req.Status) &&
                new[] { "Open", "Closed", "Cancelled" }.Contains(req.Status))
                wo.Status = req.Status;
            if (req.GstRate.HasValue) wo.GstRate = req.GstRate;
            if (req.TdsRate.HasValue) wo.TdsRate = req.TdsRate;
            if (req.OtherDeduction.HasValue) wo.OtherDeduction = req.OtherDeduction;
            if (req.Hold.HasValue) wo.Hold = req.Hold;
            await _context.SaveChangesAsync();
            return Ok(MapWO(wo));
        }

        /// <summary>Change status: Open / Closed / Cancelled.</summary>
        [HttpPost]
        public async Task<IActionResult> SetStatus(int id, string status)
        {
            if (!new[] { "Open", "Closed", "Cancelled" }.Contains(status))
                return BadRequest("Invalid status.");
            var wo = await _context.WorkOrders.FindAsync(id);
            if (wo == null) return NotFound();
            wo.Status = status;
            await _context.SaveChangesAsync();
            return Ok(new { wo.Id, wo.Status });
        }

        // ── DETAIL PAGE (existing — renamed from Index) ───────────────────

        /// <summary>Opens the detailed RA Bill entry page for a specific WO.</summary>
        public IActionResult Detail(int id)
        {
            ViewBag.PropertyTypes = _context.PropertyTypes.ToList();
            ViewBag.UnitTypes = _context.PropertyWorkStatus.ToList();
            ViewBag.WorkTypes = _context.WorkTypes.ToList();
            ViewBag.WorkOrderNo = "WO-" + (_context.WorkOrders.Count() + 1).ToString("D4");
            return View("Index");   // existing detail view kept as Index.cshtml
        }

        // ── EXISTING ACTIONS — unchanged ──────────────────────────────────

        [HttpPost]
        public async Task<IActionResult> CreateWorkOrder(
            [FromForm] string client,
            [FromForm] string project,
            [FromForm] string contractor,
            [FromForm] string scopeOfWork)
        {
            var wo = new WorkOrder
            {
                Client = client ?? "",
                Project = project ?? "",
                Contractor = contractor ?? "",
                ScopeOfWork = scopeOfWork ?? "",
                WorkOrderNo = "WO-" + (_context.WorkOrders.Count() + 1).ToString("D4")
            };
            _context.WorkOrders.Add(wo);
            await _context.SaveChangesAsync();
            return Ok(new { workOrderId = wo.Id, wo.WorkOrderNo });
        }

        [HttpPost]
        public async Task<IActionResult> AddGroup([FromBody] WorkOrderGroup input)
        {
            if (input.WorkOrderId <= 0) return BadRequest("WorkOrderId required");
            _context.WorkOrderGroups.Add(input);
            await _context.SaveChangesAsync();
            return Ok(input);
        }

        [HttpPost]
        public async Task<IActionResult> AddSection([FromBody] WorkOrderSection input)
        {
            if (input.WorkOrderGroupId <= 0) return BadRequest("WorkOrderGroupId required");
            _context.WorkOrderSections.Add(input);
            await _context.SaveChangesAsync();
            return Ok(input);
        }

        [HttpPost]
        public async Task<IActionResult> AddLine([FromBody] WorkOrderLine input)
        {
            if (input.WorkOrderSectionId <= 0) return BadRequest("WorkOrderSectionId required");
            _context.WorkOrderLines.Add(input);
            await _context.SaveChangesAsync();
            return Ok(new
            {
                input.Id,
                input.Description,
                input.Unit,
                input.Qty,
                input.Rate,
                input.PrevBillQty,
                input.ThisBillQty,
                input.BreakupPercent,
                Amount = input.Qty * input.Rate,
                CumulativeQty = input.PrevBillQty + input.ThisBillQty,
                PrevBillAmount = input.PrevBillQty * input.Rate,
                ThisBillAmount = input.ThisBillQty * input.Rate,
                CumulativeAmount = (input.PrevBillQty + input.ThisBillQty) * input.Rate
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetSummary(int workOrderId)
        {
            var lines = await _context.WorkOrderLines
                .Where(l => _context.WorkOrderSections.Any(s =>
                    s.Id == l.WorkOrderSectionId &&
                    _context.WorkOrderGroups.Any(g =>
                        g.Id == s.WorkOrderGroupId && g.WorkOrderId == workOrderId)))
                .ToListAsync();
            return Ok(new
            {
                totalAmount = lines.Sum(l => l.Qty * l.Rate),
                totalPrevAmt = lines.Sum(l => l.PrevBillQty * l.Rate),
                totalThisAmt = lines.Sum(l => l.ThisBillQty * l.Rate),
                totalCumAmt = lines.Sum(l => (l.PrevBillQty + l.ThisBillQty) * l.Rate),
                totalCumQty = lines.Sum(l => l.PrevBillQty + l.ThisBillQty)
            });
        }

        [HttpPost]
        public async Task<IActionResult> ImportFromExcel(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName)) return BadRequest("fileName is required");
            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "data", fileName);
            if (!System.IO.File.Exists(fullPath)) return NotFound($"Excel not found: {fullPath}");

            using var wb = new ClosedXML.Excel.XLWorkbook(fullPath);
            var ws = wb.Worksheets.First();
            string GetT(int r, int c) => ws.Cell(r, c).GetString().Trim();
            decimal GetD(int r, int c)
            {
                var cell = ws.Cell(r, c);
                if (cell.DataType == ClosedXML.Excel.XLDataType.Number) return (decimal)cell.GetDouble();
                return decimal.TryParse(cell.GetString().Trim().Replace(",", ""), out var v) ? v : 0m;
            }
            var wo = new WorkOrder
            {
                Client = GetT(1, 1).Replace("CLIENT :", "").Trim(),
                Project = GetT(2, 1).Replace("PROJECT:", "").Trim(),
                ScopeOfWork = GetT(4, 1).Replace("SCOPE OF WORK:", "").Trim(),
                Contractor = GetT(3, 1).Replace("CONTRACT", "").Trim(),
                WorkOrderNo = GetT(5, 1).Replace("WO NO.:", "").Trim()
            };
            if (string.IsNullOrWhiteSpace(wo.Contractor)) wo.Contractor = "DIO GRACIAA HOME FURNISHING PRIVATE LIMITED";
            if (string.IsNullOrWhiteSpace(wo.WorkOrderNo)) wo.WorkOrderNo = "WO-" + (_context.WorkOrders.Count() + 1).ToString("D4");
            _context.WorkOrders.Add(wo); await _context.SaveChangesAsync();

            var col = new Dictionary<string, int>();
            for (int c = 1; c <= 20; c++) { var n = GetT(6, c).ToLowerInvariant(); if (!string.IsNullOrWhiteSpace(n)) col[n] = c; }
            int cDesc = col.GetValueOrDefault("description of item", 2), cUnit = col.GetValueOrDefault("unit", 5),
                cQty = col.GetValueOrDefault("qty", 6), cBrkp = col.GetValueOrDefault("% breakup", 7),
                cRate = col.GetValueOrDefault("rate (rs.)", 8), cPrevQty = col.GetValueOrDefault("prev. bill qty.", 10),
                cThisQty = col.GetValueOrDefault("this bill qty.", 11);

            WorkOrderGroup? grp = null; WorkOrderSection? sec = null;
            int last = ws.LastRowUsed()?.RowNumber() ?? 6;
            for (int r = 7; r <= last; r++)
            {
                var a = GetT(r, 1); var d = GetT(r, cDesc);
                if (!string.IsNullOrWhiteSpace(a) && string.IsNullOrWhiteSpace(d))
                {
                    if (new[] { "Installation", "Supply", "Delivery", "Handover" }.Any(s => a.Equals(s, StringComparison.OrdinalIgnoreCase)))
                    {
                        sec = new WorkOrderSection { WorkOrderGroupId = grp?.Id ?? 0, Name = a, BreakupPercent = 0 };
                        _context.WorkOrderSections.Add(sec); await _context.SaveChangesAsync(); continue;
                    }
                    grp = new WorkOrderGroup { WorkOrderId = wo.Id, Name = a, Category = a.Contains("Ward") ? "Wardrobe" : "Kitchen", UnitType = "Nos." };
                    _context.WorkOrderGroups.Add(grp); await _context.SaveChangesAsync(); sec = null; continue;
                }
                if (string.IsNullOrWhiteSpace(d)) continue;
                if (grp == null) { grp = new WorkOrderGroup { WorkOrderId = wo.Id, Name = "General", Category = "Kitchen", UnitType = "Nos." }; _context.WorkOrderGroups.Add(grp); await _context.SaveChangesAsync(); }
                if (sec == null) { sec = new WorkOrderSection { WorkOrderGroupId = grp.Id, Name = "Supply", BreakupPercent = 0 }; _context.WorkOrderSections.Add(sec); await _context.SaveChangesAsync(); }
                _context.WorkOrderLines.Add(new WorkOrderLine { WorkOrderSectionId = sec.Id, Description = d, Unit = GetT(r, cUnit) is var u && !string.IsNullOrWhiteSpace(u) ? u : grp.UnitType, Qty = GetD(r, cQty), Rate = GetD(r, cRate), BreakupPercent = GetD(r, cBrkp), PrevBillQty = GetD(r, cPrevQty), ThisBillQty = GetD(r, cThisQty) });
            }
            await _context.SaveChangesAsync();
            return Ok(new { workOrderId = wo.Id, groups = await _context.WorkOrderGroups.CountAsync(g => g.WorkOrderId == wo.Id) });
        }

        [HttpGet]
        public async Task<IActionResult> GetAbstractRows(int workOrderId)
        {
            // ── Step 1: Return saved abstract rows if they exist ─────────────────
            var saved = await _context.WorkOrderAbstractRows
                .Where(r => r.WorkOrderId == workOrderId)
                .OrderBy(r => r.SortOrder).ThenBy(r => r.Id)
                .ToListAsync();

            if (saved.Any())
            {
                // ── Auto-correct rows saved before the bug-fix ───────────────────
                // Rule: In this app, a LEGITIMATE 'detail' row must always have a
                // 'section' as its nearest non-detail ancestor within the same group.
                // If the nearest non-detail ancestor walking backwards is 'main' or
                // 'group' (i.e., no section sits between), the row was incorrectly
                // typed as 'detail' and should be 'main'.
                //
                // This catches ALL cases:
                //   group → main → detail(wrong)         prevType=main  → fix
                //   group → main → detail(wrong) → detail(wrong)  both get fixed
                //   group → main → section → detail      prevType=section → leave
                bool needsDbFix = false;
                for (int idx = 0; idx < saved.Count; idx++)
                {
                    var row = saved[idx];
                    if (row.RowType != "detail") continue;

                    // Walk backwards to find nearest non-detail ancestor
                    string nearestAncestor = "";
                    for (int j = idx - 1; j >= 0; j--)
                    {
                        if (saved[j].RowType != "detail")
                        {
                            nearestAncestor = saved[j].RowType;
                            break;
                        }
                    }

                    // No section between this row and its main/group ancestor → wrong type
                    if (nearestAncestor == "main" || nearestAncestor == "group")
                    {
                        row.RowType = "main";
                        needsDbFix = true;
                    }
                }

                // Persist the correction so every future load is already clean
                if (needsDbFix)
                    await _context.SaveChangesAsync();

                return Json(saved.Select(r => new {
                    r.Id,
                    r.RowType,
                    r.SortOrder,
                    r.Description,
                    r.BreakupPercent,
                    r.Unit,
                    r.Qty,
                    r.Rate,
                    Amount = r.Qty * r.Rate,
                    r.PrevBillQty,
                    r.ThisBillQty,
                    CumulativeQty = r.PrevBillQty + r.ThisBillQty,
                    PrevBillAmount = r.PrevBillQty * r.Rate,
                    ThisBillAmount = r.ThisBillQty * r.Rate,
                    CumulativeAmount = (r.PrevBillQty + r.ThisBillQty) * r.Rate
                }));
            }

            // ── Step 2: Auto-build from WorkOrderItems (PropType grouping) ───────
            //    This is the primary storage used by the WO create/edit overlay
            var items = await _context.WorkOrderItems
                .Where(i => i.WorkOrderId == workOrderId)
                .OrderBy(i => i.SortOrder)
                .ToListAsync();

            if (items.Any())
            {
                var result2 = new List<object>();
                int sort2 = 0;
                string? lastPropType = null;

                foreach (var item in items)
                {
                    var propType = (item.PropType ?? "").Trim();

                    // Emit a GROUP row whenever the property type changes
                    if (!string.IsNullOrEmpty(propType) && propType != lastPropType)
                    {
                        result2.Add(new
                        {
                            Id = 0,
                            RowType = "group",
                            SortOrder = sort2++,
                            Description = propType,
                            BreakupPercent = (decimal)0,
                            Unit = "",
                            Qty = (decimal)0,
                            Rate = (decimal)0,
                            Amount = (decimal)0,
                            PrevBillQty = (decimal)0,
                            ThisBillQty = (decimal)0,
                            CumulativeQty = (decimal)0,
                            PrevBillAmount = (decimal)0,
                            ThisBillAmount = (decimal)0,
                            CumulativeAmount = (decimal)0
                        });
                        lastPropType = propType;
                    }

                    // Every WO item is a 'main' BOQ row under its property type group
                    var rowType2 = "main";

                    result2.Add(new
                    {
                        Id = 0,
                        RowType = rowType2,
                        SortOrder = sort2++,
                        Description = item.Description,
                        BreakupPercent = item.BreakupPercent,
                        Unit = item.Unit,
                        Qty = item.Qty,
                        Rate = item.Rate,
                        Amount = item.Qty * item.Rate,
                        PrevBillQty = item.PrevBillQty,
                        ThisBillQty = item.ThisBillQty,
                        CumulativeQty = item.PrevBillQty + item.ThisBillQty,
                        PrevBillAmount = item.PrevBillQty * item.Rate,
                        ThisBillAmount = item.ThisBillQty * item.Rate,
                        CumulativeAmount = (item.PrevBillQty + item.ThisBillQty) * item.Rate
                    });
                }
                return Json(result2);
            }

            // ── Step 3: Fallback — build from WorkOrderGroups → Sections → Lines ──
            var groups = await _context.WorkOrderGroups
                .Where(g => g.WorkOrderId == workOrderId)
                .OrderBy(g => g.Id)
                .ToListAsync();

            var result3 = new List<object>();
            int sort3 = 0;

            foreach (var grp in groups)
            {
                // GROUP ROW — property type header
                result3.Add(new
                {
                    Id = 0,
                    RowType = "group",
                    SortOrder = sort3++,
                    Description = grp.Name,
                    BreakupPercent = (decimal)0,
                    Unit = "",
                    Qty = (decimal)0,
                    Rate = (decimal)0,
                    Amount = (decimal)0,
                    PrevBillQty = (decimal)0,
                    ThisBillQty = (decimal)0,
                    CumulativeQty = (decimal)0,
                    PrevBillAmount = (decimal)0,
                    ThisBillAmount = (decimal)0,
                    CumulativeAmount = (decimal)0
                });

                // All lines across all sections in this group (for main item qty/rate)
                var allLines = await _context.WorkOrderLines
                    .Where(l => _context.WorkOrderSections.Any(s =>
                        s.Id == l.WorkOrderSectionId && s.WorkOrderGroupId == grp.Id))
                    .ToListAsync();

                // MAIN ITEM ROW
                var mainDesc = $"Supply & installation of Complete {grp.Category} - {grp.Category} & Accessories ({grp.Name})";
                var mainQty = allLines.Where(l => l.Qty > 0).Select(l => l.Qty).DefaultIfEmpty(0).Max();
                var mainRate = allLines.Where(l => l.Rate > 0).Select(l => l.Rate).DefaultIfEmpty(0).Max();
                result3.Add(new
                {
                    Id = 0,
                    RowType = "main",
                    SortOrder = sort3++,
                    Description = mainDesc,
                    BreakupPercent = (decimal)0,
                    Unit = string.IsNullOrWhiteSpace(grp.UnitType) ? "Nos." : grp.UnitType,
                    Qty = mainQty,
                    Rate = mainRate,
                    Amount = mainQty * mainRate,
                    PrevBillQty = (decimal)0,
                    ThisBillQty = (decimal)0,
                    CumulativeQty = (decimal)0,
                    PrevBillAmount = (decimal)0,
                    ThisBillAmount = (decimal)0,
                    CumulativeAmount = (decimal)0
                });

                var sections = await _context.WorkOrderSections
                    .Where(s => s.WorkOrderGroupId == grp.Id)
                    .OrderBy(s => s.Id).ToListAsync();

                foreach (var sec in sections)
                {
                    // SECTION ROW
                    result3.Add(new
                    {
                        Id = 0,
                        RowType = "section",
                        SortOrder = sort3++,
                        Description = sec.Name.ToUpper(),
                        BreakupPercent = sec.BreakupPercent,
                        Unit = "",
                        Qty = (decimal)0,
                        Rate = (decimal)0,
                        Amount = (decimal)0,
                        PrevBillQty = (decimal)0,
                        ThisBillQty = (decimal)0,
                        CumulativeQty = (decimal)0,
                        PrevBillAmount = (decimal)0,
                        ThisBillAmount = (decimal)0,
                        CumulativeAmount = (decimal)0
                    });

                    var lines = await _context.WorkOrderLines
                        .Where(l => l.WorkOrderSectionId == sec.Id)
                        .OrderBy(l => l.Id).ToListAsync();

                    foreach (var line in lines)
                    {
                        result3.Add(new
                        {
                            Id = 0,
                            RowType = "detail",
                            SortOrder = sort3++,
                            Description = line.Description,
                            BreakupPercent = line.BreakupPercent,
                            Unit = line.Unit,
                            Qty = line.Qty,
                            Rate = line.Rate,
                            Amount = line.Qty * line.Rate,
                            PrevBillQty = line.PrevBillQty,
                            ThisBillQty = line.ThisBillQty,
                            CumulativeQty = line.PrevBillQty + line.ThisBillQty,
                            PrevBillAmount = line.PrevBillQty * line.Rate,
                            ThisBillAmount = line.ThisBillQty * line.Rate,
                            CumulativeAmount = (line.PrevBillQty + line.ThisBillQty) * line.Rate
                        });
                    }
                }
            }

            return Json(result3);
        }

        public class SaveAbstractRequest { public int WorkOrderId { get; set; } public List<WorkOrderAbstractRowDto> Rows { get; set; } = new(); }
        public class WorkOrderAbstractRowDto
        {
            public string RowType { get; set; } = "detail";
            public int SortOrder { get; set; }
            public string Description { get; set; } = "";
            public decimal BreakupPercent { get; set; }
            public string Unit { get; set; } = "";
            public decimal Qty { get; set; }
            public decimal Rate { get; set; }
            public decimal PrevBillQty { get; set; }
            public decimal ThisBillQty { get; set; }
        }

        [HttpPost]
        public async Task<IActionResult> SaveAbstractRows([FromBody] SaveAbstractRequest request)
        {
            if (request.WorkOrderId <= 0) return BadRequest("Invalid WorkOrderId");
            _context.WorkOrderAbstractRows.RemoveRange(_context.WorkOrderAbstractRows.Where(r => r.WorkOrderId == request.WorkOrderId));
            for (int i = 0; i < request.Rows.Count; i++)
            {
                var dto = request.Rows[i];
                _context.WorkOrderAbstractRows.Add(new WorkOrderAbstractRow
                {
                    WorkOrderId = request.WorkOrderId,
                    RowType = dto.RowType ?? "detail",
                    SortOrder = i,
                    Description = dto.Description ?? "",
                    BreakupPercent = dto.BreakupPercent,
                    Unit = dto.Unit ?? "",
                    Qty = dto.Qty,
                    Rate = dto.Rate,
                    PrevBillQty = dto.PrevBillQty,
                    ThisBillQty = dto.ThisBillQty
                });
            }
            await _context.SaveChangesAsync();
            return Ok(new { saved = request.Rows.Count });
        }

        [HttpPost]
        public async Task<IActionResult> ClearAbstractRows(int workOrderId)
        {
            _context.WorkOrderAbstractRows.RemoveRange(_context.WorkOrderAbstractRows.Where(r => r.WorkOrderId == workOrderId));
            await _context.SaveChangesAsync();
            return Ok();
        }

        // ── DTOs ──────────────────────────────────────────────

        // ── WORK ORDER SIMPLE LINE ITEMS (overlay panel) ─────────────────────────

        [HttpGet]
        public IActionResult GetItems(int workOrderId)
        {
            var items = _context.WorkOrderItems
                .Where(i => i.WorkOrderId == workOrderId)
                .OrderBy(i => i.SortOrder)
                .Select(i => new {
                    i.Id,
                    i.SortOrder,
                    i.PropType,
                    i.Description,
                    i.Unit,
                    qty = i.Qty,
                    rate = i.Rate,
                    total = i.Qty * i.Rate
                }).ToList();
            return Json(items);
        }

        public class SaveItemsRequest
        {
            public int WorkOrderId { get; set; }
            public List<WorkOrderItemDto> Items { get; set; } = new();
        }
        public class WorkOrderItemDto
        {
            public string PropType { get; set; } = "";
            public string Description { get; set; } = "";
            public string Unit { get; set; } = "Nos.";
            public decimal Qty { get; set; }
            public decimal Rate { get; set; }
        }

        [HttpPost]
        public async Task<IActionResult> SaveItems([FromBody] SaveItemsRequest req)
        {
            if (req.WorkOrderId <= 0) return BadRequest("Invalid WorkOrderId");
            _context.WorkOrderItems.RemoveRange(
                _context.WorkOrderItems.Where(i => i.WorkOrderId == req.WorkOrderId));
            for (int idx = 0; idx < req.Items.Count; idx++)
            {
                var dto = req.Items[idx];
                _context.WorkOrderItems.Add(new WorkOrderItem
                {
                    WorkOrderId = req.WorkOrderId,
                    SortOrder = idx,
                    PropType = dto.PropType,
                    Description = dto.Description,
                    Unit = dto.Unit,
                    Qty = dto.Qty,
                    Rate = dto.Rate
                });
            }
            await _context.SaveChangesAsync();
            return Ok(new { saved = req.Items.Count });
        }

        // Abstract list landing page
        public IActionResult AbstractList() => View();

        // Returns all WOs with a flag showing if abstract rows exist
        [HttpGet]
        public IActionResult GetAbstractList()
        {
            // Use row-existence as the sole source of truth — no IsAbstractSaved column needed
            var wos = _context.WorkOrders
                .Where(w => w.Status != "Cancelled" && w.Status != "Canceled")
                .OrderByDescending(w => w.Id)
                .Select(w => new {
                    w.Id,
                    w.WorkOrderNo,
                    w.Client,
                    w.Project,
                    w.ScopeOfWork,
                    w.Contractor,
                    w.Status,
                    Date = w.Date.HasValue ? w.Date.Value.ToString("dd-MM-yy") : "—",
                    HasAbstract = _context.WorkOrderAbstractRows.Any(r => r.WorkOrderId == w.Id && r.RowType == "section")
                }).ToList();
            return Json(wos);
        }

        // ── SYNC ABSTRACT WITH CURRENT WORK ORDER ITEMS ──────────────────────────
        // Merges current WO items with saved abstract rows:
        //   • Groups/Mains no longer in WO  → dropped (with all their children)
        //   • Groups/Mains still in WO       → kept with their sections/details
        //   • New WO items not yet in abstract → added as fresh main rows
        [HttpGet]
        public async Task<IActionResult> GetSyncedAbstractRows(int workOrderId)
        {
            // ── 1. Load current WO items ──────────────────────────────────────────
            var woItems = await _context.WorkOrderItems
                .Where(i => i.WorkOrderId == workOrderId)
                .OrderBy(i => i.SortOrder)
                .ToListAsync();

            // ── 2. Load saved abstract rows ───────────────────────────────────────
            var savedRows = await _context.WorkOrderAbstractRows
                .Where(r => r.WorkOrderId == workOrderId)
                .OrderBy(r => r.SortOrder).ThenBy(r => r.Id)
                .ToListAsync();

            // ── 3. Build a tree from saved rows ───────────────────────────────────
            // Structure: propType → list of (mainRow, children[section/detail])
            var tree = new Dictionary<string, List<(WorkOrderAbstractRow Main, List<WorkOrderAbstractRow> Children)>>();
            var groupOrder = new List<string>(); // preserve original group order

            string curProp = "";
            WorkOrderAbstractRow? curMain = null;
            var curChildren = new List<WorkOrderAbstractRow>();
            var curMains = new List<(WorkOrderAbstractRow, List<WorkOrderAbstractRow>)>();

            foreach (var row in savedRows)
            {
                if (row.RowType == "group")
                {
                    if (curMain != null) { curMains.Add((curMain, curChildren)); curMain = null; curChildren = new(); }
                    if (!string.IsNullOrEmpty(curProp))
                    {
                        if (!tree.ContainsKey(curProp)) { tree[curProp] = curMains; groupOrder.Add(curProp); }
                    }
                    curProp = row.Description;
                    curMains = new();
                }
                else if (row.RowType == "main")
                {
                    if (curMain != null) { curMains.Add((curMain, curChildren)); }
                    curMain = row; curChildren = new();
                }
                else // section / detail
                {
                    curChildren.Add(row);
                }
            }
            if (curMain != null) curMains.Add((curMain, curChildren));
            if (!string.IsNullOrEmpty(curProp) && !tree.ContainsKey(curProp)) { tree[curProp] = curMains; groupOrder.Add(curProp); }

            // ── 4. Build set of WO items by propType ──────────────────────────────
            var woByGroup = woItems
                .GroupBy(i => (i.PropType ?? "").Trim())
                .ToDictionary(g => g.Key, g => g.OrderBy(i => i.SortOrder).ToList());

            // ── 5. Merge ──────────────────────────────────────────────────────────
            var result = new List<object>();
            int sort = 0;

            // Helper: make a plain row object
            object MakeRow(string rt, string desc, string unit, decimal qty, decimal bkp, decimal rate, decimal prevQ, decimal thisQ) =>
                new { rowType = rt, sortOrder = sort++, description = desc, unit, qty, breakupPercent = bkp, rate,
                      prevBillQty = prevQ, thisBillQty = thisQ,
                      amount = qty * rate, prevBillAmount = prevQ * rate, thisBillAmount = thisQ * rate,
                      cumulativeQty = prevQ + thisQ, cumulativeAmount = (prevQ + thisQ) * rate };

            // Process groups that EXIST in WO (in WO order)
            var processedGroups = new HashSet<string>();
            foreach (var kv in woByGroup)
            {
                var propType = kv.Key;
                var woGroup = kv.Value;
                processedGroups.Add(propType);

                result.Add(MakeRow("group", propType, "", 0, 0, 0, 0, 0));

                var savedMains = tree.ContainsKey(propType) ? tree[propType] : new();

                foreach (var woItem in woGroup)
                {
                    // Match saved main by description (substring) or same rate
                    var match = savedMains.FirstOrDefault(m =>
                        (!string.IsNullOrWhiteSpace(m.Main.Description) &&
                         (m.Main.Description.IndexOf(woItem.Description, StringComparison.OrdinalIgnoreCase) >= 0 ||
                          woItem.Description.IndexOf(m.Main.Description, StringComparison.OrdinalIgnoreCase) >= 0)) ||
                        (m.Main.Rate == woItem.Rate && m.Main.Rate > 0));

                    decimal prevQ = match.Main?.PrevBillQty ?? 0;
                    decimal thisQ = match.Main?.ThisBillQty ?? 0;
                    result.Add(MakeRow("main", woItem.Description, string.IsNullOrWhiteSpace(woItem.Unit) ? "Nos." : woItem.Unit,
                        woItem.Qty, 0, woItem.Rate, prevQ, thisQ));

                    // Preserve children (sections/details) from matched saved main
                    if (match.Main != null)
                    {
                        foreach (var child in match.Children)
                            result.Add(MakeRow(child.RowType, child.Description, child.Unit,
                                child.Qty, child.BreakupPercent, child.Rate, child.PrevBillQty, child.ThisBillQty));
                    }
                }
            }

            return Json(result);
        }

        // Abstract standalone page
        public IActionResult Abstract(int? woId)
        {
            ViewBag.WoId = woId ?? 0;
            return View();
        }

        public class WORequest
        {
            public int Id { get; set; }
            public string? Client { get; set; }
            public string? Project { get; set; }
            public string? Contractor { get; set; }
            public string? ScopeOfWork { get; set; }
            public string? BillNo { get; set; }
            public string? BillPeriod { get; set; }
            public DateTime? Date { get; set; }
            public string? Status { get; set; }
            public decimal? GstRate { get; set; }
            public decimal? TdsRate { get; set; }
            public decimal? OtherDeduction { get; set; }
            public decimal? Hold { get; set; }
        }

        // ── Private helper ─────────────────────────────────────
        private static object MapWO(WorkOrder wo) => new
        {
            wo.Id,
            wo.WorkOrderNo,
            wo.Client,
            wo.Project,
            wo.ScopeOfWork,
            wo.Contractor,
            wo.BillNo,
            wo.BillPeriod,
            Date = wo.Date.HasValue ? wo.Date.Value.ToString("dd-MM-yy") : "—",
            DateIso = wo.Date.HasValue ? wo.Date.Value.ToString("yyyy-MM-dd") : "",
            wo.Status,
            wo.GstRate,
            wo.TdsRate,
            wo.OtherDeduction,
            wo.Hold
        };
        /// <summary>Permanently delete a work order and ALL related data (FK-safe order).</summary>
        [HttpPost]
        public async Task<IActionResult> DeleteWorkOrder(int workOrderId)
        {
            var wo = await _context.WorkOrders.FindAsync(workOrderId);
            if (wo == null) return NotFound("Work order not found.");

            try
            {
                // 1. Abstract rows
                _context.WorkOrderAbstractRows.RemoveRange(
                    _context.WorkOrderAbstractRows.Where(r => r.WorkOrderId == workOrderId));

                // 2. Simple items
                _context.WorkOrderItems.RemoveRange(
                    _context.WorkOrderItems.Where(i => i.WorkOrderId == workOrderId));

                // 3. Inspection entries (FK: WorkOrderId + WorkOrderSectionId)
                _context.InspectionEntries.RemoveRange(
                    _context.InspectionEntries.Where(e => e.WorkOrderId == workOrderId));

                // 4. Job tasks (FK: WorkOrderId + WorkOrderSectionId)
                _context.JobTasks.RemoveRange(
                    _context.JobTasks.Where(t => t.WorkOrderId == workOrderId));

                // 5. Property work status rows (nullable FK — null out or delete)
                var pwsRows = _context.PropertyWorkStatus
                    .Where(p => p.WorkOrderId == workOrderId).ToList();
                foreach (var p in pwsRows) p.WorkOrderId = null;

                // 6. Lines → Sections → Groups (in dependency order)
                var groups = _context.WorkOrderGroups
                    .Where(g => g.WorkOrderId == workOrderId).ToList();
                foreach (var g in groups)
                {
                    var sections = _context.WorkOrderSections
                        .Where(s => s.WorkOrderGroupId == g.Id).ToList();
                    foreach (var s in sections)
                        _context.WorkOrderLines.RemoveRange(
                            _context.WorkOrderLines.Where(l => l.WorkOrderSectionId == s.Id));
                    _context.WorkOrderSections.RemoveRange(sections);
                }
                _context.WorkOrderGroups.RemoveRange(groups);

                // 7. Finally delete the work order itself
                _context.WorkOrders.Remove(wo);

                await _context.SaveChangesAsync();
                return Ok(new { deleted = workOrderId, workOrderNo = wo.WorkOrderNo });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Delete failed: " + ex.Message);
            }
        }


    }
}
