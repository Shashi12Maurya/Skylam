using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.RMCat.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Web
{
    [AuthLogin]
    [Area("RMLeadTimeSetUp")]
    public class RMLeadTimeSetUpController : Controller
    {
        private readonly IRMLeadTimeSetUpContract _contract;

        public RMLeadTimeSetUpController(IRMLeadTimeSetUpContract contract)
        {
            _contract = contract;
        }
        //public async Task<IActionResult> Create()
        //{
        //    // Initialize the view model with default scope and category list
        //    var model = new RMLeadTimeSetUpViewModel
        //    {
        //        SetupScope = TempData["SetupScope"]?.ToString() ?? "category",
        //        CategoryList = Helper.ConvertObjectToSelectList(await _contract.GetCategoryList())
        //    };

        //    // Fetch data: master list and existing setup
        //    var allCategories = await _contract.GetRMCategoryList();               // All RM categories
        //    var savedLeadTimes = await _contract.GetCategoryWiseLeadTime();       // Saved setup records

        //    // Prepare the rows for the category section
        //    model.CategoryRows = allCategories.Select(category =>
        //    {
        //        var existing = savedLeadTimes.FirstOrDefault(x => x.CategoryID == category.CategoryID);

        //        return new LeadTimeRow
        //        {
        //            CategoryId = category.CategoryID,
        //            CategoryName = category.CategoryName,
        //            LeadTimeDays = existing?.LeadTimeDays ?? 0,
        //            BufferDays = existing?.BufferDays ?? 0,
        //            IsActive = existing?.IsActive ?? true
        //        };
        //    }).ToList();

        //    // Initialize RM-wise section as empty
        //    model.RMWiseRows = new List<LeadTimeRow>();

        //    // Return the view with prepared model
        //    return View("Create", model);
        //}
        public async Task<IActionResult> Create()
        {
            var model = new RMLeadTimeSetUpViewModel
            {
                SetupScope = TempData["SetupScope"]?.ToString() ?? "category",
                CategoryList = Helper.ConvertObjectToSelectList(await _contract.GetCategoryList())
            };

            var allCategories = await _contract.GetRMCategoryList(); // All RM categories
            var savedLeadTimes = await _contract.GetCategoryWiseLeadTime() ?? new List<ViewCategoryWiseLeadTimeSetUp>(); // Ensure not null

            model.CategoryRows = allCategories.Select(c =>
            {
                var existing = savedLeadTimes.FirstOrDefault(x => x.CategoryID == c.CategoryID);
                return new LeadTimeRow
                {
                    CategoryId = c.CategoryID,
                    CategoryName = c.CategoryName,
                    LeadTimeDays = existing?.LeadTimeDays ?? 0,
                    BufferDays = existing?.BufferDays ?? 0,
                    IsActive = existing?.IsActive ?? true
                };
            }).ToList();

            model.RMWiseRows = new List<LeadTimeRow>(); // Empty list to avoid null refs

            return View("Create", model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RMLeadTimeSetUpViewModel model)
        {
            if (((model.SetupScope == "category" && model.CategoryRows.All(x => x.LeadTimeDays <= 0)) || (model.SetupScope == "rm" && model.RMWiseRows.All(x => x.LeadTimeDays <= 0))))
            {
                model.CategoryList = Helper.ConvertObjectToSelectList(await _contract.GetCategoryList());

                //model.SetupScope = TempData["SetupScope"]?.ToString() ?? "category";
                TempData["SetupScope"] = model.SetupScope; // "category" or "rm"
                TempData["Error"] = "Lead Time Setup not saved. At least one row must have Lead Time greater than 0.";

                // If RM-wise section is active, reload RM list and map back existing input
                if (model.SetupScope == "rm")
                {
                    var rmList = await _contract.GetRMListByCategory(Convert.ToInt32(model.CategoryId));
                    var inputRows = model.RMWiseRows ?? new List<LeadTimeRow>();

                    model.RMWiseRows = rmList.Select(rm =>
                    {
                        var existing = inputRows.FirstOrDefault(x => x.RMId == rm.RitemId);
                        return new LeadTimeRow
                        {
                            RMId = rm.RitemId,
                            RMName = rm.Name,
                            LeadTimeDays = existing?.LeadTimeDays ?? 0,
                            BufferDays = existing?.BufferDays ?? 0,
                            IsActive = existing?.IsActive ?? true
                        };
                    }).ToList();
                }

                return View("Create", model);
            }

            // Replace this with actual logged-in user's ID from session or claim
            int userId = HttpContext.Session.GetInt32("userid").Value;


            // Prepare list based on selected scope
            var list = new List<TblRMLeadTimeSetUp>();
            if (model.SetupScope == "category")
            {
                list = model.CategoryRows
                    .Where(x => x.LeadTimeDays > 0)
                    .Select(r => new TblRMLeadTimeSetUp
                    {
                        CategoryId = r.CategoryId,
                        LeadTimeDays = r.LeadTimeDays,
                        BufferDays = r.BufferDays,
                        IsActive = true,
                        CreatedBy = userId,
                        CreatedOn = DateTime.Now
                    }).ToList();
            }
            else if (model.SetupScope == "rm")
            {
                list = model.RMWiseRows
                    .Where(x => x.LeadTimeDays > 0)
                    .Select(r => new TblRMLeadTimeSetUp
                    {
                        RMId = r.RMId,
                        LeadTimeDays = r.LeadTimeDays,
                        BufferDays = r.BufferDays,
                        IsActive = true,
                        CreatedBy = userId,
                        CreatedOn = DateTime.Now
                    }).ToList();
            }
            // Call unified save method
            await _contract.PostLeadTimeSetup(list);
            TempData["Success"] = "Lead Time Setup saved successfully.";
            TempData["SetupScope"] = model.SetupScope; // "category" or "rm"
            return RedirectToAction(nameof(Create));
        }
        //[HttpPost, ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create(RMLeadTimeSetUpViewModel model)
        //{
        //    // 1️⃣ Validate: ModelState + at least one row with LeadTimeDays > 0
        //    bool hasAnyLeadTime = model.SetupScope == "category"
        //        ? model.CategoryRows.Any(r => r.LeadTimeDays > 0)
        //        : model.RMWiseRows.Any(r => r.LeadTimeDays > 0);

        //    if (!ModelState.IsValid || !hasAnyLeadTime)
        //    {
        //        // Prepare dropdown again
        //        model.CategoryList = Helper.ConvertObjectToSelectList(
        //            await _contract.GetCategoryList());

        //        // Persist which tab the user was on
        //        TempData["SetupScope"] = model.SetupScope;
        //        TempData["Error"] = "At least one row must have Lead Time > 0.";

        //        // If RM tab was active, reload and merge back user inputs
        //        if (model.SetupScope == "rm")
        //        {
        //            var rmMasterList = await _contract.GetRMListByCategory(Convert.ToInt32(model.CategoryId));
        //            var userInputs = model.RMWiseRows ?? new List<LeadTimeRow>();

        //            model.RMWiseRows = rmMasterList.Select((rm, idx) =>
        //            {
        //                var existing = userInputs.FirstOrDefault(u => u.RMId == rm.RitemId);
        //                return new LeadTimeRow
        //                {
        //                    RMId = rm.RitemId,
        //                    RMCode = rm.Code,
        //                    RMName = rm.Name,
        //                    LeadTimeDays = existing?.LeadTimeDays ?? 0,
        //                    BufferDays = existing?.BufferDays ?? 0,
        //                    IsActive = existing?.IsActive ?? true
        //                };
        //            }).ToList();
        //        }

        //        return View(model);
        //    }

        //    // 2️⃣ Mapping: Build entity list from whichever scope
        //    int userId = HttpContext.Session.GetInt32("userid") ?? throw new InvalidOperationException("User not logged in");
        //    var now = DateTime.Now;

        //    IEnumerable<TblRMLeadTimeSetUp> entities = model.SetupScope switch
        //    {
        //        "category" => model.CategoryRows
        //            .Where(r => r.LeadTimeDays > 0)
        //            .Select(r => new TblRMLeadTimeSetUp
        //            {
        //                CategoryId = r.CategoryId,
        //                LeadTimeDays = r.LeadTimeDays,
        //                BufferDays = r.BufferDays,
        //                IsActive = true,
        //                CreatedBy = userId,
        //                CreatedOn = now
        //            }),

        //        "rm" => model.RMWiseRows
        //            .Where(r => r.LeadTimeDays > 0)
        //            .Select(r => new TblRMLeadTimeSetUp
        //            {
        //                RMId = r.RMId,
        //                LeadTimeDays = r.LeadTimeDays,
        //                BufferDays = r.BufferDays,
        //                IsActive = true,
        //                CreatedBy = userId,
        //                CreatedOn = now
        //            }),

        //        _ => throw new ArgumentException("Invalid SetupScope")
        //    };

        //    // 3️⃣ Save
        //    await _contract.PostLeadTimeSetup(entities.ToList());

        //    // 4️⃣ Feedback & redirect
        //    TempData["Success"] = "Lead Time Setup saved successfully.";
        //    TempData["SetupScope"] = model.SetupScope;
        //    return RedirectToAction(nameof(Create));
        //}

        [HttpGet]
        public async Task<JsonResult> GetRMListByCategory(int categoryId)
        {
            // Get all RMs for the selected category
            var rawMaterials = await _contract.GetRMListByCategory(categoryId);

            // Get saved RM-wise lead time setup for the category (if any)
            var savedLeadTimes = await _contract.GetRMWiseLeadTimeByCategory(categoryId); // You must implement this

            var result = rawMaterials.Select(rm =>
            {
                var existing = savedLeadTimes?.FirstOrDefault(x => x.RMId == rm.RitemId);
                return new
                {
                    ritemId = rm.RitemId,
                    code = rm.Code,
                    name = rm.Name,
                    leadTimeDays = existing?.LeadTimeDays ?? 0,
                    bufferDays = existing?.BufferDays ?? 0
                };
            });

            return Json(result);
        }

    }
}
