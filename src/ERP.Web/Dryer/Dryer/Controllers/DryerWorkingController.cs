using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.Dryer.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace ERP.Web
{
	[AuthLogin]
	[Area("Dryer")]
	public class DryerWorkingController : Controller
	{
        DryerDailyEntryModel _oDryerDailyEnteryModel = new DryerDailyEntryModel();

		IHostingEnvironment _env;
        IDryerDailyEntryContract _idryerdailyentery;

		public DryerWorkingController(IHostingEnvironment env, IDryerDailyEntryContract dryerDailyEntery)
		{
			_env = env;
            _idryerdailyentery = dryerDailyEntery;
		}
        [HttpGet]
        public ActionResult CreateDryerDailyEntry()
        {
            try
            {
                _oDryerDailyEnteryModel = new DryerDailyEntryModel();
                _oDryerDailyEnteryModel.EditMode = 0;
                _oDryerDailyEnteryModel.DryerPlanNoList = Helper.ConvertObjectToSelectList(_idryerdailyentery.GetDryerPlanNOList().Result);
                _oDryerDailyEnteryModel.ItemCodeList = Helper.ConvertObjectToSelectList(_idryerdailyentery.GetItemCodeList().Result);
                _oDryerDailyEnteryModel.ShiftList = Helper.ConvertObjectToSelectList(_idryerdailyentery.GetShiftList().Result);
                _oDryerDailyEnteryModel.DryerDailyEnteryDate = DateTime.Now;
                TblDryerDailyEntryMaster _oTblDryerDailyEntryMaster = new TblDryerDailyEntryMaster();
                _oTblDryerDailyEntryMaster.DryerDailyEnteryDate = DateTime.Now;
                _oTblDryerDailyEntryMaster = _idryerdailyentery.GetDryerEntryNo_Session(_oTblDryerDailyEntryMaster).Result;
                _oDryerDailyEnteryModel.DryerDailyEnteryMasterId = 0;
                _oDryerDailyEnteryModel.SNo = _oTblDryerDailyEntryMaster.SNo;
                _oDryerDailyEnteryModel.DryerEnteryNo = _oTblDryerDailyEntryMaster.DryerEnteryNo;               
                return View("CreateDryerDailyEntry", _oDryerDailyEnteryModel);
            }
            catch (Exception ex)
            {
                return Json("CreateDryerDailyEntry " + ex.Message);
            }
        }

        public ActionResult DryerPlantDetails_Partial(long dryerPlanMasterId)
        {
            try
            {
                _oDryerDailyEnteryModel = new DryerDailyEntryModel();
                _oDryerDailyEnteryModel.RackNoList = Helper.ConvertObjectToSelectList(_idryerdailyentery.GetRackList().Result);
                _oDryerDailyEnteryModel.RackID = 1;
                List<ViewDryerPlanForDryerEntryChild> _lstViewDryerPlanForDryerEntryChild = _idryerdailyentery.DryerPlanDetails(dryerPlanMasterId).Result;
                _oDryerDailyEnteryModel.ViewDryerPlanForDryerEntryChild = _lstViewDryerPlanForDryerEntryChild;
                return View("_CreateDryerDailyEntry", _oDryerDailyEnteryModel);
            }
            catch (Exception ex)
            {
                return Json("DryerPlantDetails_Partial" + ex.Message);
            }
        }
        [HttpPost]
        public JsonResult Save([FromBody] DryerDailyEntryModel _oDryerDailyEnteryModel)
        {
            try
            {
                bool status = false;
                TblDryerDailyEntryMaster _oTblDryerDailyEntryMaster = new TblDryerDailyEntryMaster();
                if (_oDryerDailyEnteryModel.EditMode == 1)
                {
                    _oTblDryerDailyEntryMaster.DryerDailyEnteryMasterId = _oDryerDailyEnteryModel.DryerDailyEnteryMasterId;
                    _oTblDryerDailyEntryMaster.SNo = _oDryerDailyEnteryModel.SNo;
                }
                else
                {
                    _oTblDryerDailyEntryMaster.DryerDailyEnteryMasterId = 0;
                }

                _oTblDryerDailyEntryMaster.ShiftId = _oDryerDailyEnteryModel.ShiftId;
                _oTblDryerDailyEntryMaster.DryerEnteryNo = _oDryerDailyEnteryModel.DryerEnteryNo;
                _oTblDryerDailyEntryMaster.SessionYear = Helper.Create_Sort_Session();
                _oTblDryerDailyEntryMaster.UserId = HttpContext.Session.GetInt32("userid").Value;
                _oTblDryerDailyEntryMaster.EntryDate = DateTime.Now.Date;
                if (DateTime.Now.Hour < 8)
                    _oTblDryerDailyEntryMaster.DryerDailyEnteryDate = DateTime.Now.Date.AddDays(-1);
                else
                    _oTblDryerDailyEntryMaster.DryerDailyEnteryDate = DateTime.Now;
                _oTblDryerDailyEntryMaster.Remark = _oDryerDailyEnteryModel.Remark;
                _oTblDryerDailyEntryMaster.DryerPlanMasterId = _oDryerDailyEnteryModel.DryerPlanMasterId;
                _oTblDryerDailyEntryMaster.DryerTypeId = _oDryerDailyEnteryModel.DryerTypeId;

                TblDryerDailyEntryChild _oTblDryerDailyEnteryChild;
                List<TblDryerDailyEntryChild> icollection = new List<TblDryerDailyEntryChild>();

                for (int i = 0; i < _oDryerDailyEnteryModel.DryerDailyEntryChildModel.Count; i++)
                {
                    _oTblDryerDailyEnteryChild = new TblDryerDailyEntryChild();
                    _oTblDryerDailyEnteryChild.DryerDailyEnteryChildId = 0;
                    _oTblDryerDailyEnteryChild.DryerDailyEnteryMasterId = _oDryerDailyEnteryModel.DryerDailyEnteryMasterId;
                    _oTblDryerDailyEnteryChild.MasterCode = _oDryerDailyEnteryModel.DryerDailyEntryChildModel[i].Master_Code;
                    _oTblDryerDailyEnteryChild.NoOfSheets = _oDryerDailyEnteryModel.DryerDailyEntryChildModel[i].NoOfSheets;
                    _oTblDryerDailyEnteryChild.Remarks = _oDryerDailyEnteryModel.DryerDailyEntryChildModel[i].Remarks;
                    _oTblDryerDailyEnteryChild.OrderID = _oDryerDailyEnteryModel.DryerDailyEntryChildModel[i].OrderID;
                    _oTblDryerDailyEnteryChild.ItemID = _oDryerDailyEnteryModel.DryerDailyEntryChildModel[i].ItemID;
                    _oTblDryerDailyEnteryChild.DryerPlanChildId = _oDryerDailyEnteryModel.DryerDailyEntryChildModel[i].DryerPlanChildId;
                    _oTblDryerDailyEnteryChild.Roll = _oDryerDailyEnteryModel.DryerDailyEntryChildModel[i].Roll;
                    _oTblDryerDailyEnteryChild.RackID = _oDryerDailyEnteryModel.DryerDailyEntryChildModel[i].RackID;
                    _oTblDryerDailyEnteryChild.RCId = _oDryerDailyEnteryModel.DryerDailyEntryChildModel[i].RCId;

                    lock (icollection)
                    {
                        icollection.Add(_oTblDryerDailyEnteryChild);
                    }
                }
                _oTblDryerDailyEntryMaster.TblDryerDailyEntryChild = icollection;

                APIPostResponse aPIPostResponse = new APIPostResponse();
                aPIPostResponse = _idryerdailyentery.Post(_oTblDryerDailyEntryMaster).Result;
                return Json(aPIPostResponse);
            }
            catch (Exception ex)
            {
                return Json("Save " + ex.Message);
            }
        }
        public ActionResult DryerDailyEntryList()
		{
			try
			{
                DryerDailyEntryModel _oDryerDailyEnteryModel = new DryerDailyEntryModel();
				_oDryerDailyEnteryModel.ItemCodeList = Helper.ConvertObjectToSelectList(_idryerdailyentery.GetItemCodeList().Result);
				_oDryerDailyEnteryModel.ShiftList = Helper.ConvertObjectToSelectList(_idryerdailyentery.GetShiftList().Result);
				_oDryerDailyEnteryModel.DryerDailyEnteryDateFrom = DateTime.Now.Date;
				_oDryerDailyEnteryModel.DryerDailyEnteryDateTo = DateTime.Now.Date;
                _oDryerDailyEnteryModel.DryerTypeList = Helper.ConvertObjectToSelectList(_idryerdailyentery.GetDryerTypeList().Result);
                return View(_oDryerDailyEnteryModel);
			}
			catch (Exception ex)
			{
				return Json("DryerDailyEntryList" + ex.Message);
			}
		}

        [HttpPost]
        public ActionResult LoadData(DryerDailySearch _osearch)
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
                var result = _idryerdailyentery.LoadData(_osearch).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }
        public ActionResult DryerEntryDetailsList_Partial(long dryerDailyEnteryMasterId)
        {
            try
            {
                List<ViewDryerDailyEntryDetails> _lstViewDryerPlanNoDetails = new List<ViewDryerDailyEntryDetails>();
                _lstViewDryerPlanNoDetails = _idryerdailyentery.DryerEntryDetailsList(dryerDailyEnteryMasterId).Result;
                return View("_DryerEntryDetailsList", _lstViewDryerPlanNoDetails);
            }
            catch (Exception ex)
            {
                return Json("DryerPlanDetailsList_Partial" + ex.Message);
            }
        }
        public ActionResult DeleteDryer(int id)
        {
            try
            {
                var result = _idryerdailyentery.Delete(id).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("DeleteDryer " + ex.Message);
            }
        }
        public ActionResult AcRoomStockList()
        {
            try
            {
                DryerDailyEntryModel _oDryerDailyEnteryModel = new DryerDailyEntryModel();
                _oDryerDailyEnteryModel.ItemCodeList = Helper.ConvertObjectToSelectList(_idryerdailyentery.GetItemCodeList().Result);

                return View(_oDryerDailyEnteryModel);
            }
            catch (Exception ex)
            {
                return Json("AcRoomStockList" + ex.Message);
            }
        }
        [HttpPost]
        public ActionResult LoadDataAcRoomStockList(DryerDailySearch _osearch)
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

                var result = _idryerdailyentery.LoadDataAcRoomStockList(_osearch).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }

        public ActionResult DryerDailyMasterCodeList()
        {
            try
            {
                DryerDailyEntryModel _oDryerDailyEnteryModel = new DryerDailyEntryModel();
                _oDryerDailyEnteryModel.ItemCodeList = Helper.ConvertObjectToSelectList(_idryerdailyentery.GetItemCodeList().Result);
                _oDryerDailyEnteryModel.ShiftList = Helper.ConvertObjectToSelectList(_idryerdailyentery.GetShiftList().Result);
                _oDryerDailyEnteryModel.DryerDailyEnteryDateFrom = DateTime.Now.Date;
                _oDryerDailyEnteryModel.DryerDailyEnteryDateTo = DateTime.Now.Date;
                return View(_oDryerDailyEnteryModel);
            }
            catch (Exception ex)
            {
                return Json("DryerDailyMasterCodeList" + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadDataMasterCode(DryerDailySearch _osearch)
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
                var result = _idryerdailyentery.LoadDataMasterCode(_osearch).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }

    }
}

