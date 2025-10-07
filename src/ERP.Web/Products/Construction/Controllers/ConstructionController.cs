using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.Construction.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Data;

namespace ERP.Web.Areas.Construction.Controllers
{
    [AuthLogin]
    [Area("Construction")]
    public class ConstructionController : Controller
    {
        ConstructionModel _constrnmodel = new ConstructionModel();
        IHostingEnvironment _env;
        IConstructionContract _iconstrn;

        public ConstructionController(IHostingEnvironment env, IConstructionContract constrn)
        {
            _env = env;
            _iconstrn = constrn;
        }

        public ActionResult ConstructionList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("ConstructionList " + ex.Message);
            }
        }

        public ActionResult ConstructionList_Partial(String search)
        {
            try
            {
                return PartialView("_ConstructionList", _iconstrn.GetConstructionList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("ConstructionList_Partial " + ex.Message);
            }
        }

        public ActionResult CreateConstruction()
        {
            try
            {
                _constrnmodel = new ConstructionModel();
                //_constrnmodel.BuyerList = Helper.ConvertObjectToSelectList(_iconstrn.GetBuyerList().Result);
                return View(_constrnmodel);
            }
            catch (Exception ex)
            {
                return Json("CreateConstruction " + ex.Message);
            }
        }

        public ActionResult EditConstruction(int id)
        {
            try
            {
                ConstructionDetails _constrn = new ConstructionDetails();
                _constrn = _iconstrn.Get(id).Result;

                _constrnmodel = new ConstructionModel();
                //_constrnmodel.BuyerList = Helper.ConvertObjectToSelectList(_iconstrn.GetBuyerList().Result);

                _constrnmodel.ConstrnId = _constrn.ConstrnId;
                _constrnmodel.ConstrnName = _constrn.ConstrnName;
                _constrnmodel.ConstrnDesc = _constrn.ConstrnDesc;
                //_constrnmodel.BuyerId = _constrn.BuyerId;

                return View(_constrnmodel);
            }
            catch (Exception ex)
            {
                return Json("EditConstruction " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult CreateConstruction(ConstructionModel constrnm)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _iconstrn.CheckDuplicate(constrnm.ConstrnName).Result;
                    if (duplicate == 0)
                    {
                        ConstructionDetails _constrn = new ConstructionDetails();
                        _constrn.EntryDate = DateTime.Now.Date;
                        _constrn.SessionYear = Helper.Create_Session();
                        _constrn.UserId = HttpContext.Session.GetInt32("userid").Value;
                        _constrn.ConstrnId = _iconstrn.GetNewConstructionId().Result;
                        _constrn.ConstrnName = constrnm.ConstrnName;
                        _constrn.ConstrnDesc = constrnm.ConstrnDesc;
                        //_constrn.BuyerId = constrnm.BuyerId;

                        string result = _iconstrn.Post(_constrn).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(constrnm);
            }
            catch (Exception ex)
            {
                return Json("CreateConstruction " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditConstruction")]
        public IActionResult EditConstruction(ConstructionModel constrnm)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    ConstructionDetails _constrn = new ConstructionDetails();
                    _constrn.ConstrnId = constrnm.ConstrnId;
                    _constrn.ConstrnName = constrnm.ConstrnName;
                    _constrn.ConstrnDesc = constrnm.ConstrnDesc;
                    //_constrn.BuyerId = constrnm.BuyerId;

                    string result = _iconstrn.Put(_constrn).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(constrnm);
            }
            catch (Exception ex)
            {
                return Json("EditConstruction " + ex.Message);
            }
        }

        public ActionResult DeleteConstruction(int id)
        {
            try
            {
                _iconstrn.Delete(id);
                return RedirectToAction("ConstructionList");
            }
            catch (Exception ex)
            {
                return Json("DeleteConstruction " + ex.Message);
            }
        }

    }
}
