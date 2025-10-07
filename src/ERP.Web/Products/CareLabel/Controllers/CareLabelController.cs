using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.CareLabel.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Threading.Tasks;

namespace ERP.Web.Areas.CareLabel.Controllers
{
    [AuthLogin]
    [Area("CareLabel")]
    public class CareLabelController : Controller
    {
        CareLabelModel _Clabelmodel = new CareLabelModel();
        IHostingEnvironment _env;
        ICareLabelContract _iclabelcon;
        public CareLabelController(IHostingEnvironment env, ICareLabelContract ICLC)
        {
            _env = env;
            _iclabelcon = ICLC;
        }

        public ActionResult CreateCareLabel()
        {
            try
            {
                _Clabelmodel = new CareLabelModel();
                _Clabelmodel.BuyerList = Helper.ConvertObjectToSelectList(_iclabelcon.BuyerList().Result);
                return View(_Clabelmodel);
            }
            catch (Exception ex)
            {
                return Json("CreateCareLabel " + ex.Message);
            }
        }

        public ActionResult CareLabelList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("CareLabelList " + ex.Message);
            }
        }

        public ActionResult CareLabelList_Partial(String search)
        {
            try
            {
                return PartialView("_CareLabelList", _iclabelcon.GetCareLabelDetailsList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("CareLabelList_Partial " + ex.Message);
            }
        }

        [HttpPost]
        public async Task<ActionResult> CreateCareLabel(CareLabelModel CLM, IFormFile file)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    CareLabelDetails _carelabel = new CareLabelDetails();
                    //int duplicate = 0;
                    //duplicate = _iclabelcon.CheckDuplicate(CLM.CareLabelLName , CLM.BuyerId ).Result;
                    //if (duplicate == 0)
                    //{
                    _carelabel.CareLabelID = _iclabelcon.GetNewCarelabelId().Result;
                    _carelabel.CareLabelLName = CLM.CareLabelLName;
                    _carelabel.BuyerId = CLM.BuyerId;
                    _carelabel.Description = CLM.Description;
                    _carelabel.SessionYear = Helper.Create_Session();
                    _carelabel.UserID = HttpContext.Session.GetInt32("userid").Value;
                    _carelabel.EntryDate = DateTime.Now.Date;
                    _carelabel.PhotoPath = CLM.PhotoPath;
                    if (file != null)
                    {
                        var webRoot = _env.WebRootPath;
                        string Empfilename = file.FileName;
                        int pos = file.FileName.LastIndexOf(".");
                        Empfilename = file.FileName.Substring(0, pos);
                        Empfilename = file.FileName.Replace(Empfilename, _carelabel.CareLabelID.ToString());
                        var uploads = Path.Combine("uploads/carelablephotos", Empfilename);
                        var path = Path.Combine(_env.WebRootPath, uploads);
                        using (var fileStream = new FileStream(path, FileMode.Create))
                        {
                            await file.CopyToAsync(fileStream);
                        }
                        _carelabel.PhotoPath = uploads;
                    }
                    else
                    {
                        _carelabel.PhotoPath = "uploads/carelablephotos/CareLablePhoto.jpg";
                    }
                    string result = _iclabelcon.Post(_carelabel).Result;
                    ModelState.Clear();
                    return RedirectToAction("CreateCareLabel");
                    //}
                    //else
                    //{
                    //    return BadRequest("1");
                    //}
                }
                return View(CLM);
            }
            catch (Exception ex)
            {
                return Json("CreateCareLabel " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditCareLabel")]
        public async Task<IActionResult> EditCareLabel(CareLabelModel CL, IFormFile file)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    CareLabelDetails _carelabel = new CareLabelDetails();
                    _carelabel.CareLabelID = CL.CareLabelID;
                    _carelabel.BuyerId = CL.BuyerId;
                    _carelabel.Description = CL.Description;
                    _carelabel.CareLabelLName = CL.CareLabelLName;
                    _carelabel.PhotoPath = CL.PhotoPath;
                    if (file != null)
                    {
                        var webRoot = _env.WebRootPath;
                        string Empfilename = file.FileName;
                        int pos = file.FileName.LastIndexOf(".");
                        Empfilename = file.FileName.Substring(0, pos);
                        Empfilename = file.FileName.Replace(Empfilename, _carelabel.CareLabelID.ToString());
                        var uploads = Path.Combine("uploads/carelablephotos", Empfilename);
                        var path = Path.Combine(_env.WebRootPath, uploads);
                        using (var fileStream = new FileStream(path, FileMode.Create))
                        {
                            await file.CopyToAsync(fileStream);
                        }
                        _carelabel.PhotoPath = uploads;
                    }
                    else
                    {
                        _carelabel.PhotoPath = "uploads/carelablephotos/CareLablePhoto.jpg";
                    }
                    string result = _iclabelcon.Put(_carelabel).Result;
                    ModelState.Clear();
                    return RedirectToAction("CareLabelList");
                }
                return View(CL);
            }
            catch (Exception ex)
            {
                return Json("EditCareLabel " + ex.Message);
            }
        }

        public ActionResult EditCareLabel(int id)
        {
            try
            {
                CareLabelDetails _subcate = new CareLabelDetails();
                _subcate = _iclabelcon.Get(id).Result;

                _Clabelmodel = new Models.CareLabelModel();
                _Clabelmodel.BuyerList = Helper.ConvertObjectToSelectList(_iclabelcon.BuyerList().Result);
                _Clabelmodel.CareLabelID = _subcate.CareLabelID;
                _Clabelmodel.BuyerId = _subcate.BuyerId;
                _Clabelmodel.CareLabelLName = _subcate.CareLabelLName;
                _Clabelmodel.Description = _subcate.Description;
                _Clabelmodel.PhotoPath = _subcate.PhotoPath;
                return View(_Clabelmodel);
            }
            catch (Exception ex)
            {
                return Json("EditCareLabel " + ex.Message);
            }
        }

        public ActionResult DeleteCareLabel(int id)
        {
            try
            {
                _iclabelcon.Delete(id);
                return RedirectToAction("CareLabelList");
            }
            catch (Exception ex)
            {
                return Json("DeleteCareLabel " + ex.Message);
            }
        }
    }
}
