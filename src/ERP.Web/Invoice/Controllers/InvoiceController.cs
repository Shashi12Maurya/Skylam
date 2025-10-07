using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.Dispatch.Models;
using ERP.Web.Areas.Invoice.Models;
using FastMember;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;

namespace ERP.Web.Areas.Invoice.Controllers
{
    [AuthLogin]
    [Area("Invoice")]
    public class InvoiceController : Controller
    {
        InvoiceModel _invoicemodel = new InvoiceModel();
        IHostingEnvironment _env;
        IInvoiceContract _iinvoice;

        public InvoiceController(IHostingEnvironment env, IInvoiceContract iinv)
        {
            _env = env;
            _iinvoice = iinv;
        }
        public ActionResult PendingInvoiceDispatchList()
        {
            try
            {
                _invoicemodel = new InvoiceModel();
                _invoicemodel.BuyerList = Helper.ConvertObjectToSelectList(_iinvoice.GetBuyerCodeList().Result);
                _invoicemodel.DateFrom = DateTime.Now;
                _invoicemodel.DateTo = DateTime.Now;
                return View(_invoicemodel);
            }
            catch (Exception ex)
            {
                return Json("PendingInvoiceDispatchList" + ex.Message);
            }
        }
        [HttpPost]
        public ActionResult LoadData(InvoiceSearch _osearch)
        {
            AuthStaticClass.AuthString = HttpContext.Session.GetString("AuthString");
            try
            {
                _osearch.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _osearch.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _osearch.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _osearch.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _osearch.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _osearch.searchValue = Request.Form["search[value]"].FirstOrDefault();
                var result = _iinvoice.LoadData(_osearch).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }
        [HttpGet]
        public ActionResult CreateDomesticInvoice(long id)
        {
            AuthStaticClass.AuthString = HttpContext.Session.GetString("AuthString");
            try
            {
                _invoicemodel = new InvoiceModel();
                _invoicemodel.DispatchMasterId = id;
                _invoicemodel.BranchList = Helper.ConvertObjectToSelectList(_iinvoice.GetListBranch().Result);
                _invoicemodel.InvoiceList = Helper.ConvertObjectToSelectList(_iinvoice.GetDomesticInvoiceNoList().Result);
                _invoicemodel.InvoiceNo = _iinvoice.GetNewDomesticInvoiceNO().Result;
                _invoicemodel.InvoiceSNo = _iinvoice.GetNewDomesticInvoiceSerial().Result;
                _invoicemodel.InvoiceDate = DateTime.Now.Date;
                CompanyDetails _ocomp = new CompanyDetails();
                _ocomp = _iinvoice.GetCompanyDetails().Result;
                _invoicemodel.ExporterName = _ocomp.CName;
                _invoicemodel.ExporterAddress = _ocomp.AddressOffice;
                _invoicemodel.GSTState = _ocomp.GSTN;
                _invoicemodel.PANNO = _ocomp.PANNo;
                //_invoicemodel.DeclarationText = "I declare that no input tax credit of the Central Goods and Services Tax or of the integrated Goods and Services\r\nTax has been availed for any of the inputs or input services used in the manufacture of the export goods.";
                _invoicemodel.BuyerList = Helper.ConvertObjectToSelectList(_iinvoice.GetBuyerCodeList().Result);
                _invoicemodel.ConsigneeList = Helper.ConvertObjectToSelectList(_iinvoice.GetConsigneeNameList().Result);
                _invoicemodel.DeliveryTermList = Helper.ConvertObjectToSelectList(_iinvoice.GetInvoiceDeliveryTermsList().Result);
                _invoicemodel.PaymentTermList = Helper.ConvertObjectToSelectList(_iinvoice.GetInvoicePaymentTermsList().Result);



                List<INV_ViewDispatchProductList> listVDispatchProduct = new List<INV_ViewDispatchProductList>();
                listVDispatchProduct = _iinvoice.GetRecordForInvoice(id).Result;
                _invoicemodel.TaxList = Helper.ConvertObjectToSelectList(_iinvoice.FillTax().Result);


                List<InvoiceChildModel> listinvchildmodel = new List<InvoiceChildModel>();
                InvoiceChildModel invchildmodel;
                if (listVDispatchProduct.Count() > 0)
                {
                    int totalqty = 0;
                    double totalamount = 0.0;
                    foreach (var packing in listVDispatchProduct)
                    {
                        invchildmodel = new InvoiceChildModel();
                        invchildmodel.OrderNo = packing.OrderNo;
                        invchildmodel.Code = packing.Code;
                        invchildmodel.GradeCode = packing.GradeCode;
                        invchildmodel.Qty = packing.Quantity;
                        totalqty += packing.Quantity;
                        invchildmodel.Unit = packing.USName;
                        invchildmodel.Price = packing.Price;
                        invchildmodel.ActualRate = packing.Price;
                        invchildmodel.Amount = packing.Quantity * packing.Price;
                        totalamount += invchildmodel.Amount;
                        invchildmodel.FitemID = packing.FitemId;
                        invchildmodel.TaxId = packing.ProductTaxId;
                        invchildmodel.TaxPer = packing.TaxPer;
                        invchildmodel.HSNCode = packing.ProductHSNCode;
                        invchildmodel.HSNId = packing.ProductHSNId;
                        invchildmodel.OrderMasterId = packing.OrderMasterId;
                        lock (listinvchildmodel)
                        {
                            listinvchildmodel.Add(invchildmodel);
                        }
                    }
                    _invoicemodel.InvoiceChildModel = listinvchildmodel;
                    _invoicemodel.TotalQty = totalqty;
                    _invoicemodel.TotalAmount = totalamount;
                    _invoicemodel.BuyerID = listVDispatchProduct[0].BuyerId;
                    _invoicemodel.BuyerStateId = listVDispatchProduct[0].BuyerStateId;
                    _invoicemodel.CID = listVDispatchProduct[0].CID;
                    _invoicemodel.CSName = listVDispatchProduct[0].CSName;
                    _invoicemodel.BuyerState = listVDispatchProduct[0].BuyerStateName;
                    _invoicemodel.BuyerAddress = listVDispatchProduct[0].BuyerAddress;
                    _invoicemodel.DispatchDocNo = listVDispatchProduct[0].DispatchNo;
                    _invoicemodel.BuyerOrderno = listVDispatchProduct[0].OrderNo;
                    _invoicemodel.MotorVehicleNo = listVDispatchProduct[0].VehicleNo;
                    _invoicemodel.DeclarationText = listVDispatchProduct[0].Declaration1 + "\n" + listVDispatchProduct[0].Declaration2 + "\n" + listVDispatchProduct[0].Declaration3;
                    _invoicemodel.FinalDestination = listVDispatchProduct[0].BuyerStateName;

                    _invoicemodel.TotalAmount = totalamount;
                }
                return View(_invoicemodel);
            }
            catch (Exception ex)
            {
                return Json("CreateInvoice " + ex.Message);
            }
        }
        public JsonResult GetTaxAmtinWords(string invoiceamt)
        {
            AuthStaticClass.AuthString = HttpContext.Session.GetString("AuthString");
            try
            {
                return Json(Helper.ConvertDoubletoWords(invoiceamt));
            }
            catch (Exception ex)
            {
                return Json("GetAmtinWords " + ex.Message);
            }
        }
        public JsonResult GetConsigneeRecord(long consigneeid)
        {
            try
            {
                return Json(_iinvoice.GetConsigneeRecord(consigneeid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetConsigneeRecord " + ex.Message);
            }
        }
        public JsonResult GetBuyerDetails(long id)
        {
            try
            {
                return Json(_iinvoice.GetBuyerDetails(id).Result);
            }
            catch (Exception ex)
            {
                return Json("GetBuyerDetails " + ex.Message);
            }
        }
        public JsonResult GetAmtinWords(string invoiceamt)
        {
            try
            {
                return Json(Helper.ConvertDoubletoWords(invoiceamt));
            }
            catch (Exception ex)
            {
                return Json("GetAmtinWords " + ex.Message);
            }
        }
        public JsonResult GetAmtWithTaxinWords(string invoiceamt)
        {
            try
            {
                return Json(Helper.ConvertDoubletoWords(invoiceamt));
            }
            catch (Exception ex)
            {
                return Json("GetAmtinWords " + ex.Message);
            }
        }
        public JsonResult RefreshBuyer()
        {
            try
            {
                return Json(_iinvoice.GetBuyerCodeList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshDimension " + ex.Message);
            }
        }
        public JsonResult RefreshConsignee()
        {
            try
            {
                return Json(_iinvoice.GetConsigneeNameList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshConsignee " + ex.Message);
            }
        }
        public JsonResult GetBranchDetails(int branchid)
        {
            try
            {
                return Json(_iinvoice.GetBranchDetails(branchid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetBranchDetails " + ex.Message);
            }
        }
        [HttpPost]
        public JsonResult SaveDomesticInvoice([FromBody] InvoiceModel InvModel)
        {
            try
            {
                INV_DomesticInvoiceMaster DInv = new INV_DomesticInvoiceMaster();
                if (InvModel.EditMode == 1)
                {
                    DInv.DomesticInvoiceID = InvModel.InvoiceID;
                    DInv.DomesticInvoiceNo = InvModel.InvoiceNo;  //_iinvoice.GetNewInvoiceNO().Result;
                    DInv.DomesticInvoiceSNo = InvModel.InvoiceSNo;
                }
                else
                {
                    DInv.DomesticInvoiceID = 0;//from Api
                    DInv.DomesticInvoiceSNo = 0;//from Api
                    DInv.DomesticInvoiceNo = InvModel.InvoiceNo;//from Api
                }
                DInv.DispatchMasterId = InvModel.DispatchMasterId;
                DInv.DomesticInvoiceDate = InvModel.InvoiceDate;
                DInv.BuyerID = InvModel.BuyerID;
                DInv.BuyerAddress = InvModel.BuyerAddress;
                DInv.BranchId = InvModel.BranchId;
                DInv.CID = InvModel.CID;
                DInv.CSName = InvModel.CSName;   //Currency
                DInv.MotorVehicleNo = InvModel.MotorVehicleNo;
                DInv.BillOfLading = InvModel.BillOfLading;
                DInv.MultiPackingNo = "-";
                DInv.BuyerOrderno = InvModel.BuyerOrderno;
                DInv.PackingMarks = InvModel.PackingMarks;
                DInv.ShippingMarks = InvModel.ShippingMarks;
                DInv.CartonsDimension = InvModel.CartonsDimension;
                DInv.TotalCarton = InvModel.TotalCarton;
                DInv.GrossWeight = InvModel.GrossWeight;
                DInv.NetWeight = InvModel.NetWeight;
                DInv.TotalVol5 = InvModel.CBM;
                DInv.TotalVol6 = InvModel.UserCBM;

                DInv.TotalCGST = InvModel.TotalCGST;
                DInv.TotalIGST = InvModel.TotalIGST;
                DInv.TotalSGST = InvModel.TotalSGST;
                DInv.AmtWords = InvModel.AmtWords; //"-";
                DInv.TotalQty = InvModel.TotalQty;
                DInv.TotalAmount = InvModel.TotalAmount;
                DInv.TotalTaxAmount = InvModel.TaxAmount;
                DInv.TotalAmountAfterTax = InvModel.TotalAmountAfterTax;
                DInv.Freight = InvModel.Freight;
                DInv.SH = InvModel.SH;
                DInv.Other = InvModel.Other;
                DInv.RoundOff = InvModel.RoundOff;
                DInv.NetAmount = InvModel.NetAmount;
                DInv.SessionYear = Helper.Create_Session();
                DInv.UserID = HttpContext.Session.GetInt32("userid").Value;
                DInv.LessDiscount = InvModel.LessDiscount;
                DInv.AdvanceAmount = InvModel.AdvanceAmount;
                DInv.Reference = InvModel.Reference;
                DInv.BranchState = InvModel.BranchState;
                DInv.BranchAdd = InvModel.BranchAdd;
                DInv.BuyerState = InvModel.BuyerState;
                DInv.ConsigneeId = InvModel.ConsigneeId;
                DInv.ConsigneeAdd = InvModel.ConsigneeAdd;
                DInv.DeliveryNoteDate = InvModel.DeliveryNoteDate;
                DInv.RefrenceNoDate = InvModel.RefrenceNoDate;
                DInv.DeliveryTermDiscription = InvModel.DeliveryTermDiscription;
                DInv.EWayBillNo = InvModel.EWayBillNo;
                DInv.OtherRefrenceLUT = InvModel.OtherRefrenceLUT;
                DInv.FinalDestination = InvModel.FinalDestination;
                DInv.GSTState = InvModel.GSTState;
                DInv.PANNO = InvModel.PANNO;
                DInv.DispatchDocNo = InvModel.DispatchDocNo;
                DInv.DispatchThrough = InvModel.DispatchThrough;
                DInv.DeclarationText = InvModel.DeclarationText;
                DInv.TaxAmtWords = InvModel.TaxAmtWords;
                DInv.DeliveryTermId = InvModel.DeliveryTermId;
                DInv.PaymentTermId = InvModel.PaymentTermId;
                DInv.UserInvoiceNo = InvModel.UserInvoiceNo;

                DInv.DispatchBranchId = InvModel.DispatchBranchId;
                DInv.IsDispatchBranchId = InvModel.IsDispatchBranchId;
                DInv.BuyerGSTIN = InvModel.BuyerGSTIN;
                DInv.DispatchBranchName = InvModel.DispatchBranchName;
                DInv.DispatchBranchState = InvModel.DispatchBranchState;
                DInv.DispatchBranchAddress = InvModel.DispatchBranchAddress;
                DInv.NetBalance = InvModel.NetBalance;
                DInv.PreviousBalance = InvModel.PreviousBalance;
                DInv.DispatchBranchGSTIN = InvModel.DispatchBranchGSTIN;

                DInv.BuyerInvoiceAmount = InvModel.BuyerInvoiceAmount;
                DInv.TCSDeductAmount = InvModel.TCSDeductAmount;
                DInv.IsScrapInvoice = InvModel.IsScrapInvoice;
                INV_DomesticInvoiceChild _InvChild;
                List<INV_DomesticInvoiceChild> icollection = new List<INV_DomesticInvoiceChild>();
                //long InvChildID = _iinvoice.GetNewInvoiceChildID().Result;
                //int sno = 1;
                foreach (var _modelChild in InvModel.InvoiceChildModel)
                {
                    _InvChild = new INV_DomesticInvoiceChild();
                    _InvChild.DomesticInvoiceChildID = 0;
                    _InvChild.DomesticInvoiceID = DInv.DomesticInvoiceID;
                    _InvChild.SNo = _modelChild.SNo;
                    _InvChild.FitemId = _modelChild.FitemID;
                    _InvChild.PartyCode = _modelChild.PartyCode;
                    _InvChild.Code = _modelChild.Code;
                    _InvChild.Color = _modelChild.CLName;
                    _InvChild.Description = _modelChild.Description;
                    _InvChild.ProductSizeId = _modelChild.ProductSizeId;
                    _InvChild.ProductSize = _modelChild.ProductSizeName;
                    _InvChild.Qty = _modelChild.Qty;
                    _InvChild.Rate = _modelChild.Price;
                    _InvChild.Amount = _modelChild.Amount;
                    _InvChild.Unit = _modelChild.Unit;
                    _InvChild.HSNId = _modelChild.HSNId;
                    _InvChild.HSNCode = _modelChild.HSNCode;
                    _InvChild.TaxId = _modelChild.TaxId;
                    _InvChild.TaxPer = _modelChild.TaxPer;
                    _InvChild.Tax = _modelChild.TaxName;
                    _InvChild.IGSTPer = _modelChild.IGSTPer;
                    _InvChild.IGSTAmt = _modelChild.IGSTAmt;
                    _InvChild.CGSTPer = _modelChild.CGSTPer;
                    _InvChild.CGSTAmt = _modelChild.CGSTAmt;
                    _InvChild.SGSTPer = _modelChild.CGSTAmt;
                    _InvChild.SGSTAmt = _modelChild.CGSTAmt;
                    _InvChild.AmtAfterTax = _modelChild.AmtAfterTax;
                    _InvChild.OrderNo = _modelChild.OrderNo;
                    _InvChild.FinalRate = _modelChild.FinalRate;
                    _InvChild.LineDiscountAmount = _modelChild.LineDiscountAmount;
                    _InvChild.LineDiscountPer = _modelChild.LineDiscountPer;
                    _InvChild.ActualRate = _modelChild.ActualRate;
                    lock (icollection)
                    {
                        icollection.Add(_InvChild);
                    }
                }
                DInv.INV_DomesticInvoiceChild = icollection;
                INV_DispatchInvoice _DispatchInv;
                List<INV_DispatchInvoice> listDispatchInv = new List<INV_DispatchInvoice>();

                foreach (var _modelChild in InvModel.DispatchInvoiceModel)
                {
                    _DispatchInv = new INV_DispatchInvoice();
                    _DispatchInv.DispatchInvoiceID = 0;
                    _DispatchInv.DomesticInvoiceID = DInv.DomesticInvoiceID;
                    _DispatchInv.DispatchMasterID = _modelChild.DispatchMasterId;

                    lock (listDispatchInv)
                    {
                        listDispatchInv.Add(_DispatchInv);
                    }
                }
                DInv.INV_DispatchInvoice = listDispatchInv;

                APIPostResponse _oaPIPostResponse = new APIPostResponse();
                if (InvModel.EditMode == 1)
                { _oaPIPostResponse = _iinvoice.DomesticPut(DInv).Result; }
                else
                { _oaPIPostResponse = _iinvoice.DomesticPost(DInv).Result; }

                return Json(_oaPIPostResponse);
            }
            catch (Exception ex)
            {
                return Json("SaveInvoice " + ex.Message);
            }
        }
        [HttpGet]
        public ActionResult DomesticInvoiceList()
        {
            try
            {
                _invoicemodel = new InvoiceModel();
                _invoicemodel.SessionList = Helper.ConvertObjectToSelectList_WithText(_iinvoice.GetSessionYearList().Result);
                _invoicemodel.BuyerList = Helper.ConvertObjectToSelectList(_iinvoice.GetBuyerCodeList().Result);
                _invoicemodel.MonthList = Helper.ConvertObjectToSelectList(_iinvoice.GetMonthList().Result);
                _invoicemodel.YearList = Helper.ConvertObjectToSelectList_WithText(_iinvoice.GetYearList().Result);
                _invoicemodel.CurrencyList = Helper.ConvertObjectToSelectList(_iinvoice.GetCurrencyList().Result);
                _invoicemodel.DateFrom = DateTime.Now.Date;
                _invoicemodel.DateTo = DateTime.Now.Date;
                return View(_invoicemodel);
            }
            catch (Exception ex)
            {
                return Json("InvoiceList " + ex.Message);
            }
        }
        [HttpPost]
        public ActionResult LoadDomesticInvoiceData(InvoiceSearch _obj)
        {
            try
            {
                _obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _iinvoice.LoadDomesticInvoiceData(_obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("InvoiceList_Partial " + ex.Message);
            }
        }
        public ActionResult DomesticInvoiceDelete(long id)
        {
            try
            {
                string result = _iinvoice.DomesticInvoiceDelete(id).Result;
                //return RedirectToAction("InvoiceList");
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("InvoiceDelete " + ex.Message);
            }
        }
        public JsonResult CheckDublicateDomesticInvoiceNo(string Code)
        {
            try
            {
                return Json(_iinvoice.CheckDublicateDomesticInvoiceNo(Code).Result);
            }
            catch (Exception ex)
            {
                return Json("CheckProductCode " + ex.Message);
            }
        }
        public JsonResult RefreshPaymentTerms()
        {
            try
            {
                return Json(_iinvoice.GetInvoicePaymentTermsList().Result);
            }
            catch (Exception ex)
            {
                return Json("CheckProductCode " + ex.Message);
            }
        }
        public JsonResult RefreshDeliveryTerms()
        {
            try
            {
                return Json(_iinvoice.GetInvoiceDeliveryTermsList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshDeliveryTerms " + ex.Message);
            }
        }
        public JsonResult GetBuyerCurrentDomesticInvoiceDetails(long BuyerId, long InvoiceId)
        {
            AuthStaticClass.AuthString = HttpContext.Session.GetString("AuthString");
            try
            {
                return Json(_iinvoice.GetBuyerCurrentDomesticInvoiceDetails(BuyerId, InvoiceId).Result);
            }
            catch (Exception ex)
            {
                return Json("GetBuyerCurrentDomesticInvoiceDetails " + ex.Message);
            }
        }
        public JsonResult CheckUserDomesticInvoiceNo(int UserInvoiceNo, DateTime invoicedate)
        {
            AuthStaticClass.AuthString = HttpContext.Session.GetString("AuthString");
            try
            {
                string sort_session = Helper.Create_Sort_Session_FromDate(Convert.ToDateTime(invoicedate));
                var data = new { status = _iinvoice.CheckUserDomesticInvoiceNo(UserInvoiceNo, invoicedate).Result, SessionYear = sort_session };
                return Json(data);
            }
            catch (Exception ex)
            {
                return Json("CheckUserPONo " + ex.Message);
            }
        }
        public JsonResult GetTaxRate(int taxid)
        {
            AuthStaticClass.AuthString = HttpContext.Session.GetString("AuthString");
            try
            {
                return Json(_iinvoice.GetTaxRate(taxid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetTaxRate " + ex.Message);
            }
        }

        public ActionResult EditDomesticInvoice(long id)
        {
            AuthStaticClass.AuthString = HttpContext.Session.GetString("AuthString");
            try
            {
                List<ViewDomesticInvoice> icollection = new List<ViewDomesticInvoice>();
                icollection = _iinvoice.GetViewDomesticInvoice(id).Result;
                InvoiceModel _invoicemodel = new InvoiceModel();
                _invoicemodel.BuyerList = Helper.ConvertObjectToSelectList(_iinvoice.GetBuyerCodeList().Result);
                _invoicemodel.BranchList = Helper.ConvertObjectToSelectList(_iinvoice.GetListBranch().Result);
                _invoicemodel.InvoiceList = Helper.ConvertObjectToSelectList(_iinvoice.GetDomesticInvoiceNoList().Result);
                _invoicemodel.ConsigneeList = Helper.ConvertObjectToSelectList(_iinvoice.GetConsigneeNameList().Result);
                _invoicemodel.DeliveryTermList = Helper.ConvertObjectToSelectList(_iinvoice.GetInvoiceDeliveryTermsList().Result);
         
                _invoicemodel.PaymentTermList = Helper.ConvertObjectToSelectList(_iinvoice.GetInvoicePaymentTermsList().Result);
                _invoicemodel.InvoiceID = icollection.FirstOrDefault().DomesticInvoiceID;
                _invoicemodel.InvoiceNo = icollection.FirstOrDefault().DomesticInvoiceNo;
                _invoicemodel.InvoiceSNo = icollection.FirstOrDefault().DomesticInvoiceSNo;
                _invoicemodel.InvoiceDate = icollection.FirstOrDefault().DomesticInvoiceDate;

                _invoicemodel.BuyerID = icollection.FirstOrDefault().BuyerID;
                _invoicemodel.BranchId = icollection.FirstOrDefault().BranchId;
                _invoicemodel.BuyerOrderno = icollection.FirstOrDefault().BuyerOrderno;
                _invoicemodel.EditMode = 1;

                _invoicemodel.BranchState = icollection.FirstOrDefault().BranchState;
                _invoicemodel.BranchAdd = icollection.FirstOrDefault().BranchAdd;
                _invoicemodel.BuyerState = icollection.FirstOrDefault().BuyerState;
                _invoicemodel.ConsigneeId = icollection.FirstOrDefault().ConsigneeId;
                _invoicemodel.ConsigneeAdd = icollection.FirstOrDefault().ConsigneeAdd;
                _invoicemodel.BuyerAddress = icollection.FirstOrDefault().BuyerAddress;
                _invoicemodel.DeliveryNoteDate = icollection.FirstOrDefault().DeliveryNoteDate;
                _invoicemodel.RefrenceNoDate = icollection.FirstOrDefault().RefrenceNoDate;
                _invoicemodel.DeliveryTermDiscription = icollection.FirstOrDefault().DeliveryTermDiscription;
                _invoicemodel.EWayBillNo = icollection.FirstOrDefault().EWayBillNo;
                _invoicemodel.OtherRefrenceLUT = icollection.FirstOrDefault().OtherRefrenceLUT;
                _invoicemodel.FinalDestination = icollection.FirstOrDefault().FinalDestination;
                _invoicemodel.GSTState = icollection.FirstOrDefault().GSTState;
                _invoicemodel.PANNO = icollection.FirstOrDefault().PANNO;
                _invoicemodel.DispatchDocNo = icollection.FirstOrDefault().DispatchDocNo;
                _invoicemodel.DispatchThrough = icollection.FirstOrDefault().DispatchThrough;
                _invoicemodel.DeclarationText = icollection.FirstOrDefault().DeclarationText;
                _invoicemodel.PaymentTermId = icollection.FirstOrDefault().PaymentTermId;
                _invoicemodel.DeliveryTermId = icollection.FirstOrDefault().DeliveryTermId;
                _invoicemodel.MotorVehicleNo = icollection.FirstOrDefault().MotorVehicleNo;
                _invoicemodel.BillOfLading = icollection.FirstOrDefault().BillOfLading;
                _invoicemodel.UserInvoiceNo = icollection.FirstOrDefault().UserInvoiceNo;
                _invoicemodel.DispatchMasterId = icollection.FirstOrDefault().DispatchMasterId;
                _invoicemodel.TaxList = Helper.ConvertObjectToSelectList(_iinvoice.FillTax().Result);

                _invoicemodel.DispatchBranchId = icollection.FirstOrDefault().DispatchBranchId;
                if (icollection.FirstOrDefault().IsDispatchBranchId == 1)
                    _invoicemodel.ChkDispatchBranch = true;
                _invoicemodel.BuyerGSTIN = icollection.FirstOrDefault().BuyerGSTIN;
                _invoicemodel.DispatchBranchName = icollection.FirstOrDefault().DispatchBranchName;
                _invoicemodel.DispatchBranchState = icollection.FirstOrDefault().DispatchBranchState;
                _invoicemodel.DispatchBranchAddress = icollection.FirstOrDefault().DispatchBranchAddress;
                _invoicemodel.NetBalance = icollection.FirstOrDefault().NetBalance;
                _invoicemodel.PreviousBalance = icollection.FirstOrDefault().PreviousBalance;
                _invoicemodel.BillAmount = icollection.FirstOrDefault().NetAmount;
                _invoicemodel.DispatchBranchGSTIN = icollection.FirstOrDefault().DispatchBranchGSTIN;
                INV_DomesticInvoiceMaster _oINVD = new INV_DomesticInvoiceMaster();
                _oINVD.DomesticInvoiceDate = DateTime.Now.Date;
                _oINVD.BuyerID = icollection[0].BuyerID;
                 var record = _iinvoice.GetInvoiceTotalBIllOFBuyer_Session(_oINVD).Result;
                _invoicemodel.BuyerInvoiceAmount = Convert.ToDouble(record);
                _invoicemodel.TCSDeductAmount = icollection.FirstOrDefault().TCSDeductAmount;
                InvoiceChildModel invchildmodel;
                List<InvoiceChildModel> listinvchildmodel = new List<InvoiceChildModel>();


                if (icollection != null)
                {
                    foreach (var invoicechild in icollection)
                    {
                        invchildmodel = new InvoiceChildModel();
                        invchildmodel.InvoiceChildID = invoicechild.DomesticInvoiceChildID;
                        invchildmodel.FitemID = invoicechild.FitemId;
                        invchildmodel.PartyCode = invoicechild.PartyCode;
                        invchildmodel.Code = invoicechild.Code;
                        invchildmodel.CLName = invoicechild.Color;
                        invchildmodel.Description = invoicechild.Description;
                        invchildmodel.ProductSizeId = invoicechild.ProductSizeId;
                        invchildmodel.ProductSizeName = invoicechild.ProductSize;
                        invchildmodel.Qty = invoicechild.Qty;
                        invchildmodel.Price = invoicechild.Rate;
                        invchildmodel.Amount = invoicechild.Amount;
                        invchildmodel.Unit = invoicechild.Unit;
                        invchildmodel.HSNId = invoicechild.HSNId;
                        invchildmodel.HSNCode = invoicechild.HSNCode;
                        invchildmodel.TaxId = invoicechild.TaxId;
                        invchildmodel.TaxPer = invoicechild.TaxPer;
                        invchildmodel.TaxName = invoicechild.Tax;
                        invchildmodel.IGSTPer = invoicechild.IGSTPer;
                        invchildmodel.IGSTAmt = invoicechild.IGSTAmt;
                        invchildmodel.CGSTPer = invoicechild.CGSTPer;
                        invchildmodel.CGSTAmt = invoicechild.CGSTAmt;
                        invchildmodel.SGSTPer = invoicechild.CGSTAmt;
                        invchildmodel.SGSTAmt = invoicechild.CGSTAmt;
                        invchildmodel.AmtAfterTax = invoicechild.AmtAfterTax;
                        invchildmodel.OrderNo = invoicechild.OrderNo;

                        invchildmodel.FinalRate = invoicechild.FinalRate;
                        invchildmodel.LineDiscountAmount = invoicechild.LineDiscountAmount;
                        invchildmodel.LineDiscountPer = invoicechild.LineDiscountPer;
                        invchildmodel.ActualRate = invoicechild.ActualRate;

                        lock (listinvchildmodel)
                        {
                            listinvchildmodel.Add(invchildmodel);
                        }
                    }
                    _invoicemodel.InvoiceChildModel = listinvchildmodel;

                    _invoicemodel.TotalQty = icollection.FirstOrDefault().TotalQty;
                    _invoicemodel.TotalAmount = icollection.FirstOrDefault().TotalAmount;

                    _invoicemodel.PackingMarks = icollection.FirstOrDefault().PackingMarks;
                    _invoicemodel.ShippingMarks = icollection.FirstOrDefault().ShippingMarks;
                    _invoicemodel.TotalCarton = icollection.FirstOrDefault().TotalCarton;
                    _invoicemodel.GrossWeight = icollection.FirstOrDefault().GrossWeight;
                    _invoicemodel.NetWeight = icollection.FirstOrDefault().NetWeight;
                    _invoicemodel.CartonsDimension = icollection.FirstOrDefault().CartonsDimension;
                    _invoicemodel.CBM = icollection.FirstOrDefault().TotalVol5;
                    _invoicemodel.UserCBM = icollection.FirstOrDefault().TotalVol6;

                    _invoicemodel.Freight = icollection.FirstOrDefault().Freight;


                    _invoicemodel.TotalCGST = icollection.FirstOrDefault().TotalCGST;
                    _invoicemodel.TotalIGST = icollection.FirstOrDefault().TotalIGST;
                    _invoicemodel.TotalSGST = icollection.FirstOrDefault().TotalSGST;
                    _invoicemodel.AmtWords = icollection.FirstOrDefault().AmtWords; //"-";

                    _invoicemodel.TaxAmount = icollection.FirstOrDefault().TotalTaxAmount;
                    _invoicemodel.TotalAmountAfterTax = icollection.FirstOrDefault().TotalAmountAfterTax;

                    _invoicemodel.SH = icollection.FirstOrDefault().SH;
                    _invoicemodel.Other = icollection.FirstOrDefault().Other;
                    _invoicemodel.RoundOff = icollection.FirstOrDefault().RoundOff;
                    _invoicemodel.NetAmount = icollection.FirstOrDefault().NetAmount;
                    _invoicemodel.LessDiscount = icollection.FirstOrDefault().LessDiscount;
                    _invoicemodel.AdvanceAmount = icollection.FirstOrDefault().AdvanceAmount;
                    _invoicemodel.Reference = icollection.FirstOrDefault().Reference;
                    _invoicemodel.TaxAmtWords = icollection.FirstOrDefault().TaxAmtWords;
                }
                if (icollection.FirstOrDefault().IsScrapInvoice == 1)
                {
                    _invoicemodel.ProductList = Helper.ConvertObjectToSelectList(_iinvoice.GetProductList().Result);
                    return View("CreateScrapInvoice", _invoicemodel);
                }
                List<INV_DispatchInvoice> listDispatchInv = new List<INV_DispatchInvoice>();
                listDispatchInv = _iinvoice.GetDispatchInvoice(id).Result;
                List<DispatchInvoiceModel> _listdispatchinvchildmodel = new List<DispatchInvoiceModel>();
                foreach (var one in listDispatchInv)
                {
                    DispatchInvoiceModel dispatchinvchildmodel = new DispatchInvoiceModel
                    {
                        DispatchMasterId = one.DispatchMasterID
                    };
                    _listdispatchinvchildmodel.Add(dispatchinvchildmodel);
                }
                _invoicemodel.DispatchInvoiceModel = _listdispatchinvchildmodel;
                return View("CreateDomesticInvoice", _invoicemodel);
            }
            catch (Exception ex)
            {
                return Json("EditInvoice " + ex.Message);
            }
        }


        [HttpGet]
        public ActionResult CreateMultiDomesticInvoice([FromQuery] long[] ids)
        {
            if (ids == null || ids.Length == 0)
            {
                return BadRequest("Invalid request. Please select at least one carton.");
            }

            try
            {

                InvoiceModel _invoicemodel = new InvoiceModel();
                _invoicemodel.BuyerList = Helper.ConvertObjectToSelectList(_iinvoice.GetBuyerCodeList().Result);
                _invoicemodel.BranchList = Helper.ConvertObjectToSelectList(_iinvoice.GetListBranch().Result);
                _invoicemodel.InvoiceList = Helper.ConvertObjectToSelectList(_iinvoice.GetDomesticInvoiceNoList().Result);
                _invoicemodel.ConsigneeList = Helper.ConvertObjectToSelectList(_iinvoice.GetConsigneeNameList().Result);
                _invoicemodel.DeliveryTermList = Helper.ConvertObjectToSelectList(_iinvoice.GetInvoiceDeliveryTermsList().Result);
                _invoicemodel.PaymentTermList = Helper.ConvertObjectToSelectList(_iinvoice.GetInvoicePaymentTermsList().Result);
                _invoicemodel.InvoiceNo = _iinvoice.GetNewDomesticInvoiceNO().Result;
                _invoicemodel.InvoiceSNo = _iinvoice.GetNewDomesticInvoiceSerial().Result;
                _invoicemodel.TaxList = Helper.ConvertObjectToSelectList(_iinvoice.FillTax().Result);
                _invoicemodel.InvoiceDate = DateTime.Now.Date;

                CompanyDetails _ocomp = _iinvoice.GetCompanyDetails().Result;
                _invoicemodel.ExporterName = _ocomp.CName;
                _invoicemodel.ExporterAddress = _ocomp.AddressOffice;
                _invoicemodel.GSTState = _ocomp.GSTN;
                _invoicemodel.PANNO = _ocomp.PANNo;

                List<DispatchInvoiceModel> _listdispatchinvchildmodel = new List<DispatchInvoiceModel>();
                foreach (var one in ids)
                {
                    DispatchInvoiceModel dispatchinvchildmodel = new DispatchInvoiceModel
                    {
                        DispatchMasterId = one
                    };
                    _listdispatchinvchildmodel.Add(dispatchinvchildmodel);
                }
                _invoicemodel.DispatchInvoiceModel = _listdispatchinvchildmodel;

                List<INV_ViewDispatchProductList> listVDispatchProduct = _iinvoice.GetMultiRecordForInvoice(ids).Result;
                List<InvoiceChildModel> listinvchildmodel = new List<InvoiceChildModel>();
                if (listVDispatchProduct.Count > 0)
                {
                    int totalqty = 0;
                    double totalamount = 0.0;
                    foreach (var packing in listVDispatchProduct)
                    {
                        InvoiceChildModel invchildmodel = new InvoiceChildModel
                        {
                            OrderNo = packing.OrderNo,
                            Code = packing.Code,
                            GradeCode = packing.GradeCode,
                            Qty = packing.Quantity,
                            Unit = packing.USName,
                            Price = packing.Price,
                            ActualRate = packing.Price,
                            Amount = packing.Quantity * packing.Price,
                            FitemID = packing.FitemId,
                            TaxId = packing.ProductTaxId,
                            TaxPer = packing.TaxPer,
                            HSNCode = packing.ProductHSNCode,
                            HSNId = packing.ProductHSNId,
                            OrderMasterId = packing.OrderMasterId
                        };
                        totalqty += packing.Quantity;
                        totalamount += invchildmodel.Amount;
                        listinvchildmodel.Add(invchildmodel);
                    }

                    _invoicemodel.InvoiceChildModel = listinvchildmodel;
                    _invoicemodel.TotalQty = totalqty;
                    _invoicemodel.TotalAmount = totalamount;
                    _invoicemodel.BuyerID = listVDispatchProduct[0].BuyerId;
                    INV_DomesticInvoiceMaster _oINVD = new INV_DomesticInvoiceMaster();
                    _oINVD.DomesticInvoiceDate = DateTime.Now.Date;
                    _oINVD.BuyerID = listVDispatchProduct[0].BuyerId;
                    var record = _iinvoice.GetInvoiceTotalBIllOFBuyer_Session(_oINVD).Result;
                    _invoicemodel.BuyerInvoiceAmount = Convert.ToDouble(record);
                    _invoicemodel.BuyerStateId = listVDispatchProduct[0].BuyerStateId;
                    _invoicemodel.CID = listVDispatchProduct[0].CID;
                    _invoicemodel.CSName = listVDispatchProduct[0].CSName;
                    _invoicemodel.BuyerState = listVDispatchProduct[0].BuyerStateName;
                    _invoicemodel.BuyerAddress = listVDispatchProduct[0].BuyerAddress;
                    _invoicemodel.DispatchDocNo = string.Join(",", listVDispatchProduct.Select(x => x.DispatchNo).Distinct());
                    _invoicemodel.BuyerOrderno = string.Join(",", listVDispatchProduct.Select(x => x.OrderNo).Distinct());
                    _invoicemodel.MotorVehicleNo = listVDispatchProduct[0].VehicleNo;
                    _invoicemodel.DeclarationText = $"{listVDispatchProduct[0].Declaration1}\n{listVDispatchProduct[0].Declaration2}\n{listVDispatchProduct[0].Declaration3}";
                    _invoicemodel.FinalDestination = listVDispatchProduct[0].BuyerStateName;
                    _invoicemodel.BuyerGSTIN = listVDispatchProduct[0].BuyerGSTIN;
                }



                return View("CreateDomesticInvoice", _invoicemodel);
            }
            catch (Exception ex)
            {
                return Json("Error: " + ex.Message);
            }
        }

        public JsonResult GetInvoiceTotalBIllOFBuyer_Session(DateTime invdate, long buyerid)
        {
            try
            {
                INV_DomesticInvoiceMaster _oINVD = new INV_DomesticInvoiceMaster();
                _oINVD.DomesticInvoiceDate = invdate;
                _oINVD.BuyerID = buyerid;
                var record = _iinvoice.GetInvoiceTotalBIllOFBuyer_Session(_oINVD).Result;
                return Json(record);
            }
            catch (Exception ex)
            {
                return Json("GetInvoiceTotalBIllOFBuyer_Session " + ex.Message);
            }
        }


        [HttpGet]
        public ActionResult CreateScrapInvoice()
        {
            AuthStaticClass.AuthString = HttpContext.Session.GetString("AuthString");
            try
            {
                _invoicemodel = new InvoiceModel();
                _invoicemodel.BranchList = Helper.ConvertObjectToSelectList(_iinvoice.GetListBranch().Result);
                _invoicemodel.InvoiceList = Helper.ConvertObjectToSelectList(_iinvoice.GetDomesticInvoiceNoList().Result);
                _invoicemodel.InvoiceNo = _iinvoice.GetNewDomesticInvoiceNO().Result;
                _invoicemodel.InvoiceSNo = _iinvoice.GetNewDomesticInvoiceSerial().Result;
                _invoicemodel.InvoiceDate = DateTime.Now.Date;
                CompanyDetails _ocomp = new CompanyDetails();
                _ocomp = _iinvoice.GetCompanyDetails().Result;
                _invoicemodel.ExporterName = _ocomp.CName;
                _invoicemodel.ExporterAddress = _ocomp.AddressOffice;
                _invoicemodel.GSTState = _ocomp.GSTN;
                _invoicemodel.PANNO = _ocomp.PANNo;

                _invoicemodel.BuyerList = Helper.ConvertObjectToSelectList(_iinvoice.GetBuyerCodeList().Result);
                _invoicemodel.ConsigneeList = Helper.ConvertObjectToSelectList(_iinvoice.GetConsigneeNameList().Result);
                _invoicemodel.DeliveryTermList = Helper.ConvertObjectToSelectList(_iinvoice.GetInvoiceDeliveryTermsList().Result);
                _invoicemodel.PaymentTermList = Helper.ConvertObjectToSelectList(_iinvoice.GetInvoicePaymentTermsList().Result);
                _invoicemodel.TaxList = Helper.ConvertObjectToSelectList(_iinvoice.FillTax().Result);
                _invoicemodel.TotalQty = 0;
                _invoicemodel.TotalAmount = 0.00;
                _invoicemodel.ProductList = Helper.ConvertObjectToSelectList(_iinvoice.GetProductList().Result);
                return View(_invoicemodel);
            }
            catch (Exception ex)
            {
                return Json("CreateInvoice " + ex.Message);
            }
        }

        public JsonResult GetProductDetails(int fitemid)
        {
            try
            {
                return Json(_iinvoice.GetProductDetails(fitemid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetProductDetails " + ex.Message);
            }
        }
        public ActionResult InvoiceListForApproval()
        {
            try
            {
                List<INV_ViewDomesticInvoicePendingList> _lstViewInvoiceApprovalDetails = new List<INV_ViewDomesticInvoicePendingList>();
                _lstViewInvoiceApprovalDetails = _iinvoice.InvoiceListForApproval().Result;
                return View(_lstViewInvoiceApprovalDetails);
            }
            catch (Exception ex)
            {
                return Json("InvoiceListForApproval " + ex.Message);
            }
        }
        [HttpPost]
        public JsonResult SaveApprovedStatus([FromBody] InvoiceModel SM)
        {
            try
            {
                INV_DomesticApproval _INV_DomesticApproval = new INV_DomesticApproval();
                _INV_DomesticApproval.ApprovedBy = HttpContext.Session.GetInt32("userid").Value;
                _INV_DomesticApproval.DomesticInvoiceID = SM.InvoiceID;
                _INV_DomesticApproval.IsApproved = 1;
                _INV_DomesticApproval.ApprovedDate = DateTime.Now;

                string result = _iinvoice.SaveApprovedStatus(_INV_DomesticApproval).Result;

                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("SaveApprovedStatus " + ex.Message);
            }
        }
    }
}
