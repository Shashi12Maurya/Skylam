using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.OpeningStock.Models;
using ERP.Web.Areas.ScrapProcess.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERP.Web.Areas.PO.Models;
using MySqlX.XDevAPI.Common;
using ERP.Web.Areas.ProductOpeningStock.Models;
using ERP.Web.Areas.Dispatch.Models;

namespace ERP.Web.Areas.ScrapProcess.Controllers
{
    [AuthLogin]
    [Area("ScrapProcess")]
    public class ScrapProcessController : Controller
    {
        ScrapProcessModel _oScrapProcessModel = new ScrapProcessModel();
        IHostingEnvironment _env;
        IScrapProcessContract _iscrapProcess;

        public ScrapProcessController(IHostingEnvironment env, IScrapProcessContract scrapProcess)
        {
            _env = env;
            _iscrapProcess = scrapProcess;
        }


        public ActionResult CreateScrapProcess()
        {
            try
            {
                _oScrapProcessModel = new ScrapProcessModel();
                _oScrapProcessModel.RMList = Helper.ConvertObjectToSelectList(_iscrapProcess.GetRMList().Result);
                _oScrapProcessModel.ShiftList = Helper.ConvertObjectToSelectList(_iscrapProcess.GetShiftList().Result);
                _oScrapProcessModel.ScrapProcessDate =DateTime.Now;
                _oScrapProcessModel.EntryDate =DateTime.Now;
                ScrapProcessMaster _oScrapProcessMaster = new ScrapProcessMaster();
                _oScrapProcessMaster.EntryDate = DateTime.Now;
                _oScrapProcessMaster.ScrapProcessDate = DateTime.Now;
                _oScrapProcessMaster = _iscrapProcess.GetProcessNo_Session(_oScrapProcessMaster).Result;
                _oScrapProcessModel.ScrapProcessNo= _oScrapProcessMaster.ScrapProcessNo;

                return View(_oScrapProcessModel);
            }
            catch (Exception ex)
            {
                return Json("ScrapProcess" + ex.Message);
            }
        }


        [HttpPost]
        public JsonResult Save([FromBody] ScrapProcessModel SoM)
        {
            try
            {
                bool status = false;
                ScrapProcessMaster _scrapProcessMaster = new ScrapProcessMaster();
                if (SoM.EditMode == 1)
                {
                    _scrapProcessMaster.ScrapProcessMasterID = SoM.ScrapProcessMasterID;
                    _scrapProcessMaster.SNo = SoM.SNo;
                }
                else
                {
                    _scrapProcessMaster.ScrapProcessMasterID = _iscrapProcess.GetNewProcessrMasterID().Result;
                }

                _scrapProcessMaster.ScrapProcessNo = SoM.ScrapProcessNo;
                _scrapProcessMaster.ShiftId = SoM.ShiftId;
                _scrapProcessMaster.ScrapProcessDate = SoM.ScrapProcessDate;// DateTime.Now.Date;
                _scrapProcessMaster.SessionYear = Helper.Create_Sort_Session();
                _scrapProcessMaster.UserID = HttpContext.Session.GetInt32("userid").Value;
                _scrapProcessMaster.EntryDate = DateTime.Now.Date;

                ScrapProcessChild _ordertofactorychild;
                List<ScrapProcessChild> icollection = new List<ScrapProcessChild>();
                long ScrapProcessChildID = _iscrapProcess.GetProcessChildID().Result;
                for (int i = 0; i < SoM.ScrapProcessChildModel.Count; i++)
                {
                    _ordertofactorychild = new ScrapProcessChild();
                    _ordertofactorychild.ScrapProcessChildID = ScrapProcessChildID;
                    _ordertofactorychild.ScrapProcessMasterID = SoM.ScrapProcessMasterID;
                    _ordertofactorychild.RItem_ID = SoM.ScrapProcessChildModel[i].RItem_ID;
                    _ordertofactorychild.NoOfBag = SoM.ScrapProcessChildModel[i].NoOfBag;
                    _ordertofactorychild.WeightOfBag = SoM.ScrapProcessChildModel[i].WeightOfBag;
                    _ordertofactorychild.TotalWeight = SoM.ScrapProcessChildModel[i].TotalWeight;
                    _ordertofactorychild.SNo = i + 1;

                    lock (icollection)
                    {
                        icollection.Add(_ordertofactorychild);
                    }
                    ScrapProcessChildID++;
                }
                _scrapProcessMaster.ScrapProcessChild = icollection;
                string result = "";
                 result = _iscrapProcess.Post(_scrapProcessMaster).Result;
              
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Save " + ex.Message);
            }
        }
        public ActionResult ScrapProcessList()
        {
            try
            {

                _oScrapProcessModel = new ScrapProcessModel();
                _oScrapProcessModel.RMList = Helper.ConvertObjectToSelectList(_iscrapProcess.GetRMList().Result);
                _oScrapProcessModel.ShiftList = Helper.ConvertObjectToSelectList(_iscrapProcess.GetShiftList().Result);
                _oScrapProcessModel.ProcessdateFrom = DateTime.Now.Date;
                _oScrapProcessModel.ProcessDateTo = DateTime.Now.Date;
                _oScrapProcessModel.DeliveryDateFrom = DateTime.Now.Date;
                _oScrapProcessModel.DeliveryDateTo = DateTime.Now.Date;

                return View(_oScrapProcessModel);
            }
            catch (Exception ex)
            {
                return Json("SaleOrderList " + ex.Message);
            }
        }
        [HttpPost]
        public ActionResult LoadData(ScrapProcessSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _iscrapProcess.LoadScrapProcess(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("POList_Partial " + ex.Message);
            }
        }

        public ActionResult Delete(long id)
        {
            try
            {
                var result = _iscrapProcess.Delete(id).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Delete" + ex.Message);
            }
        }

    }
}
