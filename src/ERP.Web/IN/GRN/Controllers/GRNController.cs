using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.GRN.Models;
using ERP.Web.Areas.Product.Models;
using ERP.Web.Areas.RM.Models;
using FastMember;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.AspNetCore.Routing;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Web.Areas.GRN.Controllers
{
    [AuthLogin]
    [Area("GRN")]
    public class GRNController : Controller
    {
        GRNModel _oGRNModel = new GRNModel();
        IHostingEnvironment _env;
        IGRNContract _igrn;

        public GRNController(IHostingEnvironment env, IGRNContract g)
        {
            _env = env;
            _igrn = g;
        }

        public ActionResult GRNList()
        {
            try
            {
                _oGRNModel = new GRNModel();
                _oGRNModel.SessionList = Helper.ConvertObjectToSelectList_WithText(_igrn.GetSessionYearList().Result);

                _oGRNModel.SupplierList = Helper.ConvertObjectToSelectList(_igrn.GetSupplierList().Result);
                _oGRNModel.MonthList = Helper.ConvertObjectToSelectList(_igrn.GetMonthList().Result);
                _oGRNModel.YearList = Helper.ConvertObjectToSelectList_WithText(_igrn.GetYearList().Result);
                _oGRNModel.GRNDateFrom = DateTime.Now.Date;
                _oGRNModel.GRNDateTo = DateTime.Now.Date;
                _oGRNModel.GRNTypeList = Helper.ConvertObjectToSelectList(_igrn.GetGRNTypeList(0).Result); ;
                _oGRNModel.BranchList = Helper.ConvertObjectToSelectList(_igrn.GetListBranch().Result);
                _oGRNModel.UserList = Helper.ConvertObjectToSelectList(_igrn.GetUser().Result);

                _oGRNModel.RMCategoryList = Helper.ConvertObjectToSelectList(_igrn.GetRMCategoryList().Result);
                _oGRNModel.RMSubCategoryList = Helper.FillDropDownList_Empty();
                return View(_oGRNModel);
            }
            catch (Exception ex)
            {
                return Json("GRNList " + ex.Message);
            }
        }
        public JsonResult GetRMSubCategoryList(long rmcatid)
        {
            try
            {
                return Json(_igrn.GetRMSubCategoryList(rmcatid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRMSubCategoryList " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadDataGRNList(GRNSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _igrn.LoadDataGRNList(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("GRNList_Partial " + ex.Message);
            }
        }
        //public ActionResult GRNList_Partial(GRNSearch so)
        //{
        //    try
        //    {
        //        var data = _igrn.GetGRNList(so).Result;
        //        return PartialView("_GRNList", data);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("GRNList_Partial " + ex.Message);
        //    }
        //}

        public ActionResult GRNCancelList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("GRNCancelList " + ex.Message);
            }
        }
        public ActionResult GRNCancelList_Partial(string search)
        {
            try
            {
                return PartialView("_GRNCancelList", _igrn.GetListCancel(search).Result);
            }
            catch (Exception ex)
            {
                return Json("GRNCancelList_Partial " + ex.Message);
            }
        }

        [HttpGet]
        public ActionResult CreateGRN()
        {
            try
            {
                _oGRNModel = new GRNModel();
                _oGRNModel.SupplierList = Helper.ConvertObjectToSelectList(_igrn.GetSupplierList().Result);
                _oGRNModel.TaxList = Helper.ConvertObjectToSelectList(_igrn.GetTaxList().Result);
                _oGRNModel.PONoList = Helper.FillDropDownList_Empty();
                _oGRNModel.BillDate = DateTime.Now.Date;
                _oGRNModel.ChallanDate = DateTime.Now.Date;
                _oGRNModel.CurrentDate = DateTime.Now.Date.AddDays(1);
                _oGRNModel.GRNDate = DateTime.Now.Date;
                //GRNM.GRNNO = _igrn.GetNewGRNNO().Result;

                GRNMaster _oGRNMaster = new GRNMaster();
                _oGRNMaster.GRNDate = DateTime.Now.Date;
                _oGRNMaster = _igrn.GetGRNNo_Session(_oGRNMaster).Result;

                _oGRNModel.GRNNO = _oGRNMaster.GRNNO;
                _oGRNModel.BranchList = Helper.ConvertObjectToSelectList(_igrn.GetListBranch().Result);
                _oGRNModel.EditMode = 0;
                _oGRNModel.TaxId = 5;
                return View(_oGRNModel);
            }
            catch (Exception ex)
            {
                return Json("CreateGRN " + ex.Message);
            }
        }
        public JsonResult GetGRNNo_Session(DateTime grndate)
        {
            try
            {
                GRNMaster _oGRNMaster = new GRNMaster();
                _oGRNMaster.GRNDate = grndate;
                _oGRNMaster = _igrn.GetGRNNo_Session(_oGRNMaster).Result;
                return Json(_oGRNMaster);
            }
            catch (Exception ex)
            {
                return Json("GetGRNNo_Session " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult SaveGRN([FromBody] GRNModel GRNM)
        {
            try
            {
                bool status = false;
                GRNMaster grnMaster = new GRNMaster();
                if (GRNM.EditMode == 1)
                {
                    grnMaster.GRNID = GRNM.GRNID;
                    grnMaster.GRNNO = GRNM.GRNNO;
                    grnMaster.GRNSerial = GRNM.GRNSerial;
                    grnMaster.SessionYear = GRNM.SessionYear;
                }
                else
                {
                    grnMaster.GRNID = 0;
                    grnMaster.GRNNO = "-";
                    grnMaster.GRNSerial = 0;
                    grnMaster.SessionYear = "-";
                }

                grnMaster.PO_JobWork = GRNM.PO_JobWork; // add line when working on JW GRN  //1 for PO, 2 For JW, 3 FOR Mannual,4 For StocktransferGRN

                grnMaster.SupplierID = GRNM.SupplierID;
                grnMaster.POID = GRNM.POID;
                grnMaster.GRNDate = GRNM.GRNDate;
                grnMaster.BillNo = GRNM.BillNo;
                grnMaster.ChallanNo = GRNM.ChallanNo;
                grnMaster.VehicleNo = GRNM.VehicleNo;
                grnMaster.DriverName = GRNM.DriverName;
                grnMaster.Remark = GRNM.Remark;
                grnMaster.TotalQty = GRNM.TotalQty;
                grnMaster.TotalQtySUnit = GRNM.TotalQtySUnit;
                grnMaster.TotalQtySide = GRNM.TotalQtySide;
                grnMaster.TotalAmount = GRNM.TotalAmount;
                grnMaster.StoreID = GRNM.StoreID;
                grnMaster.POManual = 1; // 1 for PO;
                grnMaster.Verify = GRNM.Verify;
                grnMaster.EntryDate = DateTime.Now.Date;
                grnMaster.GRNApprovalDate = DateTime.Now.Date;
                grnMaster.UserID = HttpContext.Session.GetInt32("userid").Value;

                grnMaster.FreightAmount = GRNM.FreightAmount;
                grnMaster.OtherAmoumt = GRNM.OtherAmoumt;
                grnMaster.GrandTotal = GRNM.TotalAmtAfterTax;
                grnMaster.ReferenceNumber = GRNM.ReferenceNumber;
                grnMaster.BranchId = GRNM.BranchId;
                grnMaster.BillDate = GRNM.BillDate;
                grnMaster.ChallanDate = GRNM.ChallanDate;
                grnMaster.ShopDetails = "-";

                grnMaster.TotalCGSTAmt = GRNM.TotalCGSTAmt;
                grnMaster.TotalSGSTAmt = GRNM.TotalSGSTAmt;
                grnMaster.TotalIGSTAmt = GRNM.TotalIGSTAmt;
                grnMaster.TotalTaxAmt = GRNM.TotalTaxAmt;
                grnMaster.TotalAmtAfterTax = GRNM.TotalAmtAfterTax;
                grnMaster.SourceBranchId = GRNM.SourceBranchId;
                grnMaster.CID = GRNM.SupplierCurrencyId;
                grnMaster.CurrencyName = GRNM.SupplierCurrency;
                grnMaster.RSConversion = GRNM.RSConversion;
                grnMaster.CancelStatus = GRNM.CancelStatus;

                grnMaster.FreightTaxPer = GRNM.FreightTaxPer;
                grnMaster.AfterTaxFreightAmt = GRNM.AfterTaxFreightAmt;
                grnMaster.RoundOff = GRNM.RoundOff;
                grnMaster.NetAmount = GRNM.NetAmount;
                GRNChild _grnchild;
                List<GRNChild> icollection = new List<GRNChild>();
                //long GRNChildID = _igrn.GetNewGRNChildID().Result;
                int sno = 1;
                for (int i = 0; i < GRNM.GRNChildModel.Count; i++)
                {
                    if (GRNM.GRNChildModel[i].GRNQty <= 0) { continue; }
                    _grnchild = new GRNChild();
                    _grnchild.GRNChildID = GRNM.GRNChildModel[i].GRNChildID;
                    _grnchild.GRNID = grnMaster.GRNID;
                    _grnchild.POChildID = GRNM.GRNChildModel[i].POChildID;
                    _grnchild.RItem_Id = GRNM.GRNChildModel[i].RItem_Id;
                    _grnchild.GRNQty = GRNM.GRNChildModel[i].GRNQty;
                    _grnchild.LotNo = GRNM.GRNChildModel[i].LotNo;
                    _grnchild.SNo = sno;
                    _grnchild.GRNQtySuppUnit = GRNM.GRNChildModel[i].GRNQtySuppUnit;
                    _grnchild.GRNQtySide = GRNM.GRNChildModel[i].GRNQtySide;
                    _grnchild.Rate = GRNM.GRNChildModel[i].Rate;
                    _grnchild.Amount = GRNM.GRNChildModel[i].Amount;

                    _grnchild.FUnitRate = GRNM.GRNChildModel[i].FUnitRate;
                    _grnchild.HSNCode = GRNM.GRNChildModel[i].HSNCode;
                    _grnchild.TaxId = GRNM.GRNChildModel[i].TaxId;

                    _grnchild.CGSTPer = GRNM.GRNChildModel[i].CGSTPer;
                    _grnchild.CGSTAmt = GRNM.GRNChildModel[i].CGSTAmt;

                    _grnchild.SGSTPer = GRNM.GRNChildModel[i].SGSTPer;
                    _grnchild.SGSTAmt = GRNM.GRNChildModel[i].SGSTAmt;

                    _grnchild.IGSTPer = GRNM.GRNChildModel[i].IGSTPer;
                    _grnchild.IGSTAmt = GRNM.GRNChildModel[i].IGSTAmt;

                    _grnchild.AmtAfterTax = GRNM.GRNChildModel[i].AmtAfterTax;

                    _grnchild.PO_JobWork = GRNM.GRNChildModel[i].PO_JobWork;
                    _grnchild.PO_JW_Number = GRNM.GRNChildModel[i].PO_JW_Number;
                    _grnchild.SupplierID = GRNM.GRNChildModel[i].SupplierID;

                    lock (icollection)
                    {
                        icollection.Add(_grnchild);
                    }
                    sno++;
                }
                grnMaster.GRNChild = icollection;

                List<GRNJWRMComsumption> _lstGRNJWRMComsumption = new List<GRNJWRMComsumption>();
                GRNJWRMComsumption _oGRNJWRMComsumption;
                if (GRNM.GRNJWRMComsumptionModel != null)
                {
                    foreach (GRNJWRMComsumptionModel child in GRNM.GRNJWRMComsumptionModel)
                    {
                        _oGRNJWRMComsumption = new GRNJWRMComsumption();
                        _oGRNJWRMComsumption.GRNID = grnMaster.GRNID;
                        _oGRNJWRMComsumption.IssueRMChangeChildID = child.IssueRMChangeChildID;
                        _oGRNJWRMComsumption.RItem_Id = child.RItem_Id;
                        _oGRNJWRMComsumption.ConsumeQtyFUnit = child.ConsumeQtyFUnit;
                        _oGRNJWRMComsumption.ConsumeQtySUnit = child.ConsumeQtySUnit;
                        lock (_lstGRNJWRMComsumption)
                        {
                            _lstGRNJWRMComsumption.Add(_oGRNJWRMComsumption);
                        }
                    }
                }
                grnMaster.GRNJWRMComsumption = _lstGRNJWRMComsumption;
                APIPostResponse aPIPostResponse = new APIPostResponse();
                if (GRNM.EditMode == 1)
                {
                    aPIPostResponse = _igrn.Put(grnMaster).Result;
                }
                else
                {
                    aPIPostResponse = _igrn.Post(grnMaster).Result;
                }

                // status = true;
                //return Json(new { status = status });
                return Json(aPIPostResponse);
            }
            catch (Exception ex)
            {
                return Json("SaveGRN " + ex.Message);
            }
        }

        public ActionResult CreateGRN_Partial(long[] poids)
        {
            try
            {
                List<ViewPOForGRN> _vpochild = new List<ViewPOForGRN>();
                _vpochild = _igrn.GetMultiPOChildRecord(poids).Result;
                int count = _vpochild.Select(x => x.CID).Distinct().Count();
                if (count > 1) { return Json("This PO has another Currency"); }
                List<GRNModel> _ListgrnModel = new List<GRNModel>();
                GRNModel _grnmodel;

                int IsBatchOfRM = _igrn.GetIsBatchOfRM().Result;

                for (int i = 0; i < _vpochild.Count; i++)
                {
                    _grnmodel = new GRNModel();
                    _grnmodel.RawMaterial = _vpochild[i].CategoryName + " > " + _vpochild[i].SubCategoryName + " > " + _vpochild[i].Full_Name;
                    _grnmodel.RMName = _vpochild[i].Full_Name;
                    _grnmodel.RMCode = _vpochild[i].RMCode;
                    _grnmodel.SuppCode = _vpochild[i].SuppCode;
                    _grnmodel.POQtyWithUnit = string.Format("{0:0.000}", _vpochild[i].Qty) + " " + _vpochild[i].SuppUnit;
                    _grnmodel.ReceivedGRNQty = _vpochild[i].ReceivedGRNQty;
                    _grnmodel.ReceivedGRNQtyWithUnit = string.Format("{0:0.000}", _vpochild[i].ReceivedGRNQty) + " " + _vpochild[i].SuppUnit;
                    _grnmodel.GRNQty = 0;
                    _grnmodel.GRNQtySuppUnit = 0;
                    _grnmodel.GRNQtySide = 1;
                    _grnmodel.CostUnit = _vpochild[i].CostUnit;
                    _grnmodel.Balance = _vpochild[i].Balance;
                    _grnmodel.BalanceWithUnit = string.Format("{0:0.000}", _vpochild[i].Balance) + " " + _vpochild[i].SuppUnit;
                    _grnmodel.Rate = _vpochild[i].Rate;
                    _grnmodel.Amount = 0.00;
                    _grnmodel.POChildID = _vpochild[i].POChildID;
                    _grnmodel.RItem_Id = _vpochild[i].RItem_Id;
                    _grnmodel.PONO = _vpochild[i].PONO;
                    _grnmodel.PORate = _vpochild[i].Rate;
                    _grnmodel.RDesc = _vpochild[i].RDesc;
                    string batch = "";
                    if (IsBatchOfRM == 1)
                    {
                        //batch = DateTime.Now.Date.ToString("dd") + DateTime.Now.Date.ToString("MM") + DateTime.Now.Date.ToString("yy");
                        batch = DateTime.Now.Date.Day.ToString("d2") + DateTime.Now.Date.Month.ToString("d2") + DateTime.Now.Date.ToString("yy");
                    }
                    else
                    {
                        batch = "NA";
                    }
                    _grnmodel.LotNo = batch;
                    _grnmodel.BranchId = _vpochild[i].BranchId;
                    _grnmodel.IsBatchOfRM = IsBatchOfRM;
                    _grnmodel.ConversionFactor = _vpochild[i].ConversionFactor;
                    _grnmodel.CostUnit = _vpochild[i].CostUnit;

                    _grnmodel.SuppUnit = _vpochild[i].SuppUnit;
                    _grnmodel.HSNCode = _vpochild[i].HSNCode;
                    _grnmodel.TaxId = _vpochild[i].TaxId;
                    _grnmodel.TaxFullName = _vpochild[i].TaxFullName;
                    _grnmodel.TaxPer = _vpochild[i].TaxPer;
                    _grnmodel.CGSTPer = _vpochild[i].CGSTPer;
                    _grnmodel.CGSTAmt = 0;
                    _grnmodel.SGSTAmt = 0;
                    _grnmodel.SGSTPer = _vpochild[i].SGSTPer;
                    _grnmodel.CGSTAmt = 0;
                    _grnmodel.IGSTAmt = 0;
                    _grnmodel.IGSTPer = _vpochild[i].IGSTPer;
                    _grnmodel.CGSTAmt = 0;
                    _grnmodel.GRNChildID = 0;
                    _grnmodel.RSConversion = 0.00;
                    _grnmodel.SupplierCurrency = _vpochild.FirstOrDefault().CurrencyName;
                    _grnmodel.SupplierCurrencyId = _vpochild.FirstOrDefault().CID;
                    if (_vpochild[i].CostUnit == _vpochild[i].SuppUnit)
                        _grnmodel.ConversionFactor = 1;
                    lock (_ListgrnModel)
                    {
                        _ListgrnModel.Add(_grnmodel);
                    }
                }
                return View("_CreateGRN_MultiPO", _ListgrnModel);
                //return View("_CreateGRN", _ListgrnModel);
            }
            catch (Exception ex)
            {
                return Json("CreateGRN_Partial " + ex.Message);
            }
        }

        public ActionResult EditGRN(long id)
        {
            try
            {
                List<ViewGRN> _lstViewGRN = _igrn.GetGRNPrint(id).Result;
                _oGRNModel = new GRNModel();

                _oGRNModel.SupplierList = Helper.ConvertObjectToSelectList(_igrn.GetSupplierList().Result);
                _oGRNModel.EditMode = 1;
               
                List<GRNChildModel> _lstGRNChildModel = new List<GRNChildModel>();
                GRNChildModel _oGRNChildModel;

                int IsBatchOfRM = _igrn.GetIsBatchOfRM().Result;

                GRNSearch _oGRNSearch;
                if (_lstViewGRN != null)
                {
                    _oGRNSearch = new GRNSearch();
                    _oGRNSearch.SupplierID = _lstViewGRN.FirstOrDefault().SupplierID;
                    _oGRNSearch.GRNDateTo = _lstViewGRN.FirstOrDefault().GRNDate;
                    _oGRNModel.PONoList = Helper.ConvertObjectToSelectList(_igrn.GetPONoListAgainstDate(_oGRNSearch).Result);
                    _oGRNModel.BranchList = Helper.ConvertObjectToSelectList(_igrn.GetListBranch().Result);
                    _oGRNModel.TaxList = Helper.ConvertObjectToSelectList(_igrn.GetTaxList().Result);
                    _oGRNModel.GRNID = _lstViewGRN.FirstOrDefault().GRNID;
                    _oGRNModel.GRNNO = _lstViewGRN.FirstOrDefault().GRNNO;
                    _oGRNModel.GRNDate = _lstViewGRN.FirstOrDefault().GRNDate;
                    _oGRNModel.SessionYear = _lstViewGRN.FirstOrDefault().SessionYear;
                    _oGRNModel.GRNSerial = _lstViewGRN.FirstOrDefault().GRNSerial;
                    _oGRNModel.SupplierID = _lstViewGRN.FirstOrDefault().SupplierID;


                    _oGRNModel.BillDate = _lstViewGRN.FirstOrDefault().BillDate;
                    _oGRNModel.BillNo = _lstViewGRN.FirstOrDefault().BillNo;
                    _oGRNModel.ChallanDate = _lstViewGRN.FirstOrDefault().ChallanDate;
                    _oGRNModel.ChallanNo = _lstViewGRN.FirstOrDefault().ChallanNo;
                    _oGRNModel.ReferenceNumber = _lstViewGRN.FirstOrDefault().ReferenceNumber;

                    _oGRNModel.VehicleNo = _lstViewGRN.FirstOrDefault().VehicleNo;
                    _oGRNModel.DriverName = _lstViewGRN.FirstOrDefault().DriverName;
                    _oGRNModel.Remark = _lstViewGRN.FirstOrDefault().Remark;

                    _oGRNModel.TotalIGSTAmt = _lstViewGRN.FirstOrDefault().TotalCGSTAmt;
                    _oGRNModel.TotalSGSTAmt = _lstViewGRN.FirstOrDefault().TotalSGSTAmt;
                    _oGRNModel.TotalCGSTAmt = _lstViewGRN.FirstOrDefault().TotalCGSTAmt;
                    _oGRNModel.TotalTaxAmt = _lstViewGRN.FirstOrDefault().TotalTaxAmt;
                    _oGRNModel.TotalAmtAfterTax = _lstViewGRN.FirstOrDefault().TotalAmtAfterTax;

                    _oGRNModel.TotalQty = _lstViewGRN.FirstOrDefault().TotalQty;
                    _oGRNModel.TotalQtySide = _lstViewGRN.FirstOrDefault().TotalQtySide;
                    _oGRNModel.TotalQtySUnit = _lstViewGRN.FirstOrDefault().TotalQtySUnit;
                    _oGRNModel.TotalAmount = _lstViewGRN.FirstOrDefault().TotalAmount;
                    _oGRNModel.TotalAmtAfterTax = _lstViewGRN.FirstOrDefault().TotalAmtAfterTax;
                    _oGRNModel.PO_JobWork = _lstViewGRN.FirstOrDefault().PO_JobWork;
                    _oGRNModel.BranchId = _lstViewGRN.FirstOrDefault().BranchId;
                    _oGRNModel.SupplierCurrency = _lstViewGRN.FirstOrDefault().CurrencyName;
                    _oGRNModel.SupplierCurrencyId = _lstViewGRN.FirstOrDefault().CID;
                    _oGRNModel.RSConversion = _lstViewGRN.FirstOrDefault().RSConversion;
                    _oGRNModel.SupplierID = _lstViewGRN.FirstOrDefault().SupplierID;
                    _oGRNModel.CancelStatus = _lstViewGRN.FirstOrDefault().CancelStatus;
                    _oGRNModel.Verify = _lstViewGRN.FirstOrDefault().Verify;
                    _oGRNModel.FreightAmount = _lstViewGRN.FirstOrDefault().FreightAmount;
                    _oGRNModel.OtherAmoumt = _lstViewGRN.FirstOrDefault().OtherAmoumt;
                    _oGRNModel.TaxId = Convert.ToInt32(_lstViewGRN.FirstOrDefault().FreightTaxPer);
                    _oGRNModel.AfterTaxFreightAmt = _lstViewGRN.FirstOrDefault().AfterTaxFreightAmt;

                    foreach (ViewGRN _ochild in _lstViewGRN)
                    {
                        _oGRNChildModel = new GRNChildModel();
                        lock (_lstGRNChildModel)
                        {
                            _oGRNChildModel.GRNChildID = _ochild.GRNChildID;
                            _oGRNChildModel.PONO = _ochild.PONO;
                            _oGRNChildModel.POChildID = _ochild.POChildID;
                            _oGRNChildModel.RItem_Id = _ochild.RItem_Id;

                            _oGRNChildModel.RMName = _ochild.Full_Name;

                            _oGRNChildModel.POQty = _ochild.POQty;
                            _oGRNChildModel.POQtyWithUnit = _ochild.POQty.ToString() + " " + _ochild.Unit;

                            //_oGRNChildModel.ReceivedGRNQty = _ochild.ReceivedGRNQty;
                            _oGRNChildModel.ReceivedGRNQty = _ochild.ReceivedGRNQty - _ochild.GRNQtySuppUnit;
                            _oGRNChildModel.ReceivedGRNQtyWithUnit = _oGRNChildModel.ReceivedGRNQty.ToString() + " " + _ochild.Unit;

                            _oGRNChildModel.Balance = _ochild.POQty - _ochild.ReceivedGRNQty + _ochild.GRNQtySuppUnit;
                            _oGRNChildModel.BalanceWithUnit = _oGRNChildModel.Balance + " " + _ochild.Unit;

                            _oGRNChildModel.CostUnit = _ochild.CostUnit;
                            _oGRNChildModel.SuppUnit = _ochild.Unit;

                            _oGRNChildModel.ConversionFactor = _ochild.ConversionFactor;
                            _oGRNChildModel.GRNQty = _ochild.GRNQty;
                            _oGRNChildModel.GRNQtySuppUnit = _ochild.GRNQtySuppUnit;
                            _oGRNChildModel.GRNQtySide = _ochild.GRNQtySide;

                            _oGRNChildModel.IsBatchOfRM = IsBatchOfRM;
                            _oGRNChildModel.LotNo = _ochild.LotNo;

                            _oGRNChildModel.Rate = _ochild.Rate;
                            _oGRNChildModel.FUnitRate = _ochild.FUnitRate;
                            _oGRNChildModel.Amount = _ochild.Amount;

                            _oGRNChildModel.HSNCode = _ochild.HSNCode;
                            _oGRNChildModel.TaxId = _ochild.TaxId;
                            _oGRNChildModel.TaxPer = _ochild.TaxPer;
                            _oGRNChildModel.TaxFullName = _ochild.TaxFullName;
                            _oGRNChildModel.CGSTPer = _ochild.CGSTPer;
                            _oGRNChildModel.CGSTAmt = _ochild.CGSTAmt;
                            _oGRNChildModel.SGSTPer = _ochild.SGSTPer;
                            _oGRNChildModel.SGSTAmt = _ochild.SGSTAmt;
                            _oGRNChildModel.IGSTPer = _ochild.IGSTPer;
                            _oGRNChildModel.IGSTAmt = _ochild.IGSTAmt;
                            _oGRNChildModel.AmtAfterTax = _ochild.AmtAfterTax;
                            _oGRNChildModel.PORate = _ochild.PORate;
                            _lstGRNChildModel.Add(_oGRNChildModel);
                        }
                    }
                    _oGRNModel.GRNChildModel = _lstGRNChildModel;
                }
                else
                {
                    return Json("EditGRN , Something went wrong.");
                }
                return View("CreateGRN", _oGRNModel);
            }
            catch (Exception ex)
            {
                return Json("EditGRN " + ex.Message);
            }
        }

        public JsonResult GetPONoList(long suppid, DateTime grndate)
        {
            try
            {
                return Json(_igrn.GetPONoList(suppid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetPONoList " + ex.Message);
            }
        }

        public JsonResult GetPONoListAgainstDate(long suppid, DateTime grndate, long branchid)
        {
            try
            {
                GRNSearch search = new GRNSearch();
                search.SupplierID = suppid;
                search.GRNDateTo = grndate;
                search.BranchID = branchid;
                return Json(_igrn.GetPONoListAgainstDate(search).Result);
            }
            catch (Exception ex)
            {
                return Json("GetPONoList " + ex.Message);
            }
        }

        public JsonResult GetJWNoList(long suppid)
        {
            try
            {
                return Json(_igrn.GetJWNoList(suppid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetJWNoList " + ex.Message);
            }
        }

        public JsonResult GetJWNoListAgainstDate(long suppid, DateTime grndate, long branchid)
        {
            try
            {
                GRNSearch search = new GRNSearch();
                search.SupplierID = suppid;
                search.GRNDateTo = grndate;
                search.BranchID = branchid;
                return Json(_igrn.GetJWNoListAgainstDate(search).Result);
            }
            catch (Exception ex)
            {
                return Json("GetJWNoListAgainstDate " + ex.Message);
            }
        }

        public JsonResult GetPoChildRecord(long poid)
        {
            try
            {
                return Json(_igrn.GetPoChildRecord(poid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetPoChildRecord " + ex.Message);
            }
        }

        public JsonResult PutGRNStatus(long grnid)
        {
            try
            {
                return Json(_igrn.PutGRNStatus(grnid).Result);
            }
            catch (Exception ex)
            {
                return Json("PutGRNStatus " + ex.Message);
            }
        }

        public ActionResult GRNPrint(int id)
        {
            try
            {
                IEnumerable<ViewGRN> data = _igrn.GetGRNPrint(id).Result;
                DataTable table = new DataTable();
                table.TableName = "ViewGRN";
                using (var reader = ObjectReader.Create(data))
                {
                    table.Load(reader);
                }
                table.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewGRN.xml"), XmlWriteMode.WriteSchema);

                ReportClass rptH = new ReportClass();
                rptH.FileName = Path.Combine(_env.WebRootPath, "crystal/rpt/GRNRPT.rpt");

                rptH.Load();
                rptH.SetDataSource(table);
                Stream stream = rptH.ExportToStream(ExportFormatType.PortableDocFormat);
                return File(stream, "application/pdf");
            }
            catch (Exception ex)
            {
                return Json("GRNPrint " + ex.Message);
            }
        }


        public JsonResult GetRMList(long supplierid)
        {
            try
            {
                return Json(_igrn.GetRMList(supplierid).Result);
            }
            catch (Exception ex)
            {
                return Json("RM List" + ex.Message);
            }
        }

        public JsonResult GetRMDetails(int ritemid)
        {
            try
            {
                return Json(_igrn.GetRMDetails(ritemid).Result);
            }
            catch (Exception ex)
            {
                return Json("RM Details" + ex.Message);
            }
        }
        [HttpGet]
        public ActionResult Upload(long id)
        {
            try
            {
                List<ViewGRNFile> _list = new List<ViewGRNFile>();
                _list = _igrn.GetGRNFileRecord(id).Result;
                GRNMaster _GRNM = new GRNMaster();
                _GRNM = _igrn.Get(id).Result;
                GRNFileModel _grnfilemodel;
                List<GRNFileModel> _listmodel = new List<GRNFileModel>();
                for (int i = 0; i < _list.Count; i++)
                {
                    _grnfilemodel = new GRNFileModel();
                    _grnfilemodel.GRNFileId = _list[i].GRNFileId;
                    _grnfilemodel.GRNId = _list[i].GRNId;
                    _grnfilemodel.FileLocation = _list[i].FileLocation;
                    _grnfilemodel.FileName = _list[i].FileName;
                    _grnfilemodel.UploadDate = _list[i].UploadDate;
                    _grnfilemodel.IsPhoto = _list[i].IsPhoto;
                    _grnfilemodel.DocumentTypeName = _list[i].DocumentTypeName;
                    _listmodel.Add(_grnfilemodel);
                }

                GRNModel _grnmodel = new GRNModel();
                _grnmodel.GRNNO = _GRNM.GRNNO;
                _grnmodel.GRNDate = _GRNM.GRNDate;
                _grnmodel.GRNID = id;
                _grnmodel.GRNFileModel = _listmodel;
                _grnmodel.FileUploadMessage = null;
                _grnmodel.DocumentTypeList = Helper.ConvertObjectToSelectList(_igrn.GRNDocumentTypeList(id).Result);
                return PartialView("UploadGRNFiles", _grnmodel);
            }
            catch (Exception ex)
            {
                return Json("upload document " + ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Upload(GRNModel _grnmodel, IFormFile file)
        {
            try
            {
                GRNFile _grnfile = new GRNFile();
                _grnfile.GRNFileId = _igrn.GetNewGRNFileId().Result;

                string filename = file.FileName;
                var Directory = Path.Combine(_env.WebRootPath, "uploads/grnfiles/" + _grnmodel.GRNID);

                if (!System.IO.Directory.Exists(Directory))
                {
                    System.IO.Directory.CreateDirectory(Directory);
                }

                var FileLocation = Path.Combine("uploads/grnfiles/" + _grnmodel.GRNID, filename);
                var UploadPath = Path.Combine(Directory, filename);
                using (var fileStream = new FileStream(UploadPath, FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }

                _grnfile.GRNId = _grnmodel.GRNID;
                _grnfile.FileLocation = FileLocation;
                _grnfile.FileName = filename;
                _grnfile.UploadDate = DateTime.Now.Date;
                _grnfile.IsPhoto = 1;
                _grnfile.UserId = HttpContext.Session.GetInt32("userid").Value;
                _grnfile.SessionYear = Helper.Create_Session();
                _grnfile.DocumentTypeId = _grnmodel.DocumentTypeId;
                string result = _igrn.PostGRNFile(_grnfile).Result;
                return RedirectToAction("Upload", "GRN", new RouteValueDictionary(new { Id = _grnmodel.GRNID }));
            }
            catch (Exception ex)
            {
                return Json("file attach " + ex.Message);
            }
        }


        public ActionResult DeleteGRNFile(long id)
        {
            try
            {
                string filelocation = _igrn.GRNFileLocation(id).Result;
                var status = _igrn.DeleteGRNFile(id).Result;
                if (status == 1)
                {
                    var path = Path.Combine(_env.WebRootPath, filelocation);
                    System.IO.File.Delete(path);
                }
                return Json(status);
            }
            catch (Exception ex)
            {
                return Json("DeleteGRNFile " + ex.Message);
            }
        }

        public JsonResult CheckBillChallan([FromBody] GRNSearch GS)
        {
            try
            {
                GS.Session_Year = Helper.Create_Session();
                List<GRNMaster> _listGRNMaster = _igrn.CheckBillChallan(GS).Result;
                string grnno = "";
                if (_listGRNMaster.Count > 0)
                    grnno = _listGRNMaster[0].GRNNO;
                else
                    grnno = "-";
                return Json(grnno);
            }
            catch (Exception ex)
            {
                return Json("GRNList_Partial " + ex.Message);
            }
        }

        [HttpGet]
        public ActionResult CreateJWGRN()
        {
            try
            {
                _oGRNModel = new GRNModel();
                _oGRNModel.SupplierList = Helper.ConvertObjectToSelectList(_igrn.GetSupplierList().Result);
                _oGRNModel.JWNoList = Helper.FillDropDownList_Empty();
                _oGRNModel.GRNDate = DateTime.Now.Date;
                _oGRNModel.BillDate = DateTime.Now.Date;
                _oGRNModel.ChallanDate = DateTime.Now.Date;
                _oGRNModel.CurrentDate = DateTime.Now.Date.AddDays(1);
                _oGRNModel.GRNNO = _igrn.GetNewGRNNO().Result;
                _oGRNModel.EditMode = 0;
                _oGRNModel.BranchList = Helper.ConvertObjectToSelectList(_igrn.GetListBranch().Result);
                return View(_oGRNModel);
            }
            catch (Exception ex)
            {
                return Json("CreateJWGRN " + ex.Message);
            }
        }

        public ActionResult CreateJWGRN_Partial(long[] issuermchangeid)
        {
            try
            {
                List<ViewJWForGRN> _vpochild = new List<ViewJWForGRN>();
                _vpochild = _igrn.GetMultiJWChildRecord(issuermchangeid).Result;

                List<ViewIssueRMForChange> _lstViewIssueRMForChange = new List<ViewIssueRMForChange>();
                _lstViewIssueRMForChange = _igrn.GetMultiJWIssueRMList(issuermchangeid).Result;
                //ERP.Web.Areas.IssueRMForChange.Models.IssueRMForChangeChildModel 

                List<GRNModel> _ListgrnModel = new List<GRNModel>();
                GRNModel _grnmodel;

                int IsBatchOfRM = _igrn.GetIsBatchOfRM().Result;

                for (int i = 0; i < _vpochild.Count; i++)
                {
                    _grnmodel = new GRNModel();
                    _grnmodel.RawMaterial = _vpochild[i].CategoryName + " > " + _vpochild[i].SubCategoryName + " > " + _vpochild[i].Full_Name;
                    _grnmodel.RMName = _vpochild[i].Full_Name;
                    _grnmodel.POQtyWithUnit = string.Format("{0:0.000}", _vpochild[i].JWQty) + " " + _vpochild[i].USName;
                    _grnmodel.ReceivedGRNQty = _vpochild[i].ReceivedGRNQty;
                    _grnmodel.ReceivedGRNQtyWithUnit = string.Format("{0:0.000}", _vpochild[i].ReceivedGRNQty) + " " + _vpochild[i].USName;
                    _grnmodel.GRNQty = 0;
                    _grnmodel.GRNQtySuppUnit = 0;
                    _grnmodel.GRNQtySide = 0;
                    _grnmodel.CostUnit = _vpochild[i].USName;
                    _grnmodel.Balance = _vpochild[i].Balance;
                    _grnmodel.BalanceWithUnit = string.Format("{0:0.000}", _vpochild[i].Balance) + " " + _vpochild[i].USName;
                    _grnmodel.Rate = _vpochild[i].Rate;
                    _grnmodel.Amount = 0.00;
                    _grnmodel.POChildID = _vpochild[i].IssueRMChangeItemID;
                    _grnmodel.RItem_Id = _vpochild[i].RItem_Id;
                    _grnmodel.PONO = _vpochild[i].IssueRMChangeNo;
                    string batch = "";
                    if (IsBatchOfRM == 1)
                    {
                        //batch = DateTime.Now.Date.ToString("dd") + DateTime.Now.Date.ToString("MM") + DateTime.Now.Date.ToString("yy");
                        batch = DateTime.Now.Date.Day.ToString("d2") + DateTime.Now.Date.Month.ToString("d2") + DateTime.Now.Date.ToString("yy");
                    }
                    else
                    {
                        batch = "NA";
                    }
                    _grnmodel.CostUnit = _vpochild[i].USName;

                    _grnmodel.SuppUnit = _vpochild[i].USName;
                    _grnmodel.TaxFullName = "";
                    lock (_ListgrnModel)
                    {
                        _ListgrnModel.Add(_grnmodel);
                    }
                }
                return View("_CreateJWGRN_mult", _ListgrnModel);
                //return View("_CreateGRN", _ListgrnModel);
            }
            catch (Exception ex)
            {
                return Json("CreateJWGRN_Partial " + ex.Message);
            }
        }

        public ActionResult JWIssueRMList_Partial(long[] issuermchangeid)
        {
            try
            {
                List<ViewIssueRMForChange> _lstViewIssueRMForChange = new List<ViewIssueRMForChange>();
                _lstViewIssueRMForChange = _igrn.GetMultiJWIssueRMList(issuermchangeid).Result;

                List<JWIssueRMModel> _lstJWIssueRMModel = new List<JWIssueRMModel>();
                JWIssueRMModel _JWIssueRMModel;

                foreach (ViewIssueRMForChange child in _lstViewIssueRMForChange)
                {
                    _JWIssueRMModel = new JWIssueRMModel();
                    _JWIssueRMModel.IssueRMChangeChildID = child.IssueRMChangeChildID;
                    _JWIssueRMModel.IssueRMChangeID = child.IssueRMChangeID;
                    _JWIssueRMModel.RItem_Id = child.RItem_Id;
                    _JWIssueRMModel.Code = child.Code;
                    _JWIssueRMModel.Name = child.Name;

                    _JWIssueRMModel.IssueQty = child.IssueQty;
                    _JWIssueRMModel.IssueQtyWithUnit = child.IssueQty.ToString() + " " + child.USName;

                    _JWIssueRMModel.SQty = child.SQty;
                    _JWIssueRMModel.SUnit = child.SUnit;
                    _JWIssueRMModel.SQtyWithUnit = child.SQty + " " + child.SUnit;

                    _JWIssueRMModel.ConsumeWithUnitF = child.ConsumeQtyF.ToString() + " " + child.USName;
                    _JWIssueRMModel.ConsumeWithUnitS = child.ConsumeQtyS.ToString() + " " + child.SUnit;

                    _JWIssueRMModel.BalanceWithUnitF = (child.IssueQty - child.ConsumeQtyF).ToString("0.000") + " " + child.USName;
                    _JWIssueRMModel.BalanceWithUnitS = (child.SQty - child.ConsumeQtyS).ToString("0.000") + " " + child.SUnit;

                    _JWIssueRMModel.BalanceQtyF = child.IssueQty - child.ConsumeQtyF;
                    _JWIssueRMModel.BalanceQtyS = child.SQty - child.ConsumeQtyS;

                    _JWIssueRMModel.ConsumeQtyF = _JWIssueRMModel.BalanceQtyF;
                    _JWIssueRMModel.ConsumeQtyS = _JWIssueRMModel.BalanceQtyS;

                    _JWIssueRMModel.USName = child.USName;
                    _JWIssueRMModel.IssueRMChangeNo = child.IssueRMChangeNo;
                    lock (_lstJWIssueRMModel)
                    {
                        _lstJWIssueRMModel.Add(_JWIssueRMModel);
                    }
                }
                return View("_MultiJWIssueRMList", _lstJWIssueRMModel);
            }
            catch (Exception ex)
            {
                return Json("JWIssueRMList_Partial " + ex.Message);
            }
        }
        #region MannualGRN

        [HttpGet]
        public ActionResult CreateGRNManual()
        {
            try
            {
                _oGRNModel = new GRNModel();
                _oGRNModel.SupplierList = Helper.ConvertObjectToSelectList(_igrn.GetSupplierList().Result);
                _oGRNModel.BranchList = Helper.ConvertObjectToSelectList(_igrn.GetListBranch().Result);
                _oGRNModel.TaxList = Helper.ConvertObjectToSelectList(_igrn.GetTaxList().Result);
                _oGRNModel.RMCategoryList = Helper.FillDropDownList_Empty();
                _oGRNModel.RMSubCategoryList = Helper.FillDropDownList_Empty();
                _oGRNModel.RMList = Helper.FillDropDownList_Empty();
                _oGRNModel.GRNDate = DateTime.Now.Date;
                _oGRNModel.ChallanDate = DateTime.Now.Date;
                _oGRNModel.BillDate = DateTime.Now.Date;
                _oGRNModel.CurrentDate = DateTime.Now.Date.AddDays(1);

                //_oGRNModel.GRNNO = _igrn.GetNewGRNNO().Result;
                GRNMaster _oGRNMaster = new GRNMaster();
                _oGRNMaster.GRNDate = DateTime.Now.Date;
                _oGRNMaster = _igrn.GetGRNNo_Session(_oGRNMaster).Result;
                _oGRNModel.GRNNO = _oGRNMaster.GRNNO;

                int IsBatchOfRM = _igrn.GetIsBatchOfRM().Result;
                string batch = "";
                if (IsBatchOfRM == 1)
                {
                    batch = DateTime.Now.Date.Day.ToString("d2") + DateTime.Now.Date.Month.ToString("d2") + DateTime.Now.Date.ToString("yy");
                }
                else
                {
                    batch = "NA";
                }
                _oGRNModel.LotNo = batch;

                _oGRNModel.EditMode = 0;
                _oGRNModel.TaxId = 5;
                return View(_oGRNModel);
            }
            catch (Exception ex)
            {
                return Json("CreateGRN Manual" + ex.Message);
            }
        }

        public JsonResult SaveGRNManual([FromBody] GRNModel GRNM)
        {
            try
            {
                GRNMaster grnMaster = new GRNMaster();
                if (GRNM.EditMode == 1)
                {
                    //grnMaster.GRNID = GRNM.GRNID;
                    //grnMaster.GRNNO = GRNM.GRNNO;
                    //grnMaster.GRNSerial = GRNM.GRNSerial;

                    grnMaster.GRNID = GRNM.GRNID;
                    grnMaster.GRNNO = GRNM.GRNNO;
                    grnMaster.GRNSerial = GRNM.GRNSerial;
                    grnMaster.SessionYear = GRNM.SessionYear;
                }
                else
                {
                    grnMaster.GRNDate = GRNM.GRNDate;
                    grnMaster.GRNID = 0;
                    grnMaster.GRNNO = "-";
                    grnMaster.GRNSerial = 0;
                    grnMaster.SessionYear = "-";
                }

                grnMaster.SupplierID = GRNM.SupplierID;
                grnMaster.POID = 0;
                grnMaster.GRNDate = GRNM.GRNDate;
                grnMaster.BillNo = GRNM.BillNo;
                grnMaster.ChallanNo = GRNM.ChallanNo;
                grnMaster.ChallanDate = GRNM.ChallanDate;
                grnMaster.BillDate = GRNM.BillDate;

                grnMaster.VehicleNo = GRNM.VehicleNo;
                grnMaster.DriverName = GRNM.DriverName;
                grnMaster.Remark = GRNM.Remark;
                grnMaster.TotalQty = GRNM.TotalQty;
                grnMaster.TotalQtySUnit = GRNM.TotalQtySUnit;
                grnMaster.TotalQtySide = GRNM.TotalQtySide;
                grnMaster.TotalAmount = GRNM.TotalAmount;

                grnMaster.TotalCGSTAmt = GRNM.TotalCGSTAmt;
                grnMaster.TotalSGSTAmt = GRNM.TotalSGSTAmt;
                grnMaster.TotalIGSTAmt = GRNM.TotalIGSTAmt;
                grnMaster.TotalTaxAmt = GRNM.TotalTaxAmt;


                grnMaster.TotalAmtAfterTax = GRNM.TotalAmtAfterTax;
                grnMaster.StoreID = 0;
                grnMaster.POManual = 0; // 0 for mannual
                grnMaster.Verify = 0;
                grnMaster.EntryDate = DateTime.Now.Date;

                //grnMaster.SessionYear = Helper.Create_Session();
                grnMaster.UserID = HttpContext.Session.GetInt32("userid").Value;

                grnMaster.FreightAmount = GRNM.FreightAmount;
                grnMaster.OtherAmoumt = GRNM.OtherAmoumt;
                grnMaster.GrandTotal = GRNM.GrandTotal;
                grnMaster.ReferenceNumber = GRNM.ReferenceNumber;
                grnMaster.BranchId = GRNM.BranchId;
                grnMaster.ShopDetails = GRNM.ShopDetails;
                grnMaster.CID = GRNM.SupplierCurrencyId;
                grnMaster.CurrencyName = GRNM.SupplierCurrency;
                grnMaster.RSConversion = GRNM.RSConversion;
                grnMaster.FreightTaxPer = GRNM.FreightTaxPer;
                grnMaster.AfterTaxFreightAmt = GRNM.AfterTaxFreightAmt;
                // grnMaster.PO_JobWork = 0;
                grnMaster.PO_JobWork = GRNM.PO_JobWork;//1 for PO, 2 For JW, 3 FOR Mannual,4 For StocktransferGRN
                grnMaster.RoundOff = GRNM.RoundOff;
                grnMaster.NetAmount = GRNM.NetAmount;
                GRNChild _grnchild;
                List<GRNChild> icollection = new List<GRNChild>();

                int sno = 1;
                for (int i = 0; i < GRNM.GRNChildModel.Count; i++)
                {
                    if (GRNM.GRNChildModel[i].GRNQty <= 0) { continue; }
                    _grnchild = new GRNChild();

                    _grnchild.GRNChildID = 0;
                    _grnchild.GRNID = grnMaster.GRNID;
                    _grnchild.POChildID = 0;
                    _grnchild.RItem_Id = GRNM.GRNChildModel[i].RItem_Id;
                    _grnchild.GRNQty = GRNM.GRNChildModel[i].GRNQty;
                    _grnchild.LotNo = GRNM.GRNChildModel[i].LotNo;
                    _grnchild.SNo = sno;
                    _grnchild.GRNQtySuppUnit = GRNM.GRNChildModel[i].GRNQtySuppUnit;
                    _grnchild.GRNQtySide = GRNM.GRNChildModel[i].GRNQtySide;
                    _grnchild.Rate = GRNM.GRNChildModel[i].Rate;
                    _grnchild.Amount = GRNM.GRNChildModel[i].Amount;

                    _grnchild.FUnitRate = GRNM.GRNChildModel[i].FUnitRate;
                    _grnchild.HSNCode = GRNM.GRNChildModel[i].HSNCode;
                    _grnchild.TaxId = GRNM.GRNChildModel[i].TaxId;

                    _grnchild.CGSTPer = GRNM.GRNChildModel[i].CGSTPer;
                    _grnchild.CGSTAmt = GRNM.GRNChildModel[i].CGSTAmt;

                    _grnchild.SGSTPer = GRNM.GRNChildModel[i].SGSTPer;
                    _grnchild.SGSTAmt = GRNM.GRNChildModel[i].SGSTAmt;

                    _grnchild.IGSTPer = GRNM.GRNChildModel[i].IGSTPer;
                    _grnchild.IGSTAmt = GRNM.GRNChildModel[i].IGSTAmt;

                    _grnchild.AmtAfterTax = GRNM.GRNChildModel[i].AmtAfterTax;
                    _grnchild.PO_JobWork = GRNM.GRNChildModel[i].PO_JobWork;
                    _grnchild.PO_JW_Number = "-";
                    _grnchild.SupplierID = GRNM.SupplierID;

                    lock (icollection)
                    {
                        icollection.Add(_grnchild);
                    }
                    sno++;
                }
                grnMaster.GRNChild = icollection;
                List<GRNJWRMComsumption> _lstGRNJWRMComsumption = new List<GRNJWRMComsumption>();
                grnMaster.GRNJWRMComsumption = _lstGRNJWRMComsumption;
                APIPostResponse _oAPIPostResponse = new APIPostResponse();
                if (GRNM.EditMode == 1)
                {
                    _oAPIPostResponse = _igrn.Put(grnMaster).Result;
                }
                else
                {
                    _oAPIPostResponse = _igrn.Post(grnMaster).Result;
                }

                //status = true;
                return Json(_oAPIPostResponse);
            }
            catch (Exception ex)
            {
                return Json("Save GRN Manual" + ex.Message);
            }
        }

        public ActionResult EditGRNManual(int id)
        {
            try
            {
                GRNMaster grnMaster = new GRNMaster();
                grnMaster = _igrn.Get(id).Result;
                GRNModel GRNM = new GRNModel();
                GRNM.EditMode = 1;
                GRNM.SupplierList = Helper.ConvertObjectToSelectList(_igrn.GetSupplierList().Result);
                GRNM.BranchList = Helper.ConvertObjectToSelectList(_igrn.GetListBranch().Result);
                GRNM.RMList = Helper.ConvertObjectToSelectList(_igrn.GetRMList(grnMaster.SupplierID).Result);
                GRNM.TaxList = Helper.ConvertObjectToSelectList(_igrn.GetTaxList().Result);

                GRNM.CurrentDate = DateTime.Now.Date;

                GRNM.GRNID = grnMaster.GRNID;
                GRNM.GRNNO = grnMaster.GRNNO;
                GRNM.GRNDate = grnMaster.GRNDate;
                GRNM.BranchId = grnMaster.BranchId;
                GRNM.SupplierID = grnMaster.SupplierID;
                GRNM.BillNo = grnMaster.BillNo;
                GRNM.BillDate = grnMaster.BillDate;
                GRNM.ChallanNo = grnMaster.ChallanNo;
                GRNM.ChallanDate = grnMaster.ChallanDate;
                GRNM.GRNSerial = grnMaster.GRNSerial;
                GRNM.ReferenceNumber = grnMaster.ReferenceNumber;
                GRNM.VehicleNo = grnMaster.VehicleNo;
                GRNM.DriverName = grnMaster.DriverName;
                GRNM.GRNDate = grnMaster.GRNDate;
                GRNM.VehicleNo = grnMaster.VehicleNo;
                GRNM.Remark = grnMaster.Remark;
                GRNM.ShopDetails = grnMaster.ShopDetails;
                GRNM.TotalQty = grnMaster.TotalQty;


                GRNM.TotalCGSTAmt = grnMaster.TotalCGSTAmt;
                GRNM.TotalSGSTAmt = grnMaster.TotalSGSTAmt;
                GRNM.TotalIGSTAmt = grnMaster.TotalIGSTAmt;
                GRNM.TotalTaxAmt = grnMaster.TotalTaxAmt;

                GRNM.TotalAmount = grnMaster.TotalAmount;
                GRNM.FreightAmount = grnMaster.FreightAmount;
                GRNM.OtherAmoumt = grnMaster.OtherAmoumt;
                GRNM.GrandTotal = grnMaster.GrandTotal;
                GRNM.TaxId = Convert.ToInt32(grnMaster.FreightTaxPer);
                GRNM.AfterTaxFreightAmt = grnMaster.AfterTaxFreightAmt;

                int IsBatchOfRM = _igrn.GetIsBatchOfRM().Result;
                string batch = "";
                if (IsBatchOfRM == 1)
                {
                    batch = DateTime.Now.Date.Day.ToString("d2") + DateTime.Now.Date.Month.ToString("d2") + DateTime.Now.Date.ToString("yy");
                }
                else
                {
                    batch = "NA";
                }
                GRNM.LotNo = batch;

                GRNChildModel _grnchildmodel;
                List<GRNChildModel> _grnchildmoledlist = new List<GRNChildModel>();

                List<ViewGRN> icollection = new List<ViewGRN>();
                icollection = _igrn.GetGRNPrint(id).Result;

                for (int i = 0; i < icollection.Count; i++)
                {
                    _grnchildmodel = new GRNChildModel();
                    _grnchildmodel.GRNChildID = icollection[i].GRNChildID;
                    _grnchildmodel.GRNID = icollection[i].GRNID;
                    _grnchildmodel.RItem_Id = icollection[i].RItem_Id;
                    _grnchildmodel.LotNo = icollection[i].LotNo;
                    _grnchildmodel.RawMaterial = icollection[i].Name;
                    _grnchildmodel.LotNo = icollection[i].LotNo;
                    _grnchildmodel.GRNQtySuppUnit = icollection[i].GRNQtySuppUnit;
                    _grnchildmodel.ConversionFactor = icollection[i].ConversionFactor;
                    _grnchildmodel.GRNQty = icollection[i].GRNQty;
                    _grnchildmodel.GRNQtySide = icollection[i].GRNQtySide;
                    _grnchildmodel.Rate = icollection[i].Rate;
                    _grnchildmodel.Amount = icollection[i].Amount;


                    _grnchildmodel.TaxId = icollection[i].TaxId;

                    _grnchildmodel.TaxPer = icollection[i].TaxPer;
                    _grnchildmodel.TaxFullName = icollection[i].TaxFullName;
                    _grnchildmodel.IGSTPer = icollection[i].IGSTPer;
                    _grnchildmodel.IGSTAmt = icollection[i].IGSTAmt;
                    _grnchildmodel.CGSTPer = icollection[i].CGSTPer;
                    _grnchildmodel.CGSTAmt = icollection[i].CGSTAmt;
                    _grnchildmodel.SGSTPer = icollection[i].SGSTPer;
                    _grnchildmodel.SGSTAmt = icollection[i].SGSTAmt;
                    _grnchildmodel.AmtAfterTax = icollection[i].AmtAfterTax;

                    _grnchildmoledlist.Add(_grnchildmodel);
                }
                GRNM.GRNChildModel = _grnchildmoledlist;

                return View("CreateGRNManual", GRNM);
            }
            catch (Exception ex)
            {
                return Json("EditGRNManual " + ex.Message);
            }
        }

        public JsonResult GetSupplierDetails(int suppid)
        {
            try
            {
                return Json(_igrn.GetSupplierDetails(suppid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetSupplierDetails " + ex.Message);
            }
        }

        public JsonResult GetBranchDetails(int branchid)
        {
            try
            {
                return Json(_igrn.GetBranchDetails(branchid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetBranchDetails " + ex.Message);
            }
        }

        #endregion

        #region Refresh Button
        public JsonResult RefreshSupplier()
        {
            try
            {
                return Json(_igrn.GetSupplierList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshSupplier " + ex.Message);
            }
        }


        #endregion

        [HttpGet]
        public ActionResult StockTransferGRN()
        {
            try
            {
                _oGRNModel = new GRNModel();
                _oGRNModel.GRNTypeList = Helper.ConvertObjectToSelectList(_igrn.GetGRNTypeList(1).Result);
                _oGRNModel.BranchList = Helper.ConvertObjectToSelectList(_igrn.GetListBranch().Result);
                _oGRNModel.StockTransferIssueNoList = Helper.FillDropDownList_Empty();
                _oGRNModel.GRNDate = DateTime.Now.Date;
                _oGRNModel.BillDate = DateTime.Now.Date;
                _oGRNModel.ChallanDate = DateTime.Now.Date;
                _oGRNModel.CurrentDate = DateTime.Now.Date.AddDays(1);
                _oGRNModel.GRNNO = _igrn.GetNewGRNNO().Result;
                _oGRNModel.EditMode = 0;
                return View(_oGRNModel);
            }
            catch (Exception ex)
            {
                return Json("StockTransferGRN " + ex.Message);
            }
        }
        public JsonResult GetSTINoListAgainstDate(long grnbranch, DateTime grndate, long sourcebranch)
        {
            try
            {
                GRNSearch search = new GRNSearch();
                search.GRNBranchID = grnbranch;
                search.GRNDateTo = grndate;
                search.SourceBranchId = sourcebranch;
                return Json(_igrn.GetSTINoListAgainstDate(search).Result);
            }
            catch (Exception ex)
            {
                return Json("GetSTINoListAgainstDate " + ex.Message);
            }
        }

        public ActionResult StockTransferGRN_Partial(long[] StockTransferIssueId)
        {
            try
            {
                List<ViewStockTransferIssue> _vpochild = new List<ViewStockTransferIssue>();
                _vpochild = _igrn.GetMultiSTIChildRecord(StockTransferIssueId).Result;

                List<GRNModel> _ListgrnModel = new List<GRNModel>();
                GRNModel _grnmodel;

                int IsBatchOfRM = _igrn.GetIsBatchOfRM().Result;

                for (int i = 0; i < _vpochild.Count; i++)
                {
                    _grnmodel = new GRNModel();
                    _grnmodel.RawMaterial = _vpochild[i].CategoryName + " > " + _vpochild[i].SubCategoryName + " > " + _vpochild[i].Full_Name;
                    _grnmodel.RMName = _vpochild[i].Full_Name;
                    _grnmodel.STIQtyWithUnit = string.Format("{0:0.000}", _vpochild[i].IssueQty) + " " + _vpochild[i].Unit;
                    _grnmodel.ReceivedGRNQty = 0;//_vpochild[i].RequestQty;
                    _grnmodel.ReceivedGRNQtyWithUnit = "";// string.Format("{0:0.000}", _vpochild[i].RequestQty) + " " + _vpochild[i].Requestqtyunit;
                    _grnmodel.GRNQty = 0;
                    _grnmodel.GRNQtySuppUnit = 0;
                    _grnmodel.GRNQtySide = 0;
                    _grnmodel.CostUnit = _vpochild[i].Unit;
                    _grnmodel.Balance = 0;// _vpochild[i].Balance;
                    _grnmodel.BalanceWithUnit = "";// string.Format("{0:0.000}", _vpochild[i].Balance) + " " + _vpochild[i].Unit;
                    _grnmodel.Rate = _vpochild[i].Rate;
                    _grnmodel.Amount = 0.00;
                    _grnmodel.STIChildID = _vpochild[i].StockTransferIssueChildId;
                    _grnmodel.RItem_Id = _vpochild[i].RitemId;
                    _grnmodel.STINO = _vpochild[i].StockTransferIssueNo;
                    string batch = "";
                    if (IsBatchOfRM == 1)
                    {
                        //batch = DateTime.Now.Date.ToString("dd") + DateTime.Now.Date.ToString("MM") + DateTime.Now.Date.ToString("yy");
                        batch = DateTime.Now.Date.Day.ToString("d2") + DateTime.Now.Date.Month.ToString("d2") + DateTime.Now.Date.ToString("yy");
                    }
                    else
                    {
                        batch = "NA";
                    }
                    _grnmodel.CostUnit = _vpochild[i].Unit;

                    _grnmodel.SuppUnit = _vpochild[i].Unit;
                    _grnmodel.SupplierID = _vpochild[i].SupplierId;
                    _grnmodel.SupplierName = _vpochild[i].SupplierName;
                    _grnmodel.LotNo = _vpochild[i].LotNo;
                    _grnmodel.TaxFullName = "";
                    lock (_ListgrnModel)
                    {
                        _ListgrnModel.Add(_grnmodel);
                    }
                }
                return View("_StockTransferIssue_mult", _ListgrnModel);
                //return View("_CreateGRN", _ListgrnModel);
            }
            catch (Exception ex)
            {
                return Json("StockTransferGRN_Partial " + ex.Message);
            }
        }
        //public JsonResult Refreshbranch()
        //{
        //    try
        //    {
        //        return Json(_igrn.GetListBranch().Result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("RM Details" + ex.Message);
        //    }
        //}
        public JsonResult DeleteGRNChid(int id)
        {
            try
            {
                return Json(_igrn.DeleteGRNChid(id).Result);
            }
            catch (Exception ex)
            {
                return Json("DeleteGRNChid " + ex.Message);
            }
        }
        public ActionResult OtherTransferGRN_Partial()
        {
            try
            {
                _oGRNModel = new GRNModel();
                _oGRNModel.RMList = Helper.ConvertObjectToSelectList(_igrn.GetRawMaterialList().Result);
                _oGRNModel.SupplierList = Helper.FillDropDownList_Empty();
                return PartialView("_OtherTransfer", _oGRNModel);
            }
            catch (Exception ex)
            {
                return Json("OtherTransferGRN_Partial " + ex.Message);
            }
        }
        public JsonResult GetSupplierList(int id)
        {
            try
            {
                return Json(_igrn.GetSupplierListAgainstRM(id).Result);
            }
            catch (Exception ex)
            {
                return Json("DeleteGRNChid " + ex.Message);
            }
        }

        public JsonResult RefreshBranch()
        {
            try
            {
                return Json(_igrn.GetListBranch().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshSupplier " + ex.Message);
            }
        }
        public JsonResult CheckForEditCurrency(long id)
        {
            try
            {
                return Json(_igrn.CheckForEditCurrency(id).Result);
            }
            catch (Exception ex)
            {
                return Json("CheckForEditCurrency " + ex.Message);
            }
        }
        [HttpPost]
        public JsonResult UpdateGRNRate([FromBody] GRNModel grnM)
        {
            try
            {
                GRNMaster master = new GRNMaster();
                GRNChild _grnchild;
                List<GRNChild> icollection = new List<GRNChild>();
                int sno = 1;
                for (int i = 0; i < grnM.GRNChildModel.Count; i++)
                {
                    _grnchild = new GRNChild();
                    _grnchild.GRNChildID = grnM.GRNChildModel[i].GRNChildID;
                    _grnchild.Rate = grnM.GRNChildModel[i].Rate;
                    _grnchild.GRNID = grnM.GRNChildModel[i].GRNID;
                    lock (icollection)
                    {
                        icollection.Add(_grnchild);
                    }
                }
                master.GRNChild = icollection;
                string result = _igrn.UpdateGRNRate(master).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("SaveIssueRMWP " + ex.Message);
            }
        }

        [HttpGet]
        public ActionResult BillEntry()
        {
            try
            {
                _oGRNModel = new GRNModel();
                _oGRNModel.SupplierList = Helper.ConvertObjectToSelectList(_igrn.GetSupplierList().Result);
                _oGRNModel.BillDate = DateTime.Now.Date;
                _oGRNModel.File = "uploads/grnfiles/";
                return View(_oGRNModel);
            }
            catch (Exception ex)
            {
                return Json("BillEntry " + ex.Message);
            }
        }
        public ActionResult BillEntry_Partial(GRNSearch grn)
        {
            try
            {
                _oGRNModel = new GRNModel();

                List<ViewGRNList> _listViewGRNList = _igrn.BillEntry(grn).Result;
                List<GRNChildModel> _listGRNChildModel = new List<GRNChildModel>();
                GRNChildModel _oGRNChildModel;
                for (var i = 0; i < _listViewGRNList.Count; i++)
                {
                    _oGRNChildModel = new GRNChildModel();
                    _oGRNChildModel.GRNID = _listViewGRNList[i].GRNID;
                    _oGRNChildModel.GRNNO = _listViewGRNList[i].GRNNO;
                    _oGRNChildModel.GRNDate = _listViewGRNList[i].GRNDate;
                    _oGRNChildModel.ChallanNo = _listViewGRNList[i].ChallanNo;
                    _oGRNChildModel.ChallanDate = _listViewGRNList[i].ChallanDate;
                    _oGRNChildModel.Selected = false;
                    _listGRNChildModel.Add(_oGRNChildModel);
                }
                _oGRNModel.GRNChildModel = _listGRNChildModel;
                return PartialView("_BillEntry", _oGRNModel);
            }
            catch (Exception ex)
            {
                return Json("BillEntry_Partial " + ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> BillEntry(GRNModel _oGRNModel, IFormFile file)
        {
            try
            { 
                GRNBillMaster _oGRNBillMaster = new GRNBillMaster();
                _oGRNBillMaster.GRNBillID = 0;
                _oGRNBillMaster.BillNo = _oGRNModel.BillNo;
                _oGRNBillMaster.BillValue = _oGRNModel.BillValue;
                _oGRNBillMaster.BillDate = _oGRNModel.BillDate;
                _oGRNBillMaster.Remark = _oGRNModel.Remark;
                _oGRNBillMaster.SessionYear = Helper.Create_Session();
                _oGRNBillMaster.UserID = HttpContext.Session.GetInt32("userid").Value;
                _oGRNBillMaster.EntryDate = DateTime.Now;
                _oGRNBillMaster.SupplierID = _oGRNModel.SupplierID;

                if (file != null)
                {
                    var webRoot = _env.WebRootPath;
                    //var uploads = Path.Combine(_env.WebRootPath, "uploads/rmphotos");
                    string grnfilename = file.FileName;
                    int pos = file.FileName.LastIndexOf(".");
                    grnfilename = file.FileName.Substring(0, pos);
                    grnfilename = file.FileName.Replace(grnfilename, _oGRNBillMaster.BillNo.ToString());
                    var uploads = Path.Combine("uploads/grnfiles/", grnfilename);
                    var path = Path.Combine(_env.WebRootPath, uploads);
                    using (var fileStream = new FileStream(path, FileMode.Create))
                    {
                        await file.CopyToAsync(fileStream);
                    }
                    _oGRNBillMaster.File = uploads;
                }
                else
                {
                    _oGRNBillMaster.File = "uploads/grnfiles/";
                }

                GRNBillChild _oGRNBillChild;
                List<GRNBillChild> icollection = new List<GRNBillChild>();
                for (int i = 0; i < _oGRNModel.GRNChildModel.Count; i++)
                {
                    if (_oGRNModel.GRNChildModel[i].Selected == true)
                    {
                        _oGRNBillChild = new GRNBillChild();
                        _oGRNBillChild.GRNBillChildID = 0;
                        _oGRNBillChild.GRNBillID = _oGRNBillMaster.GRNBillID;
                        _oGRNBillChild.GRNID = _oGRNModel.GRNChildModel[i].GRNID;

                        lock (icollection)
                        {
                            icollection.Add(_oGRNBillChild);
                        }
                    }
                }
                _oGRNBillMaster.GRNBillChild = icollection;

                string result = _igrn.PostBillEntry(_oGRNBillMaster).Result;
                ModelState.Clear();
                
                return RedirectToAction("BillEntry");
            }
            catch (Exception ex)
            {
                return Json("BillEntry " + ex.Message);
            }
        }
        public ActionResult BillEntryForGRN(long grnid)
        {
            try
            {
                _oGRNModel = new GRNModel();
                ViewGRNBill _oViewGRNBill = _igrn.GetBillEntryForGRN(grnid).Result;
                _oGRNModel.GRNNO = _oViewGRNBill.GRNNO;
                _oGRNModel.SupplierName = _oViewGRNBill.SupplierName;
                _oGRNModel.BillNo = _oViewGRNBill.BillNo;
                _oGRNModel.BillValue = _oViewGRNBill.BillValue;
                _oGRNModel.BillDate = _oViewGRNBill.BillDate;
                _oGRNModel.Remark = _oViewGRNBill.Remark;
                _oGRNModel.File = _oViewGRNBill.File;
                return View("_BillEntryForGRN", _oGRNModel);
            }
            catch (Exception ex)
            {
                return Json("BillEntryForGRN " + ex.Message);
            }
        }
        public ActionResult BalanceForGRNEntry()
        {
            try
            {
                _oGRNModel = new GRNModel();
                return View(_oGRNModel);
            }
            catch (Exception ex)
            {
                return Json("BalanceForGRNEntry " + ex.Message);
            }
        }
        public ActionResult BalanceForGRNEntry_Partial()
        { 
            try
            {
                List<ViewGRNList> _oViewGRNList = new List<ViewGRNList>();
                _oViewGRNList = _igrn.BalanceForGRNEntry().Result;
                return PartialView("_BalanceForGRNEntry", _oViewGRNList);
            }
            catch (Exception ex)
            {
                return Json("BalanceForGRNEntry_Partial " + ex.Message);
            }
        }
        public ActionResult GRNRMHistory_Partial(long ritemid)
        {
            try
            {
                List<ViewGRNList> icollection = new List<ViewGRNList>();
                icollection = _igrn.GetGRNRMHistoryList(ritemid).Result;
                return View("_GRNRMHistory", icollection);
            }
            catch (Exception ex)
            {
                return Json("GRNRMHistory_Partial " + ex.Message);
            }
        }

        public JsonResult GetRMSuppRate(long ritemid, long suppid)
        {
            try
            {
                return Json(_igrn.RMSuppRate(ritemid, suppid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRMSuppRate " + ex.Message);
            }
        }

        public ActionResult GRNMasterList()
        {
            try
            {
                _oGRNModel = new GRNModel();
                _oGRNModel.SessionList = Helper.ConvertObjectToSelectList_WithText(_igrn.GetSessionYearList().Result);
                _oGRNModel.SupplierList = Helper.ConvertObjectToSelectList(_igrn.GetSupplierList().Result);
                _oGRNModel.MonthList = Helper.ConvertObjectToSelectList(_igrn.GetMonthList().Result);
                _oGRNModel.YearList = Helper.ConvertObjectToSelectList_WithText(_igrn.GetYearList().Result);
                _oGRNModel.GRNDateFrom = DateTime.Now.Date;
                _oGRNModel.GRNDateTo = DateTime.Now.Date;
                _oGRNModel.GRNTypeList = Helper.ConvertObjectToSelectList(_igrn.GetGRNTypeList(0).Result); ;
                _oGRNModel.BranchList = Helper.ConvertObjectToSelectList(_igrn.GetListBranch().Result);
                _oGRNModel.UserList = Helper.ConvertObjectToSelectList(_igrn.GetUser().Result);
                return View(_oGRNModel);
            }
            catch (Exception ex)
            {
                return Json("GRNMasterList " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadGRNMasterData(GRNSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _igrn.LoadGRNMasterData(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("LoadGRNMasterData" + ex.Message);
            }
        }
        public ActionResult GRNChildDetails(long id)
        {
            try
            {
                List<ViewGRN> _listViewGRN = new List<ViewGRN>();
                _listViewGRN = _igrn.GRNChildDetails(id).Result;
                return View("GRNChildDetails", _listViewGRN);
            }
            catch (Exception ex)
            {
                return Json("GRNChildDetails" + ex.Message);
            }
        }
        public ActionResult DeleteGRN(long id)
        {
            try
            {
                APIPostResponse aPIPostResponse = new APIPostResponse();
                aPIPostResponse = _igrn.DeleteGRN(id).Result;
                return Json(aPIPostResponse);
            }
            catch (Exception ex)
            {
                return Json("DeleteGRN " + ex.Message);
            }
        }

        public JsonResult GetGRNTax(int taxid)
        {
            try
            {
                return Json(_igrn.GetGRNTax(taxid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetGRNTax" + ex.Message);
            }
        }
        #region
        public ActionResult GRNApproval()
        {
            try
            {
                _oGRNModel = new GRNModel();
                _oGRNModel.GRNApprovedStatusList = Helper.FillDropDownList_GRNApprovalWithValue();
                _oGRNModel.SupplierList = Helper.ConvertObjectToSelectList(_igrn.GetSupplierList().Result);
                _oGRNModel.GRNDateFrom = DateTime.Now.Date;
                _oGRNModel.GRNDateTo = DateTime.Now.Date;
                _oGRNModel.BranchList = Helper.ConvertObjectToSelectList(_igrn.GetListBranch().Result);
                return View(_oGRNModel);
            }
            catch (Exception ex)
            {
                return Json("GRNApproval" + ex.Message);
            }
        }

        [HttpPost, ActionName("GRNApproval_Partial")]
        public ActionResult GRNApproval(GRNSearch grnsearch)
        {
            try
            {
                grnsearch.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                grnsearch.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                grnsearch.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                grnsearch.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                grnsearch.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                grnsearch.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _igrn.LoadGRNApprovalList(grnsearch).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("SaleOrderApproval_Partial " + ex.Message);
            }
        }
        #endregion
        public JsonResult PutApprovedStatus(long grnid)
        {
            try
            {
                GRNMaster _oGRNMaster = new GRNMaster();
                _oGRNMaster.GRNID = grnid;
                _oGRNMaster.GRNApprovalStatus = 1;
                _oGRNMaster.GRNApprovalById = HttpContext.Session.GetInt32("userid").Value;
                _oGRNMaster.GRNApprovalDate = DateTime.Now;
                return Json(_igrn.PutApprovedStatus(_oGRNMaster).Result);
            }
            catch (Exception ex)
            {
                return Json("PutPOStatus " + ex.Message);
            }
        }
        [HttpGet]
        public ActionResult GRNExtra()
        {
            try
            {
                GRNSetUp _bank = new GRNSetUp();
                _bank = _igrn.GRNExtra().Result;

                return Json(_bank);
            }
            catch (Exception ex)
            {
                return Json("EditAllowedIP " + ex.Message);
            }
        }

    }
}

