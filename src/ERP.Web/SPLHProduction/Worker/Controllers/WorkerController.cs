using ERP.Business;
using ERP.Business.Contracts.SPLHProduction;
using ERP.Domain.Entities;
using ERP.Web.Areas.Worker.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.Worker.Controllers
{
    [AuthLogin]
    [Area("Worker")]
    public class WorkerController : Controller
    {
        WorkerDetails _user = new WorkerDetails();
        IHostingEnvironment _env;
        IWorkerContract _iworker;

        public WorkerController(IHostingEnvironment env, IWorkerContract worker)
        {
            _env = env;
            _iworker = worker;
        }

        public ActionResult WorkerList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("WorkerList " + ex.Message);
            }
        }

        public ActionResult WorkerList_Partial(String search)
        {
            try
            {

                return PartialView("_WorkerList", _iworker.GetWorkerList(search).Result);

            }
            catch (Exception ex)
            {
                return Json("WorkerList_Partial " + ex.Message);
            }
        }

        public ActionResult CreateWorker()
        {
            try
            {
                WorkerModel _workermodel = new WorkerModel();
                _workermodel.ContractorList = Helper.ConvertObjectToSelectList(_iworker.GetContractorList().Result);
                _workermodel.ProfileList = Helper.ConvertObjectToSelectList(_iworker.GetWProfileList().Result);
                return View(_workermodel);
            }
            catch (Exception ex)
            {
                return Json("CreateWorker " + ex.Message);
            }
        }

        public ActionResult EditWorker(int id)
        {
            try
            {
                WorkerDetails _workerdetails = new WorkerDetails();
                _workerdetails = _iworker.Get(id).Result;
                WorkerModel _workermodel = new WorkerModel();
                _workermodel.WorkerID = _workerdetails.WorkerID;
                _workermodel.WorkerName = _workerdetails.WorkerName;
                _workermodel.Remark = _workerdetails.Remark;
                _workermodel.ProfileList = Helper.ConvertObjectToSelectList(_iworker.GetWProfileList().Result);
                _workermodel.WorkerProfileID = _workerdetails.WorkerProfileID;
                _workermodel.ContractorList = Helper.ConvertObjectToSelectList(_iworker.GetContractorList().Result);
                _workermodel.ContractorID = _workerdetails.ContractorID;
                if (_workerdetails.Active == 1)
                {
                    _workermodel.ChkActive = true;
                }
                _workermodel.Active = _workerdetails.Active;
               
                return View(_workermodel);
            }
            catch (Exception ex)
            {
                return Json("EditWorker " + ex.Message);
            }
        }

        //public ActionResult DeleteWorker(int id)
        //{
        //    try
        //    {
        //        _iworker.Delete(id);
        //        return RedirectToAction("WorkerList");
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("DeleteWorker " + ex.Message);
        //    }
        //}

        [HttpPost]
        public IActionResult CreateWorker(WorkerModel workerm)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    WorkerDetails _workerdetails = new WorkerDetails();
                    int duplicate = 0;
                    duplicate = _iworker.CheckDuplicate(workerm.WorkerName).Result;
                    if (duplicate == 0)
                    {

                        _workerdetails.WorkerID = 0;
                        _workerdetails.WorkerProfileID = workerm.WorkerProfileID;
                        _workerdetails.ContractorID = workerm.ContractorID;
                        _workerdetails.WorkerName = workerm.WorkerName;
                        _workerdetails.Remark = workerm.Remark;
                        _workerdetails.EntryDate = DateTime.Now;
                        _workerdetails.UserId = HttpContext.Session.GetInt32("userid").Value;
                     
                        if (workerm.ChkActive == true)
                        {
                            _workerdetails.Active = 1;
                        }
                        else
                        {
                            _workerdetails.Active = 0;
                        }
                        
                        string result = _iworker.Post(_workerdetails).Result;
                        ModelState.Clear();
                        return Ok(result);
                    }
                    else
                    {
                        return BadRequest("1");
                    }
                }
                return View(workerm);
            }
            catch (Exception ex)
            {
                return Json("CreateWorker " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditWorker")]
        public IActionResult EditWorker(WorkerModel workerm)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    WorkerDetails _workerdetails = new WorkerDetails();

                    _workerdetails.WorkerID = workerm.WorkerID;
                    _workerdetails.WorkerProfileID = workerm.WorkerProfileID;
                    _workerdetails.ContractorID = workerm.ContractorID;
                    _workerdetails.WorkerName = workerm.WorkerName;
                    _workerdetails.Remark = workerm.Remark;
                 
                    if (workerm.ChkActive == true)
                    {
                        _workerdetails.Active = 1;
                    }
                    else
                    {
                        _workerdetails.Active = 0;
                    }
                   
                    string result = _iworker.Put(_workerdetails).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(workerm);
            }
            catch (Exception ex)
            {
                return Json("EditWorker " + ex.Message);
            }
        }
    }
}
