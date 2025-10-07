using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Http;
using ERP.Business.Contracts.POTransit;
using ERP.Business;
using ERP.Web.Areas.Packing.Models;
using ERP.Business.Contracts.POImport;
using ERP.Web.Areas.POImport.Models;

namespace ERP.Web.Areas.POImport.Controllers
{
    [AuthLogin]
    [Area("POImport")]
    public class POImportController : Controller
    {
        TblPOTracking _TblPOTracking = new TblPOTracking();
        IHostingEnvironment _env;
        IPOImportContract _iPOImport;
        POImportModel POImport;
        public POImportController(IHostingEnvironment env, IPOImportContract so)
        {
            _env = env;
            _iPOImport = so;
        }
        public ActionResult ImportForm()
        {
            try
            {
                POImport = new POImportModel();
                POImport.EditMode = 0;
                POImport.CurrencyNameList = Helper.ConvertObjectToSelectList(_iPOImport.GetCurrencyNameList().Result);
                POImport.BranchList = Helper.ConvertObjectToSelectList(_iPOImport.GetListBranch().Result);
                POImport.SupplierList = Helper.ConvertObjectToSelectList(_iPOImport.GetSupplierList().Result);
                POImport.PONoList = Helper.FillDropDownList_Empty();
                POImport.InvoiceDate = DateTime.Now.Date;
                POImport.BillOfEntryDate = DateTime.Now.Date;
                return View(POImport);
            }
            catch (Exception ex)
            {
                return Json("ImportForm " + ex.Message);
            }
        }

        public ActionResult DeleteImportForm(int id)
        {
            try
            {
                _iPOImport.DeleteImportForm(id);
                return RedirectToAction("ImportFormList");
            }
            catch (Exception ex)
            {
                return Json("DeleteImportForm " + ex.Message);
            }
        }

        public JsonResult GetPONoList(long suppid)
        {
            try
            {

                return Json(_iPOImport.GetPONoList(suppid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetPONoList " + ex.Message);
            }
        }


        public ActionResult CreateImport_Partial(long[] poids)
        {
            try
            {
                List<ViewPOForImport> _vpochild = new List<ViewPOForImport>();
                _vpochild = _iPOImport.GetMultiPOChildRecord(poids).Result;
                int count = _vpochild.Select(x => x.CID).Distinct().Count();
                if (count > 1) { return Json("This PO has another Currency"); }
                List<POImportModel> _ListPoModel = new List<POImportModel>();
                POImportModel _pomodel;
                for (int i = 0; i < _vpochild.Count; i++)
                {
                    _pomodel = new POImportModel();
                    _pomodel.PONO = _vpochild[i].PONO;
                    _pomodel.RMName = _vpochild[i].Full_Name;
                    _pomodel.Code = _vpochild[i].RMCode;
                    _pomodel.Colour = _vpochild[i].ColorName;
                    _pomodel.Size = _vpochild[i].SizeName;
                    _pomodel.POQty = _vpochild[i].Qty;
                    _pomodel.Qty = 0.00;
                    _pomodel.PORate = _vpochild[i].Rate;
                    _pomodel.Unit = _vpochild[i].SuppUnit;
                    _pomodel.Rate = _vpochild[i].Rate;
                    _pomodel.AmountIn = 0.00;
                    _pomodel.POChildID = _vpochild[i].POChildID;
                    _pomodel.RItem_ID = _vpochild[i].RItem_Id;
                    _pomodel.IGSTRate = _vpochild[i].IGSTPer;

                    _pomodel.AmountInRs = 0.00;
                    _pomodel.Freight = 0.00;
                    _pomodel.Insurance = 0.00;
                    _pomodel.CustomDutyPer = 0.00;
                    _pomodel.CustomDuty = 0.00;
                    _pomodel.CessPer = 0.00;
                    _pomodel.CessAmt = 0.00;
                    _pomodel.IGSTAssesible = 0.00;

                    _pomodel.IGSTAmt = 0.00;
                    _pomodel.ClearingDeliveryChrgs = 0.00;
                    _pomodel.LandingCost = 0.00;
                    _pomodel.LandingCostUOM = 0.00;
                    _pomodel.ReceivedImportQty = _vpochild[i].ReceivedImportQty;
                    _pomodel.Balance = _vpochild[i].Qty - _vpochild[i].ReceivedImportQty;
                    lock (_ListPoModel)
                    {
                        _ListPoModel.Add(_pomodel);
                    }
                }
                return View("_CreateImport_MultiPO", _ListPoModel);
                //return View("_CreateGRN", _ListgrnModel);
            }
            catch (Exception ex)
            {
                return Json("CreateImport_Partial " + ex.Message);
            }
        }



        [HttpPost]
        public JsonResult SaveImportForm([FromBody] POImportModel POM)
        {
            try
            {
                bool status = false;
                ImportFormMaster _oImportFormMaster = new ImportFormMaster();
                if (POM.EditMode == 1)
                {
                    _oImportFormMaster.ImportFormMasterID = POM.ImportFormMasterID;
                }
                else
                {
                    _oImportFormMaster.ImportFormMasterID = 0;
                }
                _oImportFormMaster.BranchId = POM.BranchId;
                _oImportFormMaster.SupplierId = POM.SupplierId;
                _oImportFormMaster.InvoiceNo = POM.InvoiceNo;
                _oImportFormMaster.InvoiceDate = POM.InvoiceDate;
                _oImportFormMaster.BillOfEntryNo = POM.BillOfEntryNo;
                _oImportFormMaster.BillOfEntryDate = POM.BillOfEntryDate;
                _oImportFormMaster.CurrencyId = POM.CurrencyId;
                _oImportFormMaster.Conversion = POM.Conversion;
                _oImportFormMaster.TotalFreight = POM.TotalFreight;
                _oImportFormMaster.TotalInsurance = POM.TotalInsurance;
                _oImportFormMaster.TotalQty = POM.TotalQty;
                _oImportFormMaster.TotalAmountRs = POM.TotalAmountRs;
                _oImportFormMaster.ClearingCharges = POM.ClearingCharges;
                _oImportFormMaster.SessionYear = Helper.Create_Sort_Session();
                _oImportFormMaster.UserId = HttpContext.Session.GetInt32("userid").Value;
                _oImportFormMaster.EntryDate = DateTime.Now;
                _oImportFormMaster.FooterCurrencyId = POM.FooterCurrencyId;
                _oImportFormMaster.FooterConversion = POM.FooterConversion;
                _oImportFormMaster.FooterAmount = POM.FooterAmount;
                ImportFormChild _oImportFormChild;
                List<ImportFormChild> icollection = new List<ImportFormChild>();
                for (int i = 0; i < POM.POImportChildModel.Count; i++)
                {
                    _oImportFormChild = new ImportFormChild();
                    _oImportFormChild.ImportFormChildID = 0;
                    _oImportFormChild.POChildId = POM.POImportChildModel[i].POChildID;
                    _oImportFormChild.ImportFormMasterID = _oImportFormMaster.ImportFormMasterID;
                    _oImportFormChild.RitemID = POM.POImportChildModel[i].RItemId;
                    _oImportFormChild.Size = POM.POImportChildModel[i].Size;
                    _oImportFormChild.Colour = POM.POImportChildModel[i].Colour;
                    _oImportFormChild.Qty = POM.POImportChildModel[i].Qty;
                    _oImportFormChild.CostUnitSName = POM.POImportChildModel[i].CostUnitSName;
                    _oImportFormChild.Rate = POM.POImportChildModel[i].Rate;
                    _oImportFormChild.AmountIn = POM.POImportChildModel[i].AmountIn;
                    _oImportFormChild.AmountInRs = POM.POImportChildModel[i].AmountInRs;
                    _oImportFormChild.Freight = POM.POImportChildModel[i].Freight;
                    _oImportFormChild.Insurance = POM.POImportChildModel[i].Insurance;
                    _oImportFormChild.CustomDutyPer = POM.POImportChildModel[i].CustomDutyPer;
                    _oImportFormChild.CustomDuty = POM.POImportChildModel[i].CustomDuty;
                    _oImportFormChild.CessPer = POM.POImportChildModel[i].CessPer;
                    _oImportFormChild.CessAmt = POM.POImportChildModel[i].CessAmt;
                    _oImportFormChild.IGSTAssesibleValue = POM.POImportChildModel[i].IGSTAssesible;
                    _oImportFormChild.IGSTRate = POM.POImportChildModel[i].IGSTRate;
                    _oImportFormChild.IGSTAmt = POM.POImportChildModel[i].IGSTAmt;
                    _oImportFormChild.ClearingDeliveryChrgs = POM.POImportChildModel[i].ClearingDeliveryChrgs;
                    _oImportFormChild.LandingCost = POM.POImportChildModel[i].LandingCost;
                    _oImportFormChild.LandingCostPerUOM = POM.POImportChildModel[i].LandingCostUOM;

                    _oImportFormChild.SNo = i + 1;

                    lock (icollection)
                    {
                        icollection.Add(_oImportFormChild);
                    }
                    //OrderChildID++;
                }
                _oImportFormMaster.ImportFormChild = icollection;
                //string result = "";
                APIPostResponse aPIPostResponse = new APIPostResponse();
                if (POM.EditMode == 1)
                {
                    aPIPostResponse = _iPOImport.PutImportForm(_oImportFormMaster).Result;
                }
                else
                {
                    aPIPostResponse = _iPOImport.PostImportForm(_oImportFormMaster).Result;
                }
                //return new JsonResult { Data = new { status = status } };
                //status = true;
                //return Json(new { status = status });
                return Json(aPIPostResponse);
            }
            catch (Exception ex)
            {
                return Json("SaveImportForm " + ex.Message);
            }
        }

        public ActionResult ImportFormList()
        {
            try
            {
                POImport = new POImportModel();
                POImport.InvoiceDateFrom = DateTime.Now.Date;
                POImport.InvoiceDateTo = DateTime.Now.Date;
                POImport.BillOfEntryDateTo = DateTime.Now.Date;
                POImport.BillOfEntryDateFrom = DateTime.Now.Date;
                return View(POImport);
            }
            catch (Exception ex)
            {
                return Json("ImportFormList " + ex.Message);
            }
        }
        public JsonResult CheckInvoiceNo(string InvoiceNo)
        {
            try
            {
                return Json(_iPOImport.CheckInvoiceNo(InvoiceNo).Result);
            }
            catch (Exception ex)
            {
                return Json("CheckInvoiceNo " + ex.Message);
            }
        }
        [HttpPost]
        public ActionResult LoadDataImportForm(POSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _iPOImport.LoadDataImportForm(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("POList_Partial " + ex.Message);
            }
        }


        public ActionResult ImportFormList_Partial(long id)
        {
            try
            {
                var data = _iPOImport.GetImportFormList(id).Result;
                return PartialView("_ImportFormList", data);
            }
            catch (Exception ex)
            {
                return Json("ImportFormList_Partial " + ex.Message);
            }
        }
    }
}

