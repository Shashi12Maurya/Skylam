using CrystalDecisions.CrystalReports.Engine;

using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.Dispatch.Models;
using ERP.Web.Areas.GRN.Models;
using ERP.Web.Areas.POGateEntry.Models;
using ERP.Web.Areas.Product.Models;
using ERP.Web.Areas.ProductOpeningStock.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;


namespace ERP.Web.Areas.POGateEntry.Controllers
{
    [AuthLogin]
    [Area("POGateEntry")]
    public class POGateEntryController : Controller
    {
        POGateEntryModel _oPOGateEntryModel = new POGateEntryModel();
        IHostingEnvironment _env;
        IPOGateContract _ipogate;

        public POGateEntryController(IHostingEnvironment env, IPOGateContract pogateentry)
        {
            _env = env;
            _ipogate = pogateentry;
        }


        //public ActionResult POGateEntryList()
        //{
        //    try
        //    {
        //        return View();
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("POGateEntryList " + ex.Message);
        //    }
        //}
        //public ActionResult POGateEntryList_Partial(String search)
        //{
        //    try
        //    {
        //        return PartialView("_POGateEntryList", _ipogate.GetPoGateEntryList(search).Result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("POGateEntryList_Partial " + ex.Message);
        //    }
        //}
        //public ActionResult POGateEntryList_Partial(long id)
        //{
        //    try
        //    {
        //        return PartialView("_POGateEntryList", _ipogate.GetPOChild(id).Result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("POGateEntryList_Partial " + ex.Message);
        //    }
        ////}

        //public JsonResult GetPOGateEntry(long id)

        //{
        //	try
        //	{
        //		return Json(_ipogate.GetPOGateid(id).Result);
        //	}
        //	catch (Exception ex)
        //	{
        //		return Json("POGateEntry " + ex.Message);
        //	}
        //}
        public JsonResult GetPOGateEntry(long id)
        {
            try
            {
                var poGateEntry = _ipogate.GetPOGateid(id).Result;
                return Json(poGateEntry);
            }
            catch (Exception ex)
            {

                return Json("POGateEntry " + ex.Message);
            }
        }

        [HttpGet]
        public ActionResult CreatePoGateEntry()
        {
            try
            {
                _oPOGateEntryModel = new POGateEntryModel();
                _oPOGateEntryModel.POGateEntryDate = DateTime.Now.Date;
                POGateEntryMaster _oPOGateEntryMaster = new POGateEntryMaster();
                _oPOGateEntryMaster.POGateEntryDate = DateTime.Now.Date;
                _oPOGateEntryMaster = _ipogate.GetPOGateEntryNo_Session(_oPOGateEntryMaster).Result;
                _oPOGateEntryModel.POGateEntryNO = _oPOGateEntryMaster.POGateEntryNO;
                return View("CreatePoGateEntry", _oPOGateEntryModel);
            }
            catch (Exception ex)
            {
                return Json("CreatePoGateEntry " + ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> SavePoGateEntry(IFormCollection formCollection, IList<IFormFile> files)
        {
            try
            {
                var poItemJson = formCollection["poItem"];
                if (string.IsNullOrEmpty(poItemJson))
                {
                    return BadRequest("poItem data is missing");
                }

                // Deserialize JSON to model
                POGateEntryModel _oPOGateEntryModel = JsonSerializer.Deserialize<POGateEntryModel>(poItemJson);

                POGateEntryMaster _oPOGateEntryMaster = new POGateEntryMaster();
                _oPOGateEntryMaster.POGateEntryNO = _oPOGateEntryModel.POGateEntryNO;
                _oPOGateEntryMaster.POGateEntryDate = DateTime.Now.Date;
                _oPOGateEntryMaster.DriverName = _oPOGateEntryModel.DriverName;
                _oPOGateEntryMaster.VechileNO = _oPOGateEntryModel.VechileNO;
                _oPOGateEntryMaster.MobileNo = _oPOGateEntryModel.MobileNo;
                _oPOGateEntryMaster.Remark = _oPOGateEntryModel.Remark;
                _oPOGateEntryMaster.SerialNo = _oPOGateEntryModel.SerialNo;
                _oPOGateEntryMaster.SupplierId = _oPOGateEntryModel.SupplierId;
                _oPOGateEntryMaster.EntryDateTime = DateTime.Now;
                _oPOGateEntryMaster.POIDS = 0;
                _oPOGateEntryMaster.PONOS = string.Join(",", _oPOGateEntryModel.POGateEntryChildModel.Select(c => c.PONO));
                _oPOGateEntryMaster.UserId = HttpContext.Session.GetInt32("userid").Value;
                _oPOGateEntryMaster.SessionYear = _oPOGateEntryModel.SessionYear;

                if (files.Count() > 0)
                {
                    List<POGateEntryFile> _lstPOGateEntryFile = new List<POGateEntryFile>();
                    long pogateentryfileid = _ipogate.GetNewPoGateEntryFileId().Result;

                    foreach (var file in files)
                    {
                        // Create a new instance for each file
                        var _oPOGateEntryFile = new POGateEntryFile();
                        _oPOGateEntryFile.POGateEntryFileId = pogateentryfileid;
                        var webRoot = _env.WebRootPath;
                        string pogateentryfilename = file.FileName;
                        _oPOGateEntryFile.FileName = pogateentryfilename;
                        int pos = file.FileName.LastIndexOf(".");
                        pogateentryfilename = file.FileName.Substring(0, pos);
                        
                        pogateentryfilename = file.FileName.Replace(pogateentryfilename, pogateentryfileid.ToString());
                        var uploads = Path.Combine("uploads/pogateentryfiles/", pogateentryfilename);
                        var path = Path.Combine(_env.WebRootPath, uploads);

                        using (var fileStream = new FileStream(path, FileMode.Create))
                        {
                            await file.CopyToAsync(fileStream);
                        }                        
                        _oPOGateEntryFile.FileLocation = uploads;
                        _oPOGateEntryFile.UploadDate = DateTime.Now;
                        _oPOGateEntryFile.UserId = HttpContext.Session.GetInt32("userid").Value;
                        _oPOGateEntryFile.SessionYear = Helper.Create_Session();
                        // Add the newly created instance to the list
                        _lstPOGateEntryFile.Add(_oPOGateEntryFile);
                        pogateentryfileid++; // Increment file ID for the next file
                    }
                    _oPOGateEntryMaster.POGateEntryFile = _lstPOGateEntryFile;
                }

                POGateEntryChild _oPOGateEntryChild;
                List<POGateEntryChild> icollection = new List<POGateEntryChild>();
                for (int i = 0; i < _oPOGateEntryModel.POGateEntryChildModel.Count; i++)
                {
                    _oPOGateEntryChild = new POGateEntryChild();
                    _oPOGateEntryChild.POGateEntryChildId = 0;
                    _oPOGateEntryChild.POGateEntryMasterId = _oPOGateEntryModel.POGateEntryMasterId;
                    _oPOGateEntryChild.POID = _oPOGateEntryModel.POGateEntryChildModel[i].POID;
                    _oPOGateEntryChild.PONO = _oPOGateEntryModel.POGateEntryChildModel[i].PONO;
                    lock (icollection)
                    {
                        icollection.Add(_oPOGateEntryChild);
                    }
                }
                _oPOGateEntryMaster.POGateEntryChild = icollection;
                APIPostResponse aPIPostResponse = new APIPostResponse();
                aPIPostResponse = _ipogate.Post(_oPOGateEntryMaster).Result;
                return Json(aPIPostResponse);
            }
            catch (Exception ex)
            {
                return Json("CreatePoGateEntry" + ex.Message);
            }
        }
        public ActionResult POGateEntryList()
        {
            try
            {
                POGateEntryModel _oPOGateEntryModel = new POGateEntryModel();
                _oPOGateEntryModel.SupplierList = Helper.ConvertObjectToSelectList(_ipogate.GetSupplierList().Result);
                _oPOGateEntryModel.DateFrom = DateTime.Now;
                _oPOGateEntryModel.DateTo = DateTime.Now;
                return View(_oPOGateEntryModel);
            }
            catch (Exception ex)
            {
                return Json("ProductOpStockList" + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadData(POGateEntrySearch _osearch)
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

                var result = _ipogate.LoadData(_osearch).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult POGateEntryFilesList(long id)
        {
            try
            {
                List<POGateEntryFile> _lstPOGateEntryFile = new List<POGateEntryFile>();
                _lstPOGateEntryFile = _ipogate.GetPOGateEntryFilesList(id).Result;
                return View("POGateEntryFilesList", _lstPOGateEntryFile);
            }
            catch (Exception ex)
            {
                return Json("PCDetails" + ex.Message);
            }
        }

        public ActionResult Delete(int id)
        {
            try
            {
                var result = _ipogate.Delete(id).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("DeleteDryer " + ex.Message);
            }
        }


    }
}

