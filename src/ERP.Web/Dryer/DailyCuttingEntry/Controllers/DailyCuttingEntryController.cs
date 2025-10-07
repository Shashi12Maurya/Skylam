using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MySqlX.XDevAPI.Common;
using ERP.Web.Areas.Dryer.Models;
using Microsoft.VisualBasic;

namespace ERP.Web
{
	[AuthLogin]
	[Area("DailyCuttingEntry")]
	public class DailyCuttingEntryController : Controller
	{
        DailyCuttingEntryModel _oDailyCuttingEntryModell = new DailyCuttingEntryModel();

		IHostingEnvironment _env;
        IDailyCuttingEntryContract _idailyentry;

		public DailyCuttingEntryController(IHostingEnvironment env, IDailyCuttingEntryContract DailyEntery)
		{
			_env = env;
			_idailyentry = DailyEntery;
		}
        [HttpGet]
        public ActionResult CreateDailyCuttingEntry()
        {
            try
            {
                DailyCuttingEntryModel _oDailyCuttingEntryModel = new DailyCuttingEntryModel();
                _oDailyCuttingEntryModel.EditMode = 0;
                _oDailyCuttingEntryModel.KraftPaperCuttingPlanNoList = Helper.ConvertObjectToSelectList(_idailyentry.GetCuttingPlanNOList().Result);
               
                _oDailyCuttingEntryModel.ShiftList = Helper.ConvertObjectToSelectList(_idailyentry.GetShiftList().Result);
                _oDailyCuttingEntryModel.DailyCuttingEntryDate = DateTime.Now;
                TblDailyCuttingEntryMaster _oTblDailyCuttingEntryMaster = new TblDailyCuttingEntryMaster();
                _oTblDailyCuttingEntryMaster.DailyCuttingEntryDate = DateTime.Now;
                _oTblDailyCuttingEntryMaster = _idailyentry.GetCuttingEntryNo(_oTblDailyCuttingEntryMaster).Result;
                _oDailyCuttingEntryModel.DailyCuttingEntryMasterId = 0;
                _oDailyCuttingEntryModel.SNo = _oTblDailyCuttingEntryMaster.SNo;
                _oDailyCuttingEntryModel.CuttingEntryNo = _oTblDailyCuttingEntryMaster.CuttingEntryNo;               
                return View("CreateDailyCuttingEntry", _oDailyCuttingEntryModel);
            }
            catch (Exception ex)
            {
                return Json("CreateDailyCuttingEntry " + ex.Message);
            }
        }

        public ActionResult KraftPaperCuttingPlanDetails_Partial(long KraftPaperCuttingPlanMasterId)
        {
            try
            {
                DailyCuttingEntryModel _oDailyCuttingEntryModel = new DailyCuttingEntryModel();
                List<ViewKraftPaperCuttingChild> _lstViewKPPlanForCuttingEntryChild = _idailyentry.KraftPaperCuttingPlanDetails(KraftPaperCuttingPlanMasterId).Result;
                _oDailyCuttingEntryModel.ViewKraftPaperCuttingChild = _lstViewKPPlanForCuttingEntryChild;
                return View("_CreateDailyCuttingEntry", _oDailyCuttingEntryModel);
            }
            catch (Exception ex)
            {
                return Json("DryerPlantDetails_Partial" + ex.Message);
            }
        }
        [HttpPost]
        public JsonResult SaveCuttingEntry([FromBody] DailyCuttingEntryModel _oDailyCuttingEntryModel)
        {
            try
            {
                bool status = false;
                TblDailyCuttingEntryMaster _oTblDailyCuttingEntryMaster = new TblDailyCuttingEntryMaster();
                if (_oDailyCuttingEntryModel.EditMode == 1)
                {
                    _oTblDailyCuttingEntryMaster.DailyCuttingEntryMasterId = _oDailyCuttingEntryModel.DailyCuttingEntryMasterId;
                    _oTblDailyCuttingEntryMaster.SNo = _oDailyCuttingEntryModel.SNo;
                }
                else
                {
                    _oTblDailyCuttingEntryMaster.DailyCuttingEntryMasterId = _idailyentry.GetNewDailyPlanMasterId().Result; ;
                }

                _oTblDailyCuttingEntryMaster.ShiftId = _oDailyCuttingEntryModel.ShiftId;
                _oTblDailyCuttingEntryMaster.CuttingEntryNo = _oDailyCuttingEntryModel.CuttingEntryNo;
                _oTblDailyCuttingEntryMaster.SessionYear = Helper.Create_Sort_Session();
                _oTblDailyCuttingEntryMaster.UserId = HttpContext.Session.GetInt32("userid").Value;
                _oTblDailyCuttingEntryMaster.EntryDate = DateTime.Now;
                _oTblDailyCuttingEntryMaster.DailyCuttingEntryDate = _oDailyCuttingEntryModel.DailyCuttingEntryDate;
                _oTblDailyCuttingEntryMaster.Remark = _oDailyCuttingEntryModel.Remark;
                _oTblDailyCuttingEntryMaster.KraftPaperCuttingPlanMasterId = _oDailyCuttingEntryModel.KraftPaperCuttingPlanMasterId;

                TblDailyCuttingEntryChild _oTblDailyCuttingEntryChild;
                List<TblDailyCuttingEntryChild> icollection = new List<TblDailyCuttingEntryChild>();
                long DailyCuttingEntryChildId = _idailyentry.GetNewDailyPlanChildId().Result;
                for (int i = 0; i < _oDailyCuttingEntryModel.DailyCuttingEntryChildModel.Count; i++)
                {
                    _oTblDailyCuttingEntryChild = new TblDailyCuttingEntryChild();
                    _oTblDailyCuttingEntryChild.DailyCuttingEntryChildId = DailyCuttingEntryChildId;
                    _oTblDailyCuttingEntryChild.DailyCuttingEntryMasterId = _oTblDailyCuttingEntryMaster.DailyCuttingEntryMasterId;
                    _oTblDailyCuttingEntryChild.KraftPaperId = _oDailyCuttingEntryModel.DailyCuttingEntryChildModel[i].KraftPaperId;
                    _oTblDailyCuttingEntryChild.KraftPaperCuttingPlanMasterId = _oDailyCuttingEntryModel.DailyCuttingEntryChildModel[i].KraftPaperCuttingPlanMasterId;
                    _oTblDailyCuttingEntryChild.Sno = _oDailyCuttingEntryModel.DailyCuttingEntryChildModel[i].Sno;
                    _oTblDailyCuttingEntryChild.NoOfRole = _oDailyCuttingEntryModel.DailyCuttingEntryChildModel[i].NoOfRole;
                    _oTblDailyCuttingEntryChild.NoOfCutting = _oDailyCuttingEntryModel.DailyCuttingEntryChildModel[i].NoOfCutting;
                    _oTblDailyCuttingEntryChild.RoleBatchNo = _oDailyCuttingEntryModel.DailyCuttingEntryChildModel[i].RoleBatchNo;
                    _oTblDailyCuttingEntryChild.Weight = _oDailyCuttingEntryModel.DailyCuttingEntryChildModel[i].Weight;


                    lock (icollection)
                    {
                        icollection.Add(_oTblDailyCuttingEntryChild);
                    }
                    DailyCuttingEntryChildId++;
                }
                _oTblDailyCuttingEntryMaster.TblDailyCuttingEntryChild = icollection;

                APIPostResponse aPIPostResponse = new APIPostResponse();
                aPIPostResponse = _idailyentry.Post(_oTblDailyCuttingEntryMaster).Result;
                return Json(aPIPostResponse);
            }
            catch (Exception ex)
            {
                return Json("Save " + ex.Message);
            }
        }
        public ActionResult DailyCuttingEntryList()
        {
            try
            {
                DailyCuttingEntryModel _oDailyCuttingEntryModel = new DailyCuttingEntryModel();
                _oDailyCuttingEntryModel.KraftPaperCuttingPlanNoList = Helper.ConvertObjectToSelectList(_idailyentry.GetCuttingPlanNO().Result);
         
                _oDailyCuttingEntryModel.ShiftList = Helper.ConvertObjectToSelectList(_idailyentry.GetShiftList().Result);
                _oDailyCuttingEntryModel.DailyCuttingEntryDateFrom = DateTime.Now.Date;
                _oDailyCuttingEntryModel.DailyCuttingEntryDateTo = DateTime.Now.Date;
              return View(_oDailyCuttingEntryModel);
            }
            catch (Exception ex)
            {
                return Json("DailyCuttingEntryList" + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadData(DryerSearch _osearch)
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
                var result = _idailyentry.LoadData(_osearch).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }
       
        public ActionResult DailyEntryDetailsList_Partial(long dailyCuttingEntryMasterId)
        {
            try
            {
                List<ViewDailyCuttingPlanList> _lstViewKraftPaperCuttingPlanDetails = new List<ViewDailyCuttingPlanList>();
                _lstViewKraftPaperCuttingPlanDetails = _idailyentry.CuttingPlanDetailsList(dailyCuttingEntryMasterId).Result;
                return View("_DailyEntryDetailsList", _lstViewKraftPaperCuttingPlanDetails);
            }
            catch (Exception ex)
            {
                return Json("KPCuttingPlanDetailsList_Partial" + ex.Message);
            }
        }
        public ActionResult Delete(int id)
        {
            try
            {
                var result = _idailyentry.Delete(id).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("DeleteDryer " + ex.Message);
            }
        }
        public ActionResult DailyCuttingEntryDetails()
        {
            try
            {
                DailyCuttingEntryModel _oDailyCuttingEntryModel = new DailyCuttingEntryModel();
                _oDailyCuttingEntryModel.KraftPaperCuttingPlanNoList = Helper.ConvertObjectToSelectList(_idailyentry.GetCuttingPlanNO().Result);
                _oDailyCuttingEntryModel.KraftPaperList = Helper.ConvertObjectToSelectList(_idailyentry.GetKraftPaperList().Result);

                _oDailyCuttingEntryModel.ShiftList = Helper.ConvertObjectToSelectList(_idailyentry.GetShiftList().Result);
                _oDailyCuttingEntryModel.DailyCuttingEntryDateFrom = DateTime.Now.Date;
                _oDailyCuttingEntryModel.DailyCuttingEntryDateTo = DateTime.Now.Date;
                return View(_oDailyCuttingEntryModel);
            }
            catch (Exception ex)
            {
                return Json("DailyCuttingEntryList" + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadDataDetails(DryerSearch _osearch)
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
                var result = _idailyentry.LoadDataDetails(_osearch).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }
       
        public JsonResult CheckRoleBatchNoExists(string roleBatchNo)
        {
            try
            {
                return Json(_idailyentry.CheckRoleBatchNo(roleBatchNo).Result);
            }
            catch (Exception ex)
            {
                return Json("CheckDuplicateOrder " + ex.Message);
            }
        }
    }
}


