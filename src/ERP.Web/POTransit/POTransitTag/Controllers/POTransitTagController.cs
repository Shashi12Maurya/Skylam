using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Http;
using ERP.Business.Contracts.POTransit;

namespace ERP.Web.Areas.POTransitTag.Controllers
{
    [AuthLogin]
    [Area("POTransitTag")]
    public class POTransitTagController : Controller
    {
        TblPOTransitTag _TblPOTransitTag = new TblPOTransitTag();
        IHostingEnvironment _env;
        IPOTransitTagContract _iPOTransitTag;

        public POTransitTagController(IHostingEnvironment env, IPOTransitTagContract so)
        {
            _env = env;
            _iPOTransitTag = so;
        }
        public ActionResult CreatePOTransitTag()
        {
            try
            {
                TblPOTransitTag _TblPOInTransitTag = new TblPOTransitTag();
                return View(_TblPOInTransitTag);
            }
            catch (Exception ex)
            {
                return Json("CreatePOTransitTag " + ex.Message);
            }
        }
        public ActionResult POTransitTagList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("POTransitTagList " + ex.Message);
            }
        }
        public ActionResult POTransitTagList_Partial(String search)
        {
            try
            {
                return PartialView("_POTransitTagList", _iPOTransitTag.GetPOTransitTagList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("POTransitTagList_Partial " + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreatePOTransitTag(TblPOTransitTag obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _iPOTransitTag.CheckDuplicate(obj.POTransitTagName).Result;
                    if (duplicate == 0)
                    {
                        string result = _iPOTransitTag.Post(obj).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(obj);
            }
            catch (Exception ex)
            {
                return Json("CreatePOTransitTag " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditPOTransitTag")]
        public IActionResult EditPOTransitTag(TblPOTransitTag obj)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string result = _iPOTransitTag.Put(obj).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(obj);
            }
            catch (Exception ex)
            {
                return Json("EditPOTransitTag " + ex.Message);
            }
        }
        public ActionResult EditPOTransitTag(int id)
        {
            try
            {
                TblPOTransitTag _TblPOTransitTag = new TblPOTransitTag();
                _TblPOTransitTag = _iPOTransitTag.Get(id).Result;
                return View(_TblPOTransitTag);
            }
            catch (Exception ex)
            {
                return Json("EditPOTransitTag " + ex.Message);
            }
        }
        public ActionResult DeletePOTransitTag(int id)
        {
            try
            {
                APIPostResponse aPIPostResponse = new APIPostResponse();
                aPIPostResponse = _iPOTransitTag.Delete(id).Result;
                return Json(aPIPostResponse);
            }
            catch (Exception ex)
            {
                return Json("DeletePOTransitTag " + ex.Message);
            }
        }
    }
}

