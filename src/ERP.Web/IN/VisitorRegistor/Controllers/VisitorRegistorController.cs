using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.VisitorRegistor.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Threading.Tasks;

namespace ERP.Web.Areas.VisitorRegistor.Controllers
{
    [AuthLogin]
    [Area("VisitorRegistor")]
    public class VisitorRegistorController : Controller
    {
        VisitorRegistorModel _visitmodel = new VisitorRegistorModel();
        IHostingEnvironment _env;
        IVisitorRegistorContract _ivisitor;

        public VisitorRegistorController(IHostingEnvironment env, IVisitorRegistorContract visit)
        {
            _env = env;
            _ivisitor = visit;
        }

        public ActionResult VisitorRegistorList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("VisitorRegistorList " + ex.Message);
            }
        }

        public ActionResult VisitorRegistorList_Partial(String search)
        {
            try
            {
                return PartialView("_VisitorRegistorList", _ivisitor.GetVisitorRegistorList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("VisitorRegistorList_Partial " + ex.Message);
            }
        }

        public ActionResult CreateVisitorRegistor()
        {
            try
            {
                _visitmodel = new VisitorRegistorModel();
                _visitmodel.VisitorRegistorId = _ivisitor.GetNewVisitorRegistorId().Result;
                _visitmodel.InTimeList = Helper.FillDropDownList_TimeAMPM();
                _visitmodel.OutTimeList = Helper.FillDropDownList_TimeAMPM();
                _visitmodel.VisitDate = DateTime.Now.Date;
                return View(_visitmodel);
            }
            catch (Exception ex)
            {
                return Json("CreateVisitorRegistor " + ex.Message);
            }
        }

        public ActionResult EditVisitorRegistor(int id)
        {
            try
            {
                VisitorRegistorDetails _visit = new VisitorRegistorDetails();
                _visit = _ivisitor.Get(id).Result;

                _visitmodel = new VisitorRegistorModel();
                _visitmodel.InTimeList = Helper.FillDropDownList_TimeAMPM();
                _visitmodel.OutTimeList = Helper.FillDropDownList_TimeAMPM();
                _visitmodel.VisitorRegistorId = _visit.VisitorRegistorId;
                _visitmodel.VisitDate = _visit.VisitDate;
                _visitmodel.VisitorsName = _visit.VisitorsName;
                _visitmodel.VisitorFrom = _visit.VisitorFrom;
                _visitmodel.WhomToMeet = _visit.WhomToMeet;
                _visitmodel.Purpose = _visit.Purpose;
                _visitmodel.MobileNo = _visit.MobileNo;
                _visitmodel.InTime = _visit.InTime;
                _visitmodel.InTimeAMPM = _visit.InTimeAMPM;
                _visitmodel.OutTime = _visit.OutTime;
                _visitmodel.OutTimeAMPM = _visit.OutTimeAMPM;
                _visitmodel.RemarkIfAny = _visit.RemarkIfAny;
                _visitmodel.PhotoPath = _visit.PhotoPath;
                return View(_visitmodel);
            }
            catch (Exception ex)
            {
                return Json("EditVisitorRegistor " + ex.Message);
            }
        }

        [HttpPost]
        public async Task<ActionResult> CreateVisitorRegistor(VisitorRegistorModel VRM, IFormFile file)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    int duplicate = 0;
                    if (duplicate == 0)
                    {
                        VisitorRegistorDetails _visit = new VisitorRegistorDetails();
                        _visit.VisitorRegistorId = _ivisitor.GetNewVisitorRegistorId().Result;
                        _visit.VisitDate = VRM.VisitDate;
                        _visit.VisitorsName = VRM.VisitorsName;
                        _visit.VisitorFrom = VRM.VisitorFrom;
                        _visit.WhomToMeet = VRM.WhomToMeet;
                        _visit.Purpose = VRM.Purpose;
                        _visit.MobileNo = VRM.MobileNo;
                        _visit.InTime = VRM.InTime;
                        _visit.InTimeAMPM = VRM.InTimeAMPM;
                        _visit.OutTime = VRM.OutTime;
                        _visit.OutTimeAMPM = VRM.OutTimeAMPM;
                        _visit.RemarkIfAny = VRM.RemarkIfAny;
                        _visit.PhotoPath = VRM.PhotoPath;
                        if (file != null)
                        {
                            var webRoot = _env.WebRootPath;
                            string Empfilename = file.FileName;
                            int pos = file.FileName.LastIndexOf(".");
                            Empfilename = file.FileName.Substring(0, pos);
                            Empfilename = file.FileName.Replace(Empfilename, _visit.VisitorRegistorId.ToString());
                            var uploads = Path.Combine("uploads/Visitor'sphotos", Empfilename);
                            var path = Path.Combine(_env.WebRootPath, uploads);
                            using (var fileStream = new FileStream(path, FileMode.Create))
                            {
                                await file.CopyToAsync(fileStream);
                            }
                            _visit.PhotoPath = uploads;
                        }
                        else
                        {
                            _visit.PhotoPath = "VisitorRegistor/Visitor'sphotos/Visitorphoto.jpg";
                        }
                        _visit.Session_Year = Helper.Create_Session();
                        _visit.UserId = HttpContext.Session.GetInt32("userid").Value;
                        string result = _ivisitor.Post(_visit).Result;
                        ModelState.Clear();
                        //return Ok(result);
                        return RedirectToAction("VisitorRegistorList");
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(VRM);
            }
            catch (Exception ex)
            {
                return Json("CreateVisitorRegistor " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditVisitorRegistor")]
        public async Task<ActionResult> EditVisitorRegistor(VisitorRegistorModel VRM, IFormFile file)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    VisitorRegistorDetails _Visit = new VisitorRegistorDetails();
                    _Visit.VisitorRegistorId = VRM.VisitorRegistorId;
                    _Visit.VisitDate = VRM.VisitDate;
                    _Visit.VisitorsName = VRM.VisitorsName;
                    _Visit.VisitorFrom = VRM.VisitorFrom;
                    _Visit.WhomToMeet = VRM.WhomToMeet;
                    _Visit.Purpose = VRM.Purpose;
                    _Visit.MobileNo = VRM.MobileNo;
                    _Visit.InTime = VRM.InTime;
                    _Visit.InTimeAMPM = VRM.InTimeAMPM;
                    _Visit.OutTime = VRM.OutTime;
                    _Visit.OutTimeAMPM = VRM.OutTimeAMPM;
                    _Visit.RemarkIfAny = VRM.RemarkIfAny;
                    _Visit.PhotoPath = VRM.PhotoPath;
                    if (file != null)
                    {
                        var webRoot = _env.WebRootPath;
                        string Empfilename = file.FileName;
                        int pos = file.FileName.LastIndexOf(".");
                        Empfilename = file.FileName.Substring(0, pos);
                        Empfilename = file.FileName.Replace(Empfilename, _Visit.VisitorRegistorId.ToString());
                        var uploads = Path.Combine("uploads/Visitor'sphotos", Empfilename);
                        var path = Path.Combine(_env.WebRootPath, uploads);
                        using (var fileStream = new FileStream(path, FileMode.Create))
                        {
                            await file.CopyToAsync(fileStream);
                        }
                        _Visit.PhotoPath = uploads;
                    }
                    else
                    {
                        _Visit.PhotoPath = "VisitorRegistor/Visitor'sphotos/Visitorphoto.jpg";
                    }
                    _Visit.Session_Year = Helper.Create_Session();
                    _Visit.UserId = HttpContext.Session.GetInt32("userid").Value;

                    string result = _ivisitor.Put(_Visit).Result;
                    ModelState.Clear();
                    //return Ok(result);
                    return RedirectToAction("VisitorRegistorList");
                }
                //return View(VRM);
                return RedirectToAction("VisitorRegistorList");
            }
            catch (Exception ex)
            {
                return Json("EditVisitorRegistor " + ex.Message);
            }
        }

    }
}
