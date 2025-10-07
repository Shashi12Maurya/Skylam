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

namespace ERP.Web.Areas.Dryer.Controllers
{
    [AuthLogin]
    [Area("DryerPlan")]
    public class DryerPlanController : Controller
    {
        DryerModel _oDryerModel = new DryerModel();
        IHostingEnvironment _env;
        IDryerContract _idryer;

        public DryerPlanController(IHostingEnvironment env, IDryerContract dryer)
        {
            _env = env;
            _idryer = dryer;
        }

        public ActionResult DryerPlan()
        {
            try
            {
                DryerModel _oDryerModel = new DryerModel();
                _oDryerModel.DryerTypeList = Helper.ConvertObjectToSelectList(_idryer.GetDryerTypeList().Result);
                _oDryerModel.ItemCodeList = Helper.ConvertObjectToSelectList(_idryer.GetItemCodeList().Result);
                _oDryerModel.DryerPlanDate = DateTime.Now.Date;
                TblDryerPlanMaster _oTblDryerPlanMaster = new TblDryerPlanMaster();
                _oTblDryerPlanMaster.DryerPlanDate= DateTime.Now.Date;
                _oTblDryerPlanMaster = _idryer.GetDryerPlanNo(_oTblDryerPlanMaster).Result;
                _oDryerModel.DryerPlanNo = _oTblDryerPlanMaster.DryerPlanNo;
                return View(_oDryerModel);
            }
            catch (Exception ex)
            {
                return Json("DryerPlan " + ex.Message);
            }
        }
        [HttpPost]
        public ActionResult DryerPlan_Partial(DryerSearch _Obj)
        {
            try
            {
                DryerModel _oDryerModel = new DryerModel();
                _oDryerModel.ViewOrderForDryerPlan = _idryer.DryerPlan(_Obj).Result;
                _oDryerModel.RCList = Helper.ConvertObjectToSelectList(_idryer.GetRCList().Result);
                return View("_DryerPlan", _oDryerModel);
            }
            catch (Exception ex)
            {
                return Json("DryerPlan_Partial " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult Save([FromBody] DryerModel _oDryerModel)
        {
            try
            {
                bool status = false;
                TblDryerPlanMaster _oTblDryerPlanMaster = new TblDryerPlanMaster();
                _oTblDryerPlanMaster.DryerPlanMasterId = 0;
                _oTblDryerPlanMaster.ShiftId = _oDryerModel.ShiftId;
                _oTblDryerPlanMaster.DryerPlanNo = _oDryerModel.DryerPlanNo;
                _oTblDryerPlanMaster.SessionYear = Helper.Create_Sort_Session();
                _oTblDryerPlanMaster.UserId = HttpContext.Session.GetInt32("userid").Value;
                _oTblDryerPlanMaster.EntryDate = DateTime.Now.Date;
                _oTblDryerPlanMaster.DryerPlanDate = DateTime.Now;
                _oTblDryerPlanMaster.Remark = _oDryerModel.Remark;
                _oTblDryerPlanMaster.TotalQty = _oDryerModel.TotalQty;
                _oTblDryerPlanMaster.DryerTypeId = _oDryerModel.DryerTypeId;

                TblDryerPlanChild _oTblDryerPlanChild;
                List<TblDryerPlanChild> icollection = new List<TblDryerPlanChild>();

                for (int i = 0; i < _oDryerModel.DryerPlanChildModel.Count; i++)
                {
                    _oTblDryerPlanChild = new TblDryerPlanChild();
                    _oTblDryerPlanChild.DryerPlanChildId = 0;
                    _oTblDryerPlanChild.DryerPlanMasterId = _oDryerModel.DryerPlanMasterId;
                    _oTblDryerPlanChild.MasterCode = _oDryerModel.DryerPlanChildModel[i].Master_Code;
                    _oTblDryerPlanChild.NoOfSheets = _oDryerModel.DryerPlanChildModel[i].NoOfSheets;
                    _oTblDryerPlanChild.Remarks = _oDryerModel.DryerPlanChildModel[i].Remarks;
                    _oTblDryerPlanChild.OrderID = _oDryerModel.DryerPlanChildModel[i].OrderID;
                    _oTblDryerPlanChild.ItemID = _oDryerModel.DryerPlanChildModel[i].ItemID;
                    _oTblDryerPlanChild.RCId = _oDryerModel.DryerPlanChildModel[i].RCId;

                    lock (icollection)
                    {
                        icollection.Add(_oTblDryerPlanChild);
                    }
                }
                _oTblDryerPlanMaster.TblDryerPlanChild = icollection;

                APIPostResponse aPIPostResponse = new APIPostResponse();
                aPIPostResponse = _idryer.Post(_oTblDryerPlanMaster).Result;
                return Json(aPIPostResponse);
            }
            catch (Exception ex)
            {
                return Json("Save " + ex.Message);
            }
        }

        public ActionResult DryerPlanList()
        {
            try
            {
                DryerModel _oDryerModel = new DryerModel();
                _oDryerModel.DryerTypeList = Helper.ConvertObjectToSelectList(_idryer.GetDryerTypeList().Result);
                _oDryerModel.UserList = Helper.ConvertObjectToSelectList(_idryer.GetUserList().Result);
                _oDryerModel.ItemCodeList = Helper.ConvertObjectToSelectList(_idryer.GetItemCodeList().Result);
                _oDryerModel.DryerPlanDateFrom = DateTime.Now.Date;
                _oDryerModel.DryerPlanDateTo = DateTime.Now.Date;
                return View(_oDryerModel);
            }
            catch (Exception ex)
            {
                return Json("DryerPlanList " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadDataDryerPlan(DryerSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _idryer.LoadDataDryerPlan(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("POList_Partial " + ex.Message);
            }
        }
        public ActionResult DeleteDryerPlan(int id)
        {
            try
            {
                var result = _idryer.Delete(id).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("DeleteDryer " + ex.Message);
            }
        }
        public ActionResult DryerPlanDetailsList_Partial(long dryerPlanMasterId)
        {
            try
            {
                List<ViewDryerPlanDetails> _lstViewDryerPlanNoDetails = new List<ViewDryerPlanDetails>();
                _lstViewDryerPlanNoDetails = _idryer.DryerPlanDetailsList(dryerPlanMasterId).Result;
                return View("_DryerPlanDetailsList", _lstViewDryerPlanNoDetails);
            }
            catch (Exception ex)
            {
                return Json("DryerPlanDetailsList_Partial" + ex.Message);
            }
        }
    }
}
