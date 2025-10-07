using CrystalDecisions.CrystalReports.Engine;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.ModeOfShipment.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.ModeOfShipment.Controllers
{
    [AuthLogin]
    [Area("ModeOfShipment")]
    public class ModeOfShipmentController : Controller
    {

        IHostingEnvironment _env;
        IModeOfShipmentContract _imodeofshipment;
        private ModeOfShipmentDetails _oModeOfShipmentDetails;

        public ModeOfShipmentController(IHostingEnvironment env, IModeOfShipmentContract imos)
        {
            _env = env;
            _imodeofshipment = imos;
        }

        public ActionResult CreateModeOfShipment()
        {
            try
            {
                _oModeOfShipmentDetails = new ModeOfShipmentDetails();
                return View(_oModeOfShipmentDetails);
            }
            catch (Exception ex)
            {
                return Json("CreateModeOfShipment " + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreateModeOfShipment(ModeOfShipmentDetails _model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _imodeofshipment.CheckDuplicate(_model.ModeOfShipment).Result;
                    if (duplicate == 0)
                    {
                        string result = _imodeofshipment.Post(_model).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(_model);
            }
            catch (Exception ex)
            {
                return Json("CreateModeOfShipment " + ex.Message);
            }
        }

        public ActionResult ModeOfShipmentList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("ModeOfShipmentList " + ex.Message);
            }
        }

        public ActionResult ModeOfShipmentList_Partial(String search)
        {
            try
            {
                return PartialView("_ModeOfShipmentList", _imodeofshipment.GetModeOfShipmentList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("ModeOfShipmentList_Partial " + ex.Message);
            }
        }

        public ActionResult EditModeOfShipment(long id)
        {
            try
            {
                ModeOfShipmentDetails _omodeofshipment = new ModeOfShipmentDetails();
                _omodeofshipment = _imodeofshipment.Get(id).Result;
                ModeOfShipmentModel _omos = new ModeOfShipmentModel();
                _omos.ModeOfShipmentID = _omodeofshipment.ModeOfShipmentID;
                _omos.ModeOfShipment = _omodeofshipment.ModeOfShipment;
                _omos.Remark = _omodeofshipment.Remark;
                return View(_omos);
            }
            catch (Exception ex)
            {
                return Json("EditModeOfShipment " + ex.Message);
            }
        }

        public ActionResult DeleteModeOfShipment(long id)
        {
            try
            {
                _imodeofshipment.Delete(id);
                return RedirectToAction("ModeOfShipmentList");
            }
            catch (Exception ex)
            {
                return Json("DeleteModeOfShipment " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditModeOfShipment")]
        public IActionResult EditModeOfShipment(ModeOfShipmentDetails _model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    ModeOfShipmentDetails _omodeofshipment = new ModeOfShipmentDetails();
                    _omodeofshipment.ModeOfShipmentID = _model.ModeOfShipmentID;
                    _omodeofshipment.ModeOfShipment = _model.ModeOfShipment;
                    _omodeofshipment.Remark = _model.Remark;
                    string result = _imodeofshipment.Put(_omodeofshipment).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(_model);
            }
            catch (Exception ex)
            {
                return Json("EditModeOfShipment " + ex.Message);
            }
        }
    }
}
