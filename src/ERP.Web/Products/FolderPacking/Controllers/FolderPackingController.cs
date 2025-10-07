using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.FolderPacking.Models;
using ERP.Web.Areas.FolderProduction.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Web.Areas.FolderPacking.Controllers
{
    [AuthLogin]
    [Area("FolderPacking")]
    public class FolderPackingController : Controller
    {
        private readonly IHostingEnvironment _env;
        private readonly IFolderPackingContract _folderPackingContract;

        public FolderPackingController(IHostingEnvironment env, IFolderPackingContract folderPackingContract)
        {
            _env = env;
            _folderPackingContract = folderPackingContract;
        }

        // Load initial view
        public IActionResult CreateFolderPacking()
        {
            try
            {
                FolderPackingModel model = new FolderPackingModel();
                model.CartonNo = _folderPackingContract.GetNextCartonNoAsync().Result;
                model.QRList = new List<string>();
                return View(model);
            }
            catch (Exception ex)
            {
                return Json("CreateFolderPacking Error: " + ex.Message);
            }
        }

        // Get next carton number via AJAX
        [HttpGet]
        public async Task<IActionResult> GetNextCartonNo()
        {
            try
            {
                var cartonNo = await _folderPackingContract.GetNextCartonNoAsync();
                return Json(cartonNo);
            }
            catch (Exception ex)
            {
                return Json("Error: " + ex.Message);
            }
        }

        // Save master and QR list
        [HttpPost]
        public async Task<IActionResult> SaveFolderPacking([FromBody] FolderPackingModel model)
        {
            try
            {
                if (string.IsNullOrEmpty(model.CartonNo) || model.QRList == null || model.QRList.Count == 0)
                {
                    return Json(new { message = "Invalid input data." });
                }

                FolderCartonMaster master = new FolderCartonMaster
                {
                    UserId = HttpContext.Session.GetInt32("userid").Value,
                    EntryDate = DateTime.Now,
                    SessionYear = Helper.Create_Session()
                };
                List<FolderCartonChild> childList = model.QRList.Select(qr => new FolderCartonChild
                {
                    ScanUserId= HttpContext.Session.GetInt32("userid").Value,
                    QRCode = qr,
                    QRScanDateTime= DateTime.Now
                }).ToList();
                master.FolderCartonChild = childList;
                var result = await _folderPackingContract.PostFolderPackingAsync(master);
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { message = "Error occurred", error = ex.Message });
            }
        }

        public JsonResult CheckDuplicateQR(string QRCode)
        {
            try
            {
                return Json(_folderPackingContract.CheckDuplicateQR(QRCode).Result);
            }
            catch (Exception ex)
            {
                return Json("CheckDuplicateOrder " + ex.Message);
            }
        }

        public ActionResult FolderPackingList()
        {
            try
            {
                FolderPackingModel model = new FolderPackingModel();
                model.CartonNoList = Helper.ConvertObjectToSelectList(_folderPackingContract.GetCartonNoList().Result);
                model.UserList = Helper.ConvertObjectToSelectList(_folderPackingContract.GetUserList().Result);
                model.ProductCodeList = Helper.ConvertObjectToSelectList(_folderPackingContract.GetProductList(0).Result);
                model.DateFrom = DateTime.Now;
                model.DateTo = DateTime.Now;
                return View(model);
            }
            catch (Exception ex)
            {
                return Json("ProductOpStockList" + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadData(FolderPackingSearch _osearch)
        {
            AuthStaticClass.AuthString = HttpContext.Session.GetString("AuthString");
            try
            {
                _osearch.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _osearch.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _osearch.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _osearch.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _osearch.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _osearch.searchValue = Request.Form["search[value]"].FirstOrDefault();
                var result = _folderPackingContract.LoadData(_osearch).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }

    }
}
