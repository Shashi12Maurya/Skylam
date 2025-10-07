using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.CostingElement.Controllers
{
    [AuthLogin]
    [Area("CostingElement")]
    public class CostingElementController : Controller
    {

        CostingElementDetails _costingElement = new CostingElementDetails();
        IHostingEnvironment _env;
        ICostingElementContract _icostingElement;

        public CostingElementController(IHostingEnvironment env, ICostingElementContract coste)
        {
            _env = env;
            _icostingElement = coste;
        }

        public ActionResult CostingElementList()
        {
            return View();
        }

        public ActionResult CostingElementList_Partial(String search)
        {
            return PartialView("_CostingElementList", _icostingElement.GetCostingElementList(search).Result);
        }

        public ActionResult CreateCostingElement()
        {
            _costingElement = new CostingElementDetails();
            return View(_costingElement);
        }

        public ActionResult DeleteCostingElement(int id)
        {
            _icostingElement.Delete(id);
            return RedirectToAction("CostingElementList");
        }

        public ActionResult EditCostingElement(int id)
        {
            _costingElement = new CostingElementDetails();
            _costingElement = _icostingElement.Get(id).Result;
            return View(_costingElement);
        }

        [HttpPost]
        public IActionResult CreateCostingElement(CostingElementDetails CostED)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    duplicate = _icostingElement.CheckDuplicate(CostED.CostingElementName).Result;
                    if (duplicate == 0)
                    {
                        CostED.EntryDate = DateTime.Now.Date;
                        CostED.SessionYear = Helper.Create_Session();
                        CostED.UserId = HttpContext.Session.GetInt32("userid").Value;
                        CostED.CostingElementId = _icostingElement.GetNewCostingElementId().Result;
                        string result = _icostingElement.Post(CostED).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }

                }
                return View(CostED);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost, ActionName("EditCostingElement")]
        public IActionResult EditCostingElement(CostingElementDetails CostED)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    string result = _icostingElement.Put(CostED).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(CostED);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
