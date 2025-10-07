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
using ERP.Web.Areas.KraftPaperCuttingPlan.Models;

namespace ERP.Web.Areas.Dryer.Controllers
{
    [AuthLogin]
    [Area("KraftPaperCuttingPlan")]
    public class KraftPaperCuttingPlanController : Controller
    {
        KraftPaperCuttingPlanModel _oCuttingPlanModel = new KraftPaperCuttingPlanModel();
        IHostingEnvironment _env;
        IKraftPaperCuttingPlanContract _iCuttingPlan;

        public KraftPaperCuttingPlanController(IHostingEnvironment env, IKraftPaperCuttingPlanContract CuttingPlan)
        {
            _env = env;
            _iCuttingPlan = CuttingPlan;
        }

        public ActionResult KraftPaperCuttingPlan()
        {
            try
            {
                KraftPaperCuttingPlanModel _oCuttingPlanModel = new KraftPaperCuttingPlanModel();
                _oCuttingPlanModel.DryerTypeList = Helper.ConvertObjectToSelectList(_iCuttingPlan.GetDryerTypeList().Result);
                _oCuttingPlanModel.KraftPaperList = Helper.ConvertObjectToSelectList(_iCuttingPlan.GetKraftPaperList().Result);
                _oCuttingPlanModel.ShiftList = Helper.ConvertObjectToSelectList(_iCuttingPlan.GetShiftList().Result);
                _oCuttingPlanModel.KraftPaperCuttingPlanDate = DateTime.Now.Date;
                _oCuttingPlanModel.KraftPaperCuttingPlanForDate = DateTime.Now.Date;
                TblKraftPaperCuttingPlanMaster _oTblKraftPaperCuttingPlanMaster = new TblKraftPaperCuttingPlanMaster();
                _oTblKraftPaperCuttingPlanMaster.KraftPaperCuttingPlanDate = DateTime.Now.Date;
                _oTblKraftPaperCuttingPlanMaster.KraftPaperCuttingPlanForDate = DateTime.Now.Date;
                _oCuttingPlanModel.KraftPaperCuttingPlanNo = _iCuttingPlan.GetKraftPaperCuttingPlanNo().Result;
                return View(_oCuttingPlanModel);
            }
            catch (Exception ex)
            {
                return Json("DryerPlan " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult Save([FromBody] KraftPaperCuttingPlanModel _oKPCuttingPlanModel)
        {
            try
            {
                bool status = false;
                TblKraftPaperCuttingPlanMaster _oTblKPCuttingPlanMaster = new TblKraftPaperCuttingPlanMaster();

                if (_oKPCuttingPlanModel.EditMode == 1)
                {
                    _oTblKPCuttingPlanMaster.KraftPaperCuttingPlanMasterId = _oKPCuttingPlanModel.KraftPaperCuttingPlanMasterId;
                    _oTblKPCuttingPlanMaster.SNo = _oKPCuttingPlanModel.SNo;
                }
                else
                {
                    _oTblKPCuttingPlanMaster.KraftPaperCuttingPlanMasterId = _iCuttingPlan.GetNewPlanMasterID().Result;
                }
                _oTblKPCuttingPlanMaster.ShiftId = _oKPCuttingPlanModel.ShiftId;
                _oTblKPCuttingPlanMaster.KraftPaperCuttingPlanNo = _oKPCuttingPlanModel.KraftPaperCuttingPlanNo;
                _oTblKPCuttingPlanMaster.SessionYear = Helper.Create_Session();
                _oTblKPCuttingPlanMaster.UserId = HttpContext.Session.GetInt32("userid").Value;
                _oTblKPCuttingPlanMaster.EntryDate = DateTime.Now;
                _oTblKPCuttingPlanMaster.KraftPaperCuttingPlanDate = DateTime.Now.Date;
                _oTblKPCuttingPlanMaster.KraftPaperCuttingPlanForDate = _oKPCuttingPlanModel.KraftPaperCuttingPlanForDate;
                _oTblKPCuttingPlanMaster.Remark = _oKPCuttingPlanModel.Remark;
                _oTblKPCuttingPlanMaster.DryerTypeId = _oKPCuttingPlanModel.DryerTypeId;

                TblKraftPaperCuttingPlanChild _oTblKPCuttingPlanChild;
                List<TblKraftPaperCuttingPlanChild> icollection = new List<TblKraftPaperCuttingPlanChild>();
                long KraftPaperCuttingPlanChildId = _iCuttingPlan.GetPlanChildID().Result;
                for (int i = 0; i < _oKPCuttingPlanModel.KraftPaperCuttingPlanChildModel.Count; i++)
                {
                    _oTblKPCuttingPlanChild = new TblKraftPaperCuttingPlanChild();
                    _oTblKPCuttingPlanChild.KraftPaperCuttingPlanChildId = KraftPaperCuttingPlanChildId;
                    _oTblKPCuttingPlanChild.KraftPaperCuttingPlanMasterId = _oKPCuttingPlanModel.KraftPaperCuttingPlanMasterId;
                    _oTblKPCuttingPlanChild.KraftPaperId = _oKPCuttingPlanModel.KraftPaperCuttingPlanChildModel[i].KraftPaperId;
                    _oTblKPCuttingPlanChild.NoOfRole = _oKPCuttingPlanModel.KraftPaperCuttingPlanChildModel[i].NoOfRole;
                    _oTblKPCuttingPlanChild.SNo = i + 1;

                    lock (icollection)
                    {
                        icollection.Add(_oTblKPCuttingPlanChild);
                    }
                    KraftPaperCuttingPlanChildId++;
                }
                _oTblKPCuttingPlanMaster.TblKraftPaperCuttingPlanChild = icollection;

                APIPostResponse aPIPostResponse = new APIPostResponse();
                aPIPostResponse = _iCuttingPlan.Post(_oTblKPCuttingPlanMaster).Result;
                return Json(aPIPostResponse);
            }
            catch (Exception ex)
            {
                return Json("Save " + ex.Message);
            }
        }

        public ActionResult KraftPaperCuttingPlanList()
        {
            try
            {
                KraftPaperCuttingPlanModel _oCuttingPlanModel = new KraftPaperCuttingPlanModel();

                _oCuttingPlanModel.DryerTypeList = Helper.ConvertObjectToSelectList(_iCuttingPlan.GetDryerTypeList().Result);
                _oCuttingPlanModel.KraftPaperList = Helper.ConvertObjectToSelectList(_iCuttingPlan.GetKraftPaperList().Result);
                _oCuttingPlanModel.ShiftList = Helper.ConvertObjectToSelectList(_iCuttingPlan.GetShiftList().Result);
                _oCuttingPlanModel.KraftPaperCuttingPlanDateFrom = DateTime.Now.Date;
                _oCuttingPlanModel.KraftPaperCuttingPlanDateTo = DateTime.Now.Date;
                return View(_oCuttingPlanModel);
            }
            catch (Exception ex)
            {
                return Json("KraftPaperCuttingPlan " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadDataKPPlan(DryerSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _iCuttingPlan.LoadDataKPPlan(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("POList_Partial " + ex.Message);
            }
        }
        public ActionResult KPCuttingPlan(int id)
        {
            try
            {
                var result = _iCuttingPlan.Delete(id).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("DeleteDryer " + ex.Message);
            }
        }
        public ActionResult KPCuttingPlanDetailsList_Partial(long kraftPaperCuttingPlanMasterId)
        {
            try
            {
                List<ViewKraftPaperCuttingPlanDetails> _lstViewKraftPaperCuttingPlanDetails = new List<ViewKraftPaperCuttingPlanDetails>();
                _lstViewKraftPaperCuttingPlanDetails = _iCuttingPlan.KPCuttingPlanDetailsList(kraftPaperCuttingPlanMasterId).Result;
                return View("_KPCuttingPlanDetailsList", _lstViewKraftPaperCuttingPlanDetails);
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
                var result = _iCuttingPlan.Delete(id).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Delete" + ex.Message);
            }
        }
    }
}
