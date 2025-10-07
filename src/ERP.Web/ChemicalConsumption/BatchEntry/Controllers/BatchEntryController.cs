using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.ProductionPlan.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERP.Web.Areas
{
    [AuthLogin]
    [Area("BatchEntry")]
    public class BatchEntryController : Controller
    {
        IHostingEnvironment _env;
        IBatchEntryContract _ibatchentry;
        BatchEntryMasterModel _oBatchEntryMasterModel = new BatchEntryMasterModel();
        public BatchEntryController(IHostingEnvironment env, IBatchEntryContract batchentry)
        {
            _env = env;
            _ibatchentry = batchentry;
        }

        public ActionResult BatchEntry()
        {
            try
            {
                _oBatchEntryMasterModel = new BatchEntryMasterModel();
                _oBatchEntryMasterModel.BatchDate = DateTime.Now.Date;
                _oBatchEntryMasterModel.BatchNo = _ibatchentry.GetNewBatchNo().Result;
                _oBatchEntryMasterModel.CompositionTypeList = Helper.ConvertObjectToSelectList(_ibatchentry.GetCompositionList().Result);
                _oBatchEntryMasterModel.ShiftList = Helper.ConvertObjectToSelectList(_ibatchentry.GetShiftList().Result);
                _oBatchEntryMasterModel.SupervisorList = Helper.ConvertObjectToSelectList(_ibatchentry.GetSupervisorList().Result);
                _oBatchEntryMasterModel.HelperList = Helper.ConvertObjectToSelectList(_ibatchentry.GetHelperList().Result);
                _oBatchEntryMasterModel.PressList = Helper.ConvertObjectToSelectList(_ibatchentry.GetPressList().Result);
                _oBatchEntryMasterModel.ShiftId = 1;
                _oBatchEntryMasterModel.BatchLotNo = _ibatchentry.GetNewBatchLotNo().Result;
                return View(_oBatchEntryMasterModel);
            }
            catch (Exception ex)
            {
                return Json("BatchEntry" + ex.Message);
            }
        }

        public ActionResult BatchEntry_Partial(int compositiontypeid)
        {
            try
            {
                List<CH_ViewBatchComposition> _lstCH_ViewBatchComposition = new List<CH_ViewBatchComposition>();
                _lstCH_ViewBatchComposition = _ibatchentry.GetBatchCompositionDetails(compositiontypeid).Result;
                return View("_BatchEntry", _lstCH_ViewBatchComposition);
            }
            catch (Exception ex)
            {
                return Json("BatchEntry_Partial" + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult Save([FromBody] BatchEntryMasterModel model)
        {
            try
            {
                CH_BatchMaster _oCH_BatchMaster = new CH_BatchMaster
                {
                    BatchMasterId = 0,
                    BatchNo = model.BatchNo,
                    BatchSNo = model.BatchSNo,
                    BatchDate = model.BatchDate,
                    ShiftId = model.ShiftId,
                    KettleNo = model.KettleNo,
                    CompositionTypeId = model.CompositionTypeId,
                    SupervisorId = model.SupervisorId,
                    HelperId = model.HelperId,
                    NetQty = model.NetQty,
                    NetLoss = model.NetLoss,
                    YieldPer = model.YieldPer,
                    TransferToTank = model.TransferToTank,
                    WDistilled = model.WDistilled,
                    FinalQty = model.FinalQty,
                    UserId = HttpContext.Session.GetInt32("userid").Value,
                    EntryDate = DateTime.Now,
                    SessionYear = Helper.Create_Session(),
                    NoOfBatch=model.NoOfBatch,
                    PressId = model.PressId,
            };

                List<CH_BatchChild> _lstCH_BatchChild = new List<CH_BatchChild>();
                foreach (var childModel in model.BatchEntryChildModel)
                {
                    CH_BatchChild _oCH_BatchChild = new CH_BatchChild
                    {
                        BatchChildId = 0,
                        BatchMasterId =0,
                        RItemId = childModel.RItemId,
                        Qty = childModel.Qty
                    };

                    _lstCH_BatchChild.Add(_oCH_BatchChild);
                }
                _oCH_BatchMaster.CH_BatchChild = _lstCH_BatchChild;
                APIPostResponse result = new APIPostResponse();
                result = _ibatchentry.Post(_oCH_BatchMaster).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Save " + ex.Message);
            }
        }

        public ActionResult BatchEntryList()
        {
            try
            {
                _oBatchEntryMasterModel = new BatchEntryMasterModel();
                _oBatchEntryMasterModel.DateFrom = DateTime.Now.Date;
                _oBatchEntryMasterModel.DateTo = DateTime.Now.Date;
                _oBatchEntryMasterModel.BatchNoList = Helper.ConvertObjectToSelectList(_ibatchentry.GetBatchNoList().Result);
                _oBatchEntryMasterModel.CompositionTypeList = Helper.ConvertObjectToSelectList(_ibatchentry.GetCompositionList().Result);
                _oBatchEntryMasterModel.ShiftList = Helper.ConvertObjectToSelectList(_ibatchentry.GetShiftList().Result);
                _oBatchEntryMasterModel.SupervisorList = Helper.ConvertObjectToSelectList(_ibatchentry.GetSupervisorList().Result);
                _oBatchEntryMasterModel.HelperList = Helper.ConvertObjectToSelectList(_ibatchentry.GetHelperList().Result);
                _oBatchEntryMasterModel.PressList = Helper.ConvertObjectToSelectList(_ibatchentry.GetPressList().Result);
                return View(_oBatchEntryMasterModel);
            }
            catch (Exception ex)
            {
                return Json("BatchEntryList" + ex.Message);
            }
        }
        [HttpPost]
        public ActionResult LoadMasterData(CH_BatchEntrySearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _ibatchentry.LoadMasterData(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("LoadMasterData " + ex.Message);
            }
        }
        public ActionResult BatchDetails(int batchmasterid)
        {
            try
            {
                List<CH_ViewBatchDetails> _lstCH_ViewBatchDetails = new List<CH_ViewBatchDetails>();
                _lstCH_ViewBatchDetails = _ibatchentry.GetBatchDetails(batchmasterid).Result;
                return View("_BatchDetails", _lstCH_ViewBatchDetails);
            }
            catch (Exception ex)
            {
                return Json("_BatchDetails" + ex.Message);
            }
        }
        public ActionResult Delete(int id)
        {
            try
            {
                var result = _ibatchentry.Delete(id).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Delete " + ex.Message);
            }
        }

        public ActionResult CHProductionReport()
        {
            try
            {
                List<CH_DailyProductionReport> _lstCH_DailyProductionReport = new List<CH_DailyProductionReport>();
                _lstCH_DailyProductionReport = _ibatchentry.GetDailyConsumptionReport().Result;
                return View("CHProductionReport", _lstCH_DailyProductionReport);
            }
            catch (Exception ex)
            {
                return Json("CHProductionReport" + ex.Message);
            }
        }

    }
}
