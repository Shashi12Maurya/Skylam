using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.AllowedIP.Models;
using ERP.Web.Areas.Bank.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MySqlX.XDevAPI.Common;
using System;
using System.Collections.Generic;

namespace ERP.Web.Areas.AllowedIP.Controllers
{
    [AuthLogin]
    [Area("AllowedIP")]
    public class AllowedIPController : Controller
    {
        AllowedIPModel _oAllowedIPModel = new AllowedIPModel();
        IHostingEnvironment _env;
        IAllowedIPContract _iallowedip;

        public AllowedIPController(IHostingEnvironment env, IAllowedIPContract un)
        {
            _env = env;
            _iallowedip = un;
        }

        public ActionResult AllowedIPList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("AllowedIPList " + ex.Message);
            }
        }

       

        public ActionResult CreateAllowedIP()
        {
            try
            {
                _oAllowedIPModel = new AllowedIPModel();
                List<AllowedIPDetails> _lstIPDetails = _iallowedip.GetAllowedIdList().Result;

                _oAllowedIPModel.IPList = _lstIPDetails;
                return View("CreateAllowedIP", _oAllowedIPModel);
            }
            catch (Exception ex)
            {
                return Json("CreateAllowedIP" + ex.Message);
            }
        }

        public ActionResult Delete(int id)
        {
            try
            {
                _iallowedip.Delete(id);
                return RedirectToAction("CreateAllowedIP");
            }
            catch (Exception ex)
            {
                return Json("DeleteAllowedIP " + ex.Message);
            }
        }
        [HttpGet]
        public ActionResult EditAllowedIP(int AllowedIPId)
        {
            try
            {
                AllowedIPDetails _bank = new AllowedIPDetails();
                _bank = _iallowedip.Get(AllowedIPId).Result;
                //_oAllowedIPModel = new AllowedIPModel();
                //_oAllowedIPModel.Remark = _bank.Remark;
                //_oAllowedIPModel.IPProvider = _bank.IPProvider;
                //_oAllowedIPModel.IP = _bank.IP;
                ////_oAllowedIPModel.AllowedIPId = _bank.AllowedIPId;
                //List<AllowedIPDetails> _lstIPDetails = _iallowedip.GetAllowedIdList().Result;

                //_oAllowedIPModel.IPList = _lstIPDetails;
                //return View("CreateAllowedIP", _oAllowedIPModel);

                return Json(_bank);
            }
            catch (Exception ex)
            {
                return Json("EditAllowedIP " + ex.Message);
            }
        }

        [HttpPost]
        public IActionResult CreateAllowedIP(AllowedIPModel AIP)
        {
            try
            {
                string result = "";

                if (!ModelState.IsValid)
                    return View(AIP);

                // Duplicate check only for new insert
                if (AIP.AllowedIPId == 0)
                {
                    int duplicate = _iallowedip.CheckDuplicate(AIP.IP).Result;
                    if (duplicate > 0)
                        return BadRequest("1");
                }

                // Build entity object
                AllowedIPDetails UN = new AllowedIPDetails
                {
                    AllowedIPId = AIP.AllowedIPId == 0 ? _iallowedip.GetNewAllowedIPId().Result : AIP.AllowedIPId,
                    IP = AIP.IP,
                    IPProvider = AIP.IPProvider,
                    Remark = AIP.Remark,
                    EntryDate = DateTime.Now.Date,
                    SessionYear = Helper.Create_Session(),
                    UserId = HttpContext.Session.GetInt32("userid") ?? 0
                };

                // Save
                if (AIP.AllowedIPId == 0)
                {
                    result = _iallowedip.Post(UN).Result;
                }
                else
                {
                    result = _iallowedip.Put(UN).Result;
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return Json("CreateAllowedIP " + ex.Message);
            }
        }



       
    }
}
