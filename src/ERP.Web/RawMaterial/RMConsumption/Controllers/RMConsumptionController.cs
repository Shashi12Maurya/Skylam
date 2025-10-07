using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.RMConsumption.Models;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using ERP.Business;
using ERP.Web.Areas.Dryer.Models;
using ERP.Web.Areas.Product.Models;
using ERP.Web.Areas.AcrylicProduction.Models;
using Microsoft.AspNetCore.Http;
using ERP.Web.Areas.GatePass.Models;

namespace ERP.Web.Areas.RMConsumption.Controllers
{
    [AuthLogin]
    [Area("RMConsumption")]
    public class RMConsumptionController : Controller
    {
		RMConsumptionModel _RMConsumptionModel = new RMConsumptionModel();
        IHostingEnvironment _env;
		IRMConsumptionContract _iRMCon;

        public RMConsumptionController(IHostingEnvironment env, IRMConsumptionContract RMConsumption)
        {
            _env = env;
			_iRMCon = RMConsumption;
        }
        
        public ActionResult RMConsumption()
        {
            try
            {

				_RMConsumptionModel.RMCategoryList = Helper.ConvertObjectToSelectList(_iRMCon.GetCategoryList().Result);
                return View(_RMConsumptionModel);
            }
            catch (Exception ex)
            {
                return Json(" ProductHSNList " + ex.Message);
            }
        }

        [HttpPost, ActionName("GetRMCategoryPartial")]
        public ActionResult GetRMCategoryPartial(long id)
        {
            try
            {
                _RMConsumptionModel = new RMConsumptionModel();
                List<ViewRMConsumptionList> _lstViewRMList = new List<ViewRMConsumptionList>();
                _lstViewRMList = _iRMCon.GetRMCategoryDetail(id).Result;
                return PartialView("_RMDetails", _lstViewRMList);
            }
            catch (Exception ex)
            {
                return Json("RMConsumption " + ex.Message);
            }
        }
        [HttpPost]
        [HttpPost]
        public JsonResult SaveRMConsumption([FromBody] List<RMConsumptionModel> list)
        {
            if (list == null || !list.Any())
            {
                return Json(new { success = false, message = "No data received." });
            }

            try
            {
                // Final collections banayenge
                List<TblRMConsumption> insertCollection = new List<TblRMConsumption>();
                List<TblRMConsumption> updateCollection = new List<TblRMConsumption>();

                foreach (var item in list)
                {
                    TblRMConsumption consumptionRow = new TblRMConsumption
                    {
                        RMConsumptionId = item.RMConsumptionId,
                        RItemID = item.RItemID,
                        Consumption = item.Consumption,
                        EntryDate = DateTime.Now,
                        SessionYear = DateTime.Now.Year.ToString(),
                        UserId = HttpContext.Session.GetInt32("userid") ?? 0
                    };

                    if (item.RMConsumptionId > 0)
                        updateCollection.Add(consumptionRow);   // update list
                    else
                        insertCollection.Add(consumptionRow);   // insert list
                }

                string result = "";

                if (insertCollection.Any())
                {
                    var insertResult = _iRMCon.SaveRMConsumption(insertCollection).Result;
                    result += $"Inserted: {insertResult}. ";
                }

               
                if (updateCollection.Any())
                {
                    var updateResult = _iRMCon.Put(updateCollection).Result;
                    result += $"Updated: {updateResult}. ";
                }

                return Json(new { success = true, message = result });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Save failed: " + ex.Message });
            }
        }





        //[HttpPost]
        //public JsonResult SaveRMConsumption([FromBody] List<RMConsumptionModel> list)
        //{
        //    if (list == null || !list.Any())
        //    {
        //        return Json(new { success = false, message = "No data received." });
        //    }

        //    try
        //    {
        //        List<TblRMConsumption> saveCollection = new List<TblRMConsumption>();

        //        foreach (var item in list)
        //        {
        //            TblRMConsumption consumptionRow = new TblRMConsumption
        //            {
        //                RItemID = item.RItemID,
        //                Consumption = item.Consumption,
        //                EntryDate = DateTime.Now,
        //                SessionYear = DateTime.Now.Year.ToString(),
        //                UserId = HttpContext.Session.GetInt32("userid") ?? 0   // null check लगाया
        //            };

        //            saveCollection.Add(consumptionRow);
        //        }

        //        var result = _iRMCon.SaveRMConsumption(saveCollection);

        //        return Json(new { success = true, message = "Record saved successfully.", data = result });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, message = "Save failed: " + ex.Message });
        //    }
        //}

    }


}
