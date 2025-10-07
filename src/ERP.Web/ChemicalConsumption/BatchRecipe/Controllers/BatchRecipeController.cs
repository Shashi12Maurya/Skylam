using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.BatchRecipe.Models;
using ERP.Web.Areas.Kit.Models;
using ERP.Web.Areas.MasterCodeRM.Models;
using ERP.Web.Areas.ProductionPlan.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MySqlX.XDevAPI.Common;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERP.Web.Areas
{
    [AuthLogin]
    [Area("BatchRecipe")]
    public class BatchRecipeController : Controller
    {
        IHostingEnvironment _env;
        IBatchRecipeContract _ibatchRecipe;
        BatchRecipeModel _oBatchRecipeModel = new BatchRecipeModel();
        public BatchRecipeController(IHostingEnvironment env, IBatchRecipeContract batchRecipe)
        {
            _env = env;
            _ibatchRecipe = batchRecipe;
        }

        public ActionResult BatchRecipe()
        {
            try
            {
                _oBatchRecipeModel = new BatchRecipeModel();
                _oBatchRecipeModel.CompositionTypeList = Helper.ConvertObjectToSelectList(_ibatchRecipe.GetCompositionList().Result);
               return View(_oBatchRecipeModel);
            }
            catch (Exception ex)
            {
                return Json("BatchEntry" + ex.Message);
            }
        }

      

        public ActionResult BatchRecipe_Partial(int compositiontypeid)
        {
            try
            {
                _oBatchRecipeModel = new BatchRecipeModel();
                _oBatchRecipeModel.RawMaterialList = Helper.ConvertObjectToSelectList(_ibatchRecipe.GetRawMaterialList().Result);

                List<CH_ViewBatchComposition> _lstCH_ViewBatchComposition = _lstCH_ViewBatchComposition = _ibatchRecipe.GetBatchCompositionDetails(compositiontypeid).Result;
                _oBatchRecipeModel.CH_ViewBatchComposition = _lstCH_ViewBatchComposition;
                return View("_BatchRecipe", _oBatchRecipeModel);
            }
            catch (Exception ex)
            {
                return Json("GetJobworkDetails" + ex.Message);
            }
        }
        public ActionResult Delete(long id)
        {
            try
            {
                var result = _ibatchRecipe.Delete(id).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Delete" + ex.Message);
            }
        }
        [HttpPost]
        public ActionResult SaveBatchComposition(BatchRecipeModel model)
        {
            try
            {
                string result = "";
                CH_BatchCompositionChild _oCH_BatchCompositionChild = new CH_BatchCompositionChild();
                CH_BatchCompositionMaster _oCH_BatchCompositionMaster = new CH_BatchCompositionMaster();

                if (model.CompositionMasterId == 0)
                {
                    // For New Insert
                    _oCH_BatchCompositionMaster.CompositionMasterId = model.CompositionTypeId;
                    _oCH_BatchCompositionMaster.CompositionTypeId = model.CompositionTypeId;
                    _oCH_BatchCompositionMaster.PaperTypeId = 3; // Set default or from model
                    _oCH_BatchCompositionMaster.BatchCapacity = 0; // Can update from model if needed
                    _oCH_BatchCompositionMaster.Remarks = "-";
                    _oCH_BatchCompositionMaster.SessionYear = Helper.Create_Sort_Session();
                    _oCH_BatchCompositionMaster.UserId = HttpContext.Session.GetInt32("userid") ?? 0;
                    _oCH_BatchCompositionMaster.EntryDate = DateTime.Now.Date;

                    // Save master first
                    result = _ibatchRecipe.MasterPost(_oCH_BatchCompositionMaster).Result;

                    // Save child
                    _oCH_BatchCompositionChild.CompositionChildId = _ibatchRecipe.GetNewChildId().Result;
                    _oCH_BatchCompositionChild.RItemId = model.RItem_ID;
                    _oCH_BatchCompositionChild.QtyOrBatch = model.Qty;
                    _oCH_BatchCompositionChild.CompositionMasterId = model.CompositionTypeId;

                    result = _ibatchRecipe.Post(_oCH_BatchCompositionChild).Result;
                }
                else
                {

                    _oCH_BatchCompositionChild.CompositionChildId = _ibatchRecipe.GetNewChildId().Result;
                    _oCH_BatchCompositionChild.RItemId = model.RItem_ID;
                    _oCH_BatchCompositionChild.QtyOrBatch = model.Qty;
                    _oCH_BatchCompositionChild.CompositionMasterId = model.CompositionMasterId;

                    result = _ibatchRecipe.Post(_oCH_BatchCompositionChild).Result;
                }

                ModelState.Clear();
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { message = "Save failed", error = ex.Message });
            }
        }

        [HttpPost, ActionName("UpdateQtyOnly")]
        public IActionResult UpdateQtyOnly([FromBody] BatchRecipeModel model)
        {
            try
            {
                CH_BatchCompositionChild entity = new CH_BatchCompositionChild
                {
                    CompositionChildId = model.CompositionChildId,
                    CompositionMasterId = model.CompositionMasterId,
                    QtyOrBatch = model.Qty,
                    RItemId = model.RItem_ID
                };

                var result = _ibatchRecipe.Put(entity).Result;

                return Json("Record Updated");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error: " + ex.Message);
            }
        }



        //}
        //public ActionResult BatchDetails(int batchmasterid)
        //{
        //    try
        //    {
        //        List<CH_ViewBatchDetails> _lstCH_ViewBatchDetails = new List<CH_ViewBatchDetails>();
        //        _lstCH_ViewBatchDetails = _ibatchentry.GetBatchDetails(batchmasterid).Result;
        //        return View("_BatchDetails", _lstCH_ViewBatchDetails);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("_BatchDetails" + ex.Message);
        //    }
        //}
        //public ActionResult Delete(int id)
        //{
        //    try
        //    {
        //        var result = _ibatchentry.Delete(id).Result;
        //        return Json(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("Delete " + ex.Message);
        //    }
        //}

        //public ActionResult CHProductionReport()
        //{
        //    try
        //    {
        //        List<CH_DailyProductionReport> _lstCH_DailyProductionReport = new List<CH_DailyProductionReport>();
        //        _lstCH_DailyProductionReport = _ibatchentry.GetDailyConsumptionReport().Result;
        //        return View("CHProductionReport", _lstCH_DailyProductionReport);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("CHProductionReport" + ex.Message);
        //    }
        //}

    }
}
