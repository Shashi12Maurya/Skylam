using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.BuyerState.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.BuyerState.Controllers
{
    [AuthLogin]
    [Area("BuyerState")]
    public class BuyerStateController : Controller
    {
        BuyerStateModel _buyerstatemodel = new BuyerStateModel();
        IHostingEnvironment _env;
        IBuyerStateContract _ibuyerstate;

        public BuyerStateController(IHostingEnvironment env, IBuyerStateContract state)
        {
            _env = env;
            _ibuyerstate = state;
        }

        public ActionResult BuyerStateList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("StateList " + ex.Message);
            }
        }

        public ActionResult BuyerStateList_Partial(String search)
        {
            try
            {
                return PartialView("_BuyerStateList", _ibuyerstate.GetBuyerStateList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("StateList_Partial " + ex.Message);
            }
        }

        public ActionResult CreateBuyerState()
        {
            try
            {
                _buyerstatemodel = new BuyerStateModel();
                _buyerstatemodel.BuyerCountryList = Helper.ConvertObjectToSelectList(_ibuyerstate.GetBuyerCountryList().Result);
                return View(_buyerstatemodel);
            }
            catch (Exception ex)
            {
                return Json("CreateState " + ex.Message);
            }
        }

        public ActionResult EditBuyerState(int id)
        {
            try
            {
                BuyerStateDetails _buyerstate = new BuyerStateDetails();
                _buyerstate = _ibuyerstate.Get(id).Result;

                _buyerstatemodel = new BuyerStateModel();
                _buyerstatemodel.BuyerCountryList = Helper.ConvertObjectToSelectList(_ibuyerstate.GetBuyerCountryList().Result);

                _buyerstatemodel.BuyerStateId = _buyerstate.BuyerStateId;
                _buyerstatemodel.BuyerStateName = _buyerstate.BuyerStateName;
                _buyerstatemodel.BuyerStateCode = _buyerstate.BuyerStateCode;
                _buyerstatemodel.BuyerCountryId = _buyerstate.BuyerCountryId;
                return View(_buyerstatemodel);
            }
            catch (Exception ex)
            {
                return Json("EditState " + ex.Message);
            }
        }

        public ActionResult DeleteBuyerState(int id)
        {
            try
            {
                _ibuyerstate.Delete(id);
                return RedirectToAction("BuyerStateList");
            }
            catch (Exception ex)
            {
                return Json("DeleteBuyerState " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult CreateBuyerState(BuyerStateModel statem)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _ibuyerstate.CheckDuplicate(statem.BuyerStateName).Result;
                    if (duplicate == 0)
                    {
                        BuyerStateDetails _state = new BuyerStateDetails();
                        _state.EntryDate = DateTime.Now.Date;
                        _state.SessionYear = Helper.Create_Session();
                        _state.UserID = HttpContext.Session.GetInt32("userid").Value;
                        _state.BuyerStateId = _ibuyerstate.GetNewBuyerStateId().Result;
                        _state.BuyerStateName = statem.BuyerStateName;
                        _state.BuyerStateCode = statem.BuyerStateCode;
                        _state.BuyerCountryId = statem.BuyerCountryId;

                        string result = _ibuyerstate.Post(_state).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(statem);
            }
            catch (Exception ex)
            {
                return Json("CreateBuyerState " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditBuyerState")]
        public IActionResult EditBuyerState(BuyerStateModel statem)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    BuyerStateDetails _state = new BuyerStateDetails();
                    _state.BuyerStateId = statem.BuyerStateId;
                    _state.BuyerStateName = statem.BuyerStateName;
                    _state.BuyerStateCode = statem.BuyerStateCode;
                    _state.BuyerCountryId = statem.BuyerCountryId;
                    string result = _ibuyerstate.Put(_state).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(statem);
            }
            catch (Exception ex)
            {
                return Json("EditBuyerState " + ex.Message);
            }
        }

        public JsonResult RefreshBuyerCountry()
        {
            try
            {
                return Json(_ibuyerstate.GetBuyerCountryList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshBuyerCountry " + ex.Message);
            }
        }

    }
}
