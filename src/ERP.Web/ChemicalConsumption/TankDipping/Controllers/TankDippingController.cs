using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace ERP.Web.Area
{
    [AuthLogin]
    [Area("TankDipping")]
    public class TankDippingController : Controller
    {
        TankDippingModel _oTaskDippingModel = new TankDippingModel();
        IHostingEnvironment _env;
        ITankDippingContract _itankDipping;

        public TankDippingController(IHostingEnvironment env, ITankDippingContract tank)
        {
            _env = env;
            _itankDipping = tank;
        }

		[HttpGet]
		public ActionResult TankDipping()
		{
			try
			{
                _oTaskDippingModel = new TankDippingModel();
                _oTaskDippingModel.TankDippingDate = DateTime.Now.Date;
                return View(_oTaskDippingModel);
			}
			catch (Exception ex)
			{
				return Json("TankDipping " + ex.Message);
			}
		}

        public ActionResult TankDipping_Partial()
        {
            try
            {
                List<CH_CompositionType> _lstCH_CompositionType = _itankDipping.CompositionTypeList().Result;
                List<CH_ViewTankDipping> _lstCH_ViewTankDipping = _itankDipping.GetTankDippingDetails().Result;
                List<TankDippingModel> _lstTankDippingModel = new List<TankDippingModel>();
                if(_lstCH_ViewTankDipping.Count > 0)
                {
                    foreach (var onerecord in _lstCH_ViewTankDipping)
                    {
                        var _oTankDippingModel = new TankDippingModel
                        {
                            CompositionTypeId = onerecord.CompositionTypeId,
                            CompositionType = onerecord.CompositionType,
                            Opening = onerecord.Opening
                        };
                        _lstTankDippingModel.Add(_oTankDippingModel);
                    }
                }
                else
                {
                    foreach (var onerecord in _lstCH_CompositionType)
                    {
                        var _oTankDippingModel = new TankDippingModel
                        {
                            CompositionTypeId = onerecord.CompositionTypeId,
                            CompositionType = onerecord.CompositionType,
                            Opening = 0
                        };
                        _lstTankDippingModel.Add(_oTankDippingModel);
                    }
                }
                return PartialView("_TankDipping", _lstTankDippingModel);
            }
            catch (Exception ex)
            {
                return Json("TankDipping_Partial " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult Save([FromBody] List<CH_TankDipping> _lstModel)
        {
            try
            {
                foreach (CH_TankDipping onerecord in _lstModel)
                {
                    onerecord.SessionYear= Helper.Create_Session();
                    onerecord.UserID = HttpContext.Session.GetInt32("userid").Value;
                    onerecord.EntryDate = DateTime.Now;
                }
                APIPostResponse result = new APIPostResponse();
                result = _itankDipping.Post(_lstModel).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Save " + ex.Message);
            }
        }

        public ActionResult TankDippingList()
        {
            try
            {
                _oTaskDippingModel = new TankDippingModel();
                _oTaskDippingModel.DateFrom = DateTime.Now.Date;
                _oTaskDippingModel.DateTo = DateTime.Now.Date;
                _oTaskDippingModel.CompositionTypeList = Helper.ConvertObjectToSelectList(_itankDipping.GetCompositionList().Result);
                return View(_oTaskDippingModel);
            }
            catch (Exception ex)
            {
                return Json("TankDippingList" + ex.Message);
            }
        }
        [HttpPost]
        public ActionResult LoadData(CH_TankDippingSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _itankDipping.LoadData(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("LoadMasterData " + ex.Message);
            }
        }

        public ActionResult Delete(int id)
        {
            try
            {
                var result = _itankDipping.Delete(id).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Delete " + ex.Message);
            }
        }

    }
}
