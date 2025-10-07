using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.OpeningStock.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace ERP.Web.Areas.OpeningStock.Controllers
{
    [AuthLogin]
    [Area("OpeningStock")]
    public class OpeningStockController : Controller
    {
        OpeningStockModel _OpStockmodel = new OpeningStockModel();
        IHostingEnvironment _env;
        IOpeningStockContract _iopstock;

        public OpeningStockController(IHostingEnvironment env, IOpeningStockContract ops)
        {
            _env = env;
            _iopstock = ops;
        }

        public ActionResult OpStockList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("OpStockList " + ex.Message);
            }
        }

        public ActionResult OpStockList_Partial(string search)
        {
            try
            {
                return PartialView("_OpStockList", _iopstock.GetViewOpStockDetails(search).Result);

            }
            catch (Exception ex)
            {
                return Json("OpStockList_Partial " + ex.Message);
            }
        }

        public JsonResult GetRMSubCategoryList(long rmcatid)
        {
            try
            {
                return Json(_iopstock.GetRMSubCategoryList(rmcatid).Result);

            }
            catch (Exception ex)
            {
                return Json("GetRMSubCategoryList " + ex.Message);
            }
        }

        public JsonResult GetRMList(int rmscatid)
        {
            try
            {
                return Json(_iopstock.GetRMList(rmscatid).Result);

            }
            catch (Exception ex)
            {
                return Json("GetRMList " + ex.Message);
            }
        }

        public JsonResult GetSupplierList(long ritemid)
        {
            try
            {
                return Json(_iopstock.GetSupplierList(ritemid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetSupplierList " + ex.Message);
            }
        }

        public JsonResult GetRackList(long storeid)
        {
            try
            {
                return Json(_iopstock.GetRackList(storeid).Result);

            }
            catch (Exception ex)
            {
                return Json("GetRackList " + ex.Message);
            }
        }

        public JsonResult GetRItemShow(long ritemid)
        {
            try
            {
                return Json(_iopstock.GetRItemShow(ritemid).Result);

            }
            catch (Exception ex)
            {
                return Json("GetRItemShow " + ex.Message);
            }
        }

        //public JsonResult GetOpStockDetails(long ritemid)
        //{
        //    return Json(_iopstock.GetOpStockDetails(ritemid).Result);
        //}

        public ActionResult CreateOpStock_Partial(long ritemid)
        {
            try
            {
                List<ViewOpStockDetails> _vOpStock = new List<ViewOpStockDetails>();
                _vOpStock = _iopstock.GetOpStockDetails(ritemid).Result;

                //List<OpeningStockModel> _ListOpStockModel = new List<OpeningStockModel>();
                //OpeningStockModel _Opsmodel;
                //for (int i = 0; i < _vOpStock.Count; i++)
                //{
                //    _Opsmodel = new OpeningStockModel();
                //    _Opsmodel.SupplierName = _vOpStock[i].SupplierName;
                //    _Opsmodel.RackNo = _vOpStock[i].RackNo;
                //    _Opsmodel.OpeningStockQtyUnit = _vOpStock[i].OpeningStockQty + " " + _vOpStock[i].CostUnitSName;
                //    _Opsmodel.Side = _vOpStock[i].Side;
                //    _ListOpStockModel.Add(_Opsmodel);
                //}
                //return View("_CreateOpStock", _ListOpStockModel);
                return View("_CreateOpStock", _vOpStock);
            }
            catch (Exception ex)
            {
                return Json("CreateOpStock_Partial " + ex.Message);
            }
        }

        public ActionResult CreateOpStock()
        {
            try
            {
                _OpStockmodel = new OpeningStockModel();
                //_OpStockmodel.RMCategoryList = Helper.ConvertObjectToSelectList(_iopstock.GetRMCategoryList().Result);
                //_OpStockmodel.RMSubCategoryList = Helper.FillDropDownList_Empty();
                //_OpStockmodel.RMList = Helper.FillDropDownList_Empty();
                _OpStockmodel.RMList = Helper.ConvertObjectToSelectList(_iopstock.GetRMList().Result);
                _OpStockmodel.StoreNameList = Helper.ConvertObjectToSelectList(_iopstock.GetStoreList().Result);

                _OpStockmodel.SupplierList = Helper.FillDropDownList_Empty();
                _OpStockmodel.RackNoList = Helper.FillDropDownList_Empty();
                _OpStockmodel.OpeningStockEntryDate = DateTime.Now.Date;

                int IsBatchOfRM = _iopstock.GetIsBatchOfRM().Result;
                string batch = "";
                if (IsBatchOfRM == 1)
                {
                    batch = DateTime.Now.Date.Day.ToString("d2") + DateTime.Now.Date.Month.ToString("d2") + DateTime.Now.Date.ToString("yyyy");
                }
                else
                {
                    batch = "NA";
                }
                _OpStockmodel.LotNo = batch;

                return View(_OpStockmodel);
            }
            catch (Exception ex)
            {
                return Json("CreateOpStock " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult CreateOpStock(OpeningStockModel OpStockM)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _iopstock.CheckDuplicate(OpStockM.RitemID, OpStockM.SupplierID, OpStockM.RackID).Result;
                    if (duplicate == 0)
                    {
                        OpeningStockDetails _opstockdetails = new OpeningStockDetails();
                        _opstockdetails.OpeningStockID = _iopstock.GetNewOpStockId().Result;
                        _opstockdetails.RitemID = OpStockM.RitemID;
                        _opstockdetails.SupplierID = OpStockM.SupplierID;
                        _opstockdetails.RackID = OpStockM.RackID;
                        _opstockdetails.OpeningStockQty = OpStockM.OpeningStockQty;
                        if (OpStockM.OpeningStockEntryDate <= DateTime.Now.Date)
                        {
                            _opstockdetails.OpeningStockEntryDate = OpStockM.OpeningStockEntryDate;
                        }
                        else
                        {
                            object err = "1";
                            return BadRequest(err);
                        }
                        _opstockdetails.EntryDate = DateTime.Now.Date;
                        _opstockdetails.SessionYear = Helper.Create_Session();
                        _opstockdetails.UserID = HttpContext.Session.GetInt32("userid").Value;
                        _opstockdetails.Side = OpStockM.Side;
                        _opstockdetails.LotNo = OpStockM.LotNo;
                        _opstockdetails.Rate = OpStockM.Rate;
                        _opstockdetails.Amount = OpStockM.Amount;
                        string result = _iopstock.Post(_opstockdetails).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        object err = "1";
                        return BadRequest(err);
                    }
                }
                return View(OpStockM);
            }
            catch (Exception ex)
            {
                return Json("CreateOpStock " + ex.Message);
            }
        }

        public ActionResult DeleteOpStock(int opstockid)
        {
            try
            {
                _iopstock.Delete(opstockid);
                //return RedirectToAction("OpStockList");
                return Ok();
            }
            catch (Exception ex)
            {
                return Json("DeleteOpStock " + ex.Message);
            }
        }

        public JsonResult GetRMSuppRate(long ritemid, long suppid)
        {
            try
            {
                return Json(_iopstock.RMSuppRate(ritemid, suppid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRMSuppRate " + ex.Message);
            }
        }


        public JsonResult RefreshStore()
        {
            try
            {
                return Json(_iopstock.GetStoreList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshStore " + ex.Message);
            }
        }

        //public ActionResult EditOpStock(int id)
        //{
        //    OpeningStockDetails _opstockdetails = new OpeningStockDetails();
        //    _opstockdetails = _iopstock.Get(id).Result;

        //    _OpStockmodel = new OpeningStockModel();
        //    _OpStockmodel.RMCategoryList = Helper.ConvertObjectToSelectList(_iopstock.GetRMCategoryList().Result);

        //    //_OpStockmodel.RackId = _opstockdetails.RackId;
        //    //_OpStockmodel.RackNo = _opstockdetails.RackNo;
        //    //_OpStockmodel.Remark = _opstockdetails.Remark;
        //    //_OpStockmodel.CategoryID = _opstockdetails.CategoryID;

        //    return View(_OpStockmodel);
        //}

        //[HttpPost, ActionName("EditOpStock")]
        //public IActionResult EditOpStock(OpeningStockModel OpStockM)
        //{
        //    try
        //    {
        //        //if (ModelState.IsValid)
        //        //{
        //            OpeningStockDetails _opstockdetails = new OpeningStockDetails();
        //            //_opstockdetails.RackId = rackm.RackId;
        //            //_opstockdetails.Remark = rackm.Remark;
        //            string result = _iopstock.Put(_opstockdetails).Result;
        //            ModelState.Clear();
        //            return Ok(result);
        //        //}
        //        return View(OpStockM);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex.Message);
        //    }
        //}
        [HttpPost]
        public JsonResult UpdateOPStockRate([FromBody] List<OpeningStockModel> OpStockM)
        {
            try
            {
                OpeningStockDetails _openingStockDetails;
                List<OpeningStockDetails> icollection = new List<OpeningStockDetails>();
                for (int i = 0; i < OpStockM.Count; i++)
                {
                    _openingStockDetails = new OpeningStockDetails();
                    _openingStockDetails.OpeningStockID = OpStockM[i].OpeningStockID;
                    _openingStockDetails.Rate = OpStockM[i].Rate;
                    _openingStockDetails.Amount = OpStockM[i].Amount;
                    lock (icollection)
                    {
                        icollection.Add(_openingStockDetails);
                    }
                }
                string result = _iopstock.UpdateOPStockRate(icollection).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("UpdateOPStockRate " + ex.Message);
            }
        }

    }
}
