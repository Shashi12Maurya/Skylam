using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.ChemicalConsumption.SheetsPerBatchMapping.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace ERP.Web.Areas
{
    [AuthLogin]
    [Area("SheetsPerBatchMapping")]
    public class SheetsPerBatchMappingController : Controller
    {
        IHostingEnvironment _env;
        ISheetsPerBatchMappingContract _ibatchmapping;
        SheetsPerBatchMappingModel _oSheetsPerBatchMappingModel = new SheetsPerBatchMappingModel();
        public SheetsPerBatchMappingController(IHostingEnvironment env, ISheetsPerBatchMappingContract batchmapping)
        {
            _env = env;
            _ibatchmapping = batchmapping;
        }

        public ActionResult SheetsPerBatchMapping()
        {
            try
            {
                _oSheetsPerBatchMappingModel = new SheetsPerBatchMappingModel();
                _oSheetsPerBatchMappingModel.CompositionTypeList = Helper.ConvertObjectToSelectList(_ibatchmapping.GetCompositionTypeList().Result);
                _oSheetsPerBatchMappingModel.GSMList = Helper.ConvertObjectToSelectList(_ibatchmapping.GetGSMList().Result);
                return View(_oSheetsPerBatchMappingModel);
            }
            catch (Exception ex)
            {
                return Json("SheetsPerBatchMapping" + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult Save([FromBody] CH_SheetsPerBatchMapping model)
        {
            try
            {
                model.SessionYear = Helper.Create_Session();
                model.UserId = HttpContext.Session.GetInt32("userid").Value;
                model.EntryDate = DateTime.Now;
                APIPostResponse result = new APIPostResponse();
                result = _ibatchmapping.Post(model).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Save " + ex.Message);
            }
        }
        public ActionResult SheetsPerBatchMappingList_Partial()
        {
            try
            {
                List<CH_ViewSheetsPerBatchMapping> _lstCH_ViewSheetsPerBatchMapping = new List<CH_ViewSheetsPerBatchMapping>();
                _lstCH_ViewSheetsPerBatchMapping = _ibatchmapping.SheetsPerBatchMappingList().Result;
                return View("_SheetsPerBatchMappingList", _lstCH_ViewSheetsPerBatchMapping);
            }
            catch (Exception ex)
            {
                return Json("SheetsPerBatchMappingList_Partial" + ex.Message);
            }
        }
        public JsonResult Delete(long BatchMappingId)
        {
            try
            {
                var result = _ibatchmapping.Delete(BatchMappingId).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Delete" + ex.Message);
            }
        }
    }
}
