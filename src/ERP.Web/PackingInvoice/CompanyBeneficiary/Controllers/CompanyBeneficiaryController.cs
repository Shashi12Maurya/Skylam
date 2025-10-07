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
    [Area("CompanyBeneficiary")]
    public class CompanyBeneficiaryController : Controller
    {
        CompanyBeneficiaryModel _CBeneficiaryModel = new CompanyBeneficiaryModel();
        CompanyBeneficiaryBankDetails CBeneficiaryBankDetails = new CompanyBeneficiaryBankDetails();

        IHostingEnvironment _env;
        ICompanyBeneficiaryContract _iComapnyBeneficiary;

        public CompanyBeneficiaryController(IHostingEnvironment env, ICompanyBeneficiaryContract CompanyBeneficiary)
        {
            _env = env;
            _iComapnyBeneficiary = CompanyBeneficiary;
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
                return PartialView("_List", _iComapnyBeneficiary.GetCompanyBeneficiaryList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("List_Partial " + ex.Message);
            }
        }

        public ActionResult CreateCompanyBeneficiary()
        {
            try
            {
                _CBeneficiaryModel = new CompanyBeneficiaryModel();
                _CBeneficiaryModel.BankList = Helper.ConvertObjectToSelectList(_iComapnyBeneficiary.GetBankNameList().Result);
                _CBeneficiaryModel.CompanyList = Helper.ConvertObjectToSelectList(_iComapnyBeneficiary.GetCompanyList().Result);
                _CBeneficiaryModel.BeneficiaryBankID = _iComapnyBeneficiary.GetNewBeneficiaryBankID().Result;
                _CBeneficiaryModel.CompanyID = 1; // for default company
                return View(_CBeneficiaryModel);
            }
            catch (Exception ex)
            {
                return Json("CreateCompanyBeneficiary " + ex.Message);
            }
        }

        public ActionResult EditCompanyBeneficiary(int id)
        {
            try
            {
                CBeneficiaryBankDetails = new CompanyBeneficiaryBankDetails();
                CBeneficiaryBankDetails = _iComapnyBeneficiary.GetCompanyBeneficiaryBankDetails(id).Result;

                _CBeneficiaryModel = new CompanyBeneficiaryModel();
                _CBeneficiaryModel.BankList = Helper.ConvertObjectToSelectList(_iComapnyBeneficiary.GetBankNameList().Result);
                _CBeneficiaryModel.CompanyList = Helper.ConvertObjectToSelectList(_iComapnyBeneficiary.GetCompanyList().Result);
                _CBeneficiaryModel.BankID = CBeneficiaryBankDetails.BankID;
                _CBeneficiaryModel.BeneficiaryBankID = id;
                _CBeneficiaryModel.CompanyID = CBeneficiaryBankDetails.CompanyID;
                _CBeneficiaryModel.BankAddress = CBeneficiaryBankDetails.BankAddress;
                _CBeneficiaryModel.SwiftID = CBeneficiaryBankDetails.SwiftID;
                _CBeneficiaryModel.Remark = CBeneficiaryBankDetails.Remark;
                _CBeneficiaryModel.AccountNumber = CBeneficiaryBankDetails.AccountNumber;

                return View(_CBeneficiaryModel);
            }
            catch (Exception ex)
            {
                return Json("EditCompanyBeneficiary " + ex.Message);
            }
        }


        [HttpPost]
        public ActionResult CreateCompanyBeneficiary(CompanyBeneficiaryModel _CBeneficiaryModel)
        {
            try
            {
                if (ModelState.IsValid)
                {

                    CBeneficiaryBankDetails = new CompanyBeneficiaryBankDetails();

                    if (_CBeneficiaryModel.Remark == null)
                    {
                        CBeneficiaryBankDetails.Remark = "-";
                    }
                    else
                    {
                        CBeneficiaryBankDetails.Remark = _CBeneficiaryModel.Remark;
                    }

                    CBeneficiaryBankDetails.BeneficiaryBankID = _iComapnyBeneficiary.GetNewBeneficiaryBankID().Result;
                    CBeneficiaryBankDetails.CompanyID = _CBeneficiaryModel.CompanyID;
                    CBeneficiaryBankDetails.BankID = _CBeneficiaryModel.BankID;
                    CBeneficiaryBankDetails.BankAddress = _CBeneficiaryModel.BankAddress;
                    CBeneficiaryBankDetails.SwiftID = _CBeneficiaryModel.SwiftID;
                    CBeneficiaryBankDetails.AccountNumber = _CBeneficiaryModel.AccountNumber;
                    CBeneficiaryBankDetails.UserID = HttpContext.Session.GetInt32("userid").Value;

                    string result = _iComapnyBeneficiary.Post(CBeneficiaryBankDetails).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(_CBeneficiaryModel);
            }
            catch (Exception ex)
            {
                return Json("CreateCompanyBeneficiary " + ex.Message);
            }
        }


        [HttpPost, ActionName("EditCompanyBeneficiary")]
        public IActionResult EditCompanyBeneficiary(CompanyBeneficiaryModel _CBeneficiaryModel)
        {
            try
            {
                if (ModelState.IsValid)
                {

                    CBeneficiaryBankDetails = new CompanyBeneficiaryBankDetails();

                    if (_CBeneficiaryModel.Remark == null)
                    {
                        CBeneficiaryBankDetails.Remark = "-";
                    }
                    else
                    {
                        CBeneficiaryBankDetails.Remark = _CBeneficiaryModel.Remark;
                    }
                    CBeneficiaryBankDetails.BeneficiaryBankID = _CBeneficiaryModel.BeneficiaryBankID;
                    CBeneficiaryBankDetails.CompanyID = _CBeneficiaryModel.CompanyID;
                    CBeneficiaryBankDetails.BankID = _CBeneficiaryModel.BankID;
                    CBeneficiaryBankDetails.BankAddress = _CBeneficiaryModel.BankAddress;
                    CBeneficiaryBankDetails.SwiftID = _CBeneficiaryModel.SwiftID;
                    CBeneficiaryBankDetails.AccountNumber = _CBeneficiaryModel.AccountNumber;
                    CBeneficiaryBankDetails.UserID = HttpContext.Session.GetInt32("userid").Value;

                    string result = _iComapnyBeneficiary.Put(CBeneficiaryBankDetails).Result;
                    ModelState.Clear();
                    return Ok(result);

                }
                return View(_CBeneficiaryModel);
            }
            catch (Exception ex)
            {
                return Json("EditCompanyBeneficiary " + ex.Message);
            }
        }


        public ActionResult DeleteCompanyBeneficiary(int id)
        {
            try
            {
                _iComapnyBeneficiary.DeleteCompanyBeneficiary(id);
                return RedirectToAction("HSNList");
            }
            catch (Exception ex)
            {
                return Json("DeleteCompanyBeneficiary " + ex.Message);
            }
        }
        public JsonResult RefreshBank()
        {
            try
            {
                return Json(_iComapnyBeneficiary.GetBankNameList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshBank " + ex.Message);
            }
        }


    }
}
