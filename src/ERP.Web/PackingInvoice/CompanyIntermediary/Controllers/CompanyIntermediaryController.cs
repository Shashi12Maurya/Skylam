using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.Packing.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.HSN.Controllers
{
    [AuthLogin]
    [Area("CompanyIntermediary")]
    public class CompanyIntermediaryController : Controller
    {
        CompanyIntermediaryModel _CIntermediaryModel = new CompanyIntermediaryModel();
        CompanyIntermediaryBankDetails CIntermediaryBankDetails = new CompanyIntermediaryBankDetails();

        IHostingEnvironment _env;
        ICompanyIntermediaryContract _iCompanyIntermediary;

        public CompanyIntermediaryController(IHostingEnvironment env, ICompanyIntermediaryContract CompanyIntermediary)
        {
            _env = env;
            _iCompanyIntermediary = CompanyIntermediary;
        }

        public ActionResult List()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("List " + ex.Message);
            }
        }

        public ActionResult List_Partial(String search)
        {
            try
            {
                return PartialView("_List", _iCompanyIntermediary.GetCompanyIntermediaryList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("List_Partial " + ex.Message);
            }
        }

        public ActionResult CreateCompanyIntermediary()
        {
            try
            {
                _CIntermediaryModel = new CompanyIntermediaryModel();
                _CIntermediaryModel.BankList = Helper.ConvertObjectToSelectList(_iCompanyIntermediary.GetBankNameList().Result);
                _CIntermediaryModel.CompanyList = Helper.ConvertObjectToSelectList(_iCompanyIntermediary.GetCompanyList().Result);
                _CIntermediaryModel.IntermediaryBankID = _iCompanyIntermediary.GetNewIntermediaryBankID().Result;
                _CIntermediaryModel.CompanyID = 1; // for default company
                return View(_CIntermediaryModel);
            }
            catch (Exception ex)
            {
                return Json("CreateCompanyIntermediary " + ex.Message);
            }
        }

        public ActionResult EditCompanyIntermediary(int id)
        {
            try
            {
                CIntermediaryBankDetails = new CompanyIntermediaryBankDetails();
                CIntermediaryBankDetails = _iCompanyIntermediary.GetCompanyIntermediaryBankDetails(id).Result;

                _CIntermediaryModel = new CompanyIntermediaryModel();
                _CIntermediaryModel.BankList = Helper.ConvertObjectToSelectList(_iCompanyIntermediary.GetBankNameList().Result);
                _CIntermediaryModel.CompanyList = Helper.ConvertObjectToSelectList(_iCompanyIntermediary.GetCompanyList().Result);
                _CIntermediaryModel.BankID = CIntermediaryBankDetails.BankID;
                _CIntermediaryModel.IntermediaryBankID = id;
                _CIntermediaryModel.CompanyID = CIntermediaryBankDetails.CompanyID;
                _CIntermediaryModel.BankAddress = CIntermediaryBankDetails.BankAddress;
                _CIntermediaryModel.SwiftID = CIntermediaryBankDetails.SwiftID;
                _CIntermediaryModel.Remark = CIntermediaryBankDetails.Remark;
                _CIntermediaryModel.RoutingNumber = CIntermediaryBankDetails.RoutingNumber;

                return View(_CIntermediaryModel);
            }
            catch (Exception ex)
            {
                return Json("EditCompanyIntermediary " + ex.Message);
            }
        }


        [HttpPost]
        public ActionResult CreateCompanyIntermediary(CompanyIntermediaryModel _CIntermediaryModel)
        {
            try
            {
                if (ModelState.IsValid)
                {

                    CIntermediaryBankDetails = new CompanyIntermediaryBankDetails();

                    if (_CIntermediaryModel.Remark == null)
                    {
                        CIntermediaryBankDetails.Remark = "-";
                    }
                    else
                    {
                        CIntermediaryBankDetails.Remark = _CIntermediaryModel.Remark;
                    }

                    CIntermediaryBankDetails.IntermediaryBankID = _iCompanyIntermediary.GetNewIntermediaryBankID().Result;
                    CIntermediaryBankDetails.CompanyID = _CIntermediaryModel.CompanyID;
                    CIntermediaryBankDetails.BankID = _CIntermediaryModel.BankID;
                    CIntermediaryBankDetails.BankAddress = _CIntermediaryModel.BankAddress;
                    CIntermediaryBankDetails.SwiftID = _CIntermediaryModel.SwiftID;
                    CIntermediaryBankDetails.RoutingNumber = _CIntermediaryModel.RoutingNumber;
                    CIntermediaryBankDetails.UserID = HttpContext.Session.GetInt32("userid").Value;

                    string result = _iCompanyIntermediary.Post(CIntermediaryBankDetails).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(_CIntermediaryModel);
            }
            catch (Exception ex)
            {
                return Json("CreateCompanyBeneficiary " + ex.Message);
            }
        }


        [HttpPost, ActionName("EditCompanyIntermediary")]
        public IActionResult EditCompanyIntermediary(CompanyIntermediaryModel _CIntermediaryModel)
        {
            try
            {
                if (ModelState.IsValid)
                {

                    CIntermediaryBankDetails = new CompanyIntermediaryBankDetails();

                    if (_CIntermediaryModel.Remark == null)
                    {
                        CIntermediaryBankDetails.Remark = "-";
                    }
                    else
                    {
                        CIntermediaryBankDetails.Remark = _CIntermediaryModel.Remark;
                    }
                    CIntermediaryBankDetails.IntermediaryBankID = _CIntermediaryModel.IntermediaryBankID;
                    CIntermediaryBankDetails.CompanyID = _CIntermediaryModel.CompanyID;
                    CIntermediaryBankDetails.BankID = _CIntermediaryModel.BankID;
                    CIntermediaryBankDetails.BankAddress = _CIntermediaryModel.BankAddress;
                    CIntermediaryBankDetails.SwiftID = _CIntermediaryModel.SwiftID;
                    CIntermediaryBankDetails.RoutingNumber = _CIntermediaryModel.RoutingNumber;
                    CIntermediaryBankDetails.UserID = HttpContext.Session.GetInt32("userid").Value;

                    string result = _iCompanyIntermediary.Put(CIntermediaryBankDetails).Result;
                    ModelState.Clear();
                    return Ok(result);

                }
                return View(_CIntermediaryModel);
            }
            catch (Exception ex)
            {
                return Json("EditCompanyIntermediary " + ex.Message);
            }
        }


        public ActionResult DeleteCompanyIntermediary(int id)
        {
            try
            {
                _iCompanyIntermediary.DeleteCompanyIntermediary(id);
                return RedirectToAction("HSNList");
            }
            catch (Exception ex)
            {
                return Json("DeleteCompanyIntermediary " + ex.Message);
            }
        }

        public JsonResult RefreshBank()
        {
            try
            {
                return Json(_iCompanyIntermediary.GetBankNameList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshBank " + ex.Message);
            }
        }


    }
}
