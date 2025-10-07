using CrystalDecisions.CrystalReports.Engine;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
//using ERP.Web.Areas.Component.Models;
using ERP.Web.Areas.FolderProduction.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Data;
using System.Linq;

namespace ERP.Web.Areas.Product.Controllers
{
    [AuthLogin]
    [Area("FolderProduction")]
    public class FolderProductionController : Controller
    {
        FolderProductionModel _folderProductionModel = new FolderProductionModel();
        IHostingEnvironment _env;
        IFolderProductionContract _ifolderProductionContract;
       
        public FolderProductionController(IHostingEnvironment env, IFolderProductionContract folder)
        {
            _env = env;
            _ifolderProductionContract = folder;           
        }

        public ActionResult CreateFolderProduction()
        {
            try
            {
                FolderProductionModel _folderProductionModel = new FolderProductionModel();
                _folderProductionModel.ProductList = Helper.ConvertObjectToSelectList(_ifolderProductionContract.GetProductForFolder().Result);
                _folderProductionModel.RackNoList = Helper.ConvertObjectToSelectList(_ifolderProductionContract.GetRackList(0).Result);
                _folderProductionModel.FolderProductionDate = DateTime.Now.Date;    
                return View(_folderProductionModel);
            }
            catch (Exception ex)
            {
                return Json("CreateFolderProduction " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult Save([FromBody] FolderProductionModel _folderProductionModel)
        {
            try
            {
                string result = string.Empty;

                if (ModelState.IsValid)
                {
                    TblFolderProduction _oFolderProduction = new TblFolderProduction();

                    _oFolderProduction.SessionYear = Helper.Create_Session();
                    _oFolderProduction.UserId = HttpContext.Session.GetInt32("userid").Value;
                    _oFolderProduction.EntryDate = DateTime.Now;
                    _oFolderProduction.ProductId = _folderProductionModel.ProductId;
                    _oFolderProduction.NOOfFolder = _folderProductionModel.NOOfFolder;
                    _oFolderProduction.RackID = _folderProductionModel.RackID;
                    _oFolderProduction.Remark = _folderProductionModel.Remark;
                    _oFolderProduction.NoOfCarten = _folderProductionModel.NoOfCarten;
                    _oFolderProduction.NoOfFolderEntry = _folderProductionModel.NoOfFolderEntry;
                    _oFolderProduction.FolderProductionDate = _folderProductionModel.FolderProductionDate;
                    _oFolderProduction.ProductFromId = _folderProductionModel.ProductId;

                    // Assuming _ifolderProductionContract.Post() is an async call.
                    result = _ifolderProductionContract.Post(_oFolderProduction).Result;

                    // Clear the ModelState after the operation
                    ModelState.Clear();
                }

                return Json(result);
            }
            catch (Exception ex)
            {
                // Return error message in the response
                return Json(new { message = "Save failed", error = ex.Message });
            }
        }
        public ActionResult FolderProductionList()
        {
            try
            {
                _folderProductionModel = new FolderProductionModel();
                _folderProductionModel.ProductList = Helper.ConvertObjectToSelectList(_ifolderProductionContract.GetProductForFolder().Result);
                _folderProductionModel.UserList = Helper.ConvertObjectToSelectList(_ifolderProductionContract.GetUserList().Result);
                _folderProductionModel.RackNoList = Helper.ConvertObjectToSelectList(_ifolderProductionContract.GetRackList(0).Result);
                _folderProductionModel.ProductCodeList = Helper.ConvertObjectToSelectList(_ifolderProductionContract.GetProductList(0).Result);

                _folderProductionModel.DateFrom = DateTime.Now;
                _folderProductionModel.DateTo = DateTime.Now;
                return View(_folderProductionModel);
            }
            catch (Exception ex)
            {
                return Json("ProductOpStockList" + ex.Message);
            }
        }
        [HttpPost]
        public ActionResult ProductionLoadData(FolderPromotionalSearch _osearch)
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

                var result = _ifolderProductionContract.ProductionLoadData(_osearch).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }
        public ActionResult FolderStockList()
        {
            try
            {               
                _folderProductionModel = new FolderProductionModel();
                _folderProductionModel.ProductList = Helper.ConvertObjectToSelectList(_ifolderProductionContract.GetProductForFolder().Result);      
                _folderProductionModel.DateFrom = DateTime.Now;
                _folderProductionModel.DateTo = DateTime.Now;                
                return View(_folderProductionModel);
            }
            catch (Exception ex)
            {
                return Json("FolderStockList" + ex.Message);
            }
        }
        [HttpPost]
        public ActionResult LoadData(FolderPromotionalSearch _osearch)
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
                var result = _ifolderProductionContract.LoadData(_osearch).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }

    }
}
