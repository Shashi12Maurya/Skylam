using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.Label.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.Label.Controllers
{
    [AuthLogin]
    [Area("Label")]
    public class LabelController : Controller
    {
        LabelModel _labelmodel = new LabelModel();
        IHostingEnvironment _env;
        ILabelContract _ilabel;

        public LabelController(IHostingEnvironment env, ILabelContract label)
        {
            _env = env;
            _ilabel = label;
        }

        public ActionResult LabelList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("LabelList " + ex.Message);
            }
        }

        public ActionResult LabelList_Partial(String search)
        {
            try
            {
                return PartialView("_LabelList", _ilabel.GetLabelList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("LabelList_Partial " + ex.Message);
            }
        }

        public ActionResult CreateLabel()
        {
            try
            {
                _labelmodel = new LabelModel();
                _labelmodel.BuyerList = Helper.ConvertObjectToSelectList(_ilabel.GetBuyerList().Result);
                return View(_labelmodel);
            }
            catch (Exception ex)
            {
                return Json("CreateLabel " + ex.Message);
            }
        }

        public ActionResult EditLabel(int id)
        {
            try
            {
                LabelDetails _label = new LabelDetails();
                _label = _ilabel.Get(id).Result;

                _labelmodel = new LabelModel();
                _labelmodel.BuyerList = Helper.ConvertObjectToSelectList(_ilabel.GetBuyerList().Result);

                _labelmodel.LabelId = _label.LabelId;
                _labelmodel.LabelName = _label.LabelName;
                _labelmodel.LabelDesc = _label.LabelDesc;
                _labelmodel.BuyerId = _label.BuyerId;

                return View(_labelmodel);
            }
            catch (Exception ex)
            {
                return Json("EditLabel " + ex.Message);
            }
        }

        public ActionResult DeleteLabel(int id)
        {
            try
            {
                _ilabel.Delete(id);
                return RedirectToAction("LabelList");
            }
            catch (Exception ex)
            {
                return Json("DeleteLabel " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult CreateLabel(LabelModel labelm)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _ilabel.CheckDuplicate(labelm.LabelName).Result;
                    if (duplicate == 0)
                    {
                        LabelDetails _label = new LabelDetails();
                        _label.EntryDate = DateTime.Now.Date;
                        _label.SessionYear = Helper.Create_Session();
                        _label.UserId = HttpContext.Session.GetInt32("userid").Value;
                        _label.LabelId = _ilabel.GetNewLabelId().Result;
                        _label.LabelName = labelm.LabelName;
                        _label.LabelDesc = labelm.LabelDesc;
                        _label.BuyerId = labelm.BuyerId;

                        string result = _ilabel.Post(_label).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(labelm);
            }
            catch (Exception ex)
            {
                return Json("CreateLabel " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditLabel")]
        public IActionResult EditLabel(LabelModel labelm)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    LabelDetails _label = new LabelDetails();
                    _label.LabelId = labelm.LabelId;
                    _label.LabelName = labelm.LabelName;
                    _label.LabelDesc = labelm.LabelDesc;
                    _label.BuyerId = labelm.BuyerId;

                    string result = _ilabel.Put(_label).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(labelm);
            }
            catch (Exception ex)
            {
                return Json("EditLabel " + ex.Message);
            }
        }

    }
}
