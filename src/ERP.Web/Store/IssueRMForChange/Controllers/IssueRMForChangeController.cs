using CrystalDecisions.CrystalReports.Engine;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.IssueRMForChange.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace ERP.Web.Areas.IssueRMForChange.Controllers
{
    [AuthLogin]
    [Area("IssueRMForChange")]
    public class IssueRMForChangeController : Controller
    {
        IssueRMForChangeModel _rmchangemodel = new IssueRMForChangeModel();
        IHostingEnvironment _env;
        IRMForChangeContract _irmchange;

        public IssueRMForChangeController(IHostingEnvironment env, IRMForChangeContract irmch)
        {
            _env = env;
            _irmchange = irmch;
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

        public ActionResult List_Partial(long IssueRMChangeID)
        {
            try
            {
                return View("_List", _irmchange.GetViewIssueRMForChange(IssueRMChangeID).Result);
            }
            catch (Exception ex)
            {
                return Json("List_Partial " + ex.Message);
            }
        }




        [HttpGet]
        public ActionResult MasterList_Partial(string search)
        {
            try
            {
                return PartialView("_MasterList", _irmchange.GetMaster().Result);
            }
            catch (Exception ex)
            {
                return Json("MasterList_Partial " + ex.Message);
            }
        }

        public ActionResult RecvJWList_Partial(long IssueRMChangeItemID)
        {
            try
            {
                return View("_ListRecvJW", _irmchange.GetRecvJW(IssueRMChangeItemID).Result);
            }
            catch (Exception ex)
            {
                return Json("RecvJWList_Partial " + ex.Message);
            }
        }

        public ActionResult CompletedList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("CompletedList " + ex.Message);
            }
        }

        [HttpGet]
        public ActionResult CompletedList_Partial(string search)
        {
            try
            {
                return PartialView("_CompletedList", _irmchange.GetMasterCompleted().Result);
            }
            catch (Exception ex)
            {
                return Json("CompletedList_Partial " + ex.Message);
            }
        }

        public ActionResult BalanceList()
        {
            try
            {
                _rmchangemodel = new IssueRMForChangeModel();
                _rmchangemodel.SupplierList = Helper.FillDropDownList_Empty();
                _rmchangemodel.RackNoList = Helper.FillDropDownList_Empty();
                _rmchangemodel.RecvQty = 0;
                return View(_rmchangemodel);
            }
            catch (Exception ex)
            {
                return Json("BalanceList " + ex.Message);
            }
        }

        [HttpGet]
        public ActionResult BalanceList_Partial(string search)
        {
            try
            {
                return PartialView("_BalanceList", _irmchange.GetBalanceList().Result);
            }
            catch (Exception ex)
            {
                return Json("BalanceList_Partial " + ex.Message);
            }
        }

        public ActionResult Create()
        {
            try
            {
                _rmchangemodel = new IssueRMForChangeModel();
                //_rmchangemodel.IssueRMChangeNo = _irmchange.GetIssueRMChangeNo().Result;
                //_rmchangemodel.IssueRMChangeSNo = _irmchange.GetIssueRMChangeSerial().Result;

                //_rmchangemodel.ContractorList = Helper.ConvertObjectToSelectList(_irmchange.GetContractorList().Result);
                _rmchangemodel.RMCategoryList = Helper.ConvertObjectToSelectList(_irmchange.GetRMCategoryList().Result);
                _rmchangemodel.RMSubCategoryList = Helper.FillDropDownList_Empty();
                _rmchangemodel.SupplierAddressList = Helper.FillDropDownList_SupplierAddress();
                _rmchangemodel.YesNoList = Helper.FillDropDownList_YesNoWithID();

                _rmchangemodel.InHouseOutdoorList = Helper.FillDropDownList_InHouse_Outdoor();
                _rmchangemodel.SupplierList_to = Helper.ConvertObjectToSelectList(_irmchange.GetSupplierList().Result);
                _rmchangemodel.RMList_to = Helper.FillDropDownList_Empty();

                _rmchangemodel.RMList = Helper.ConvertObjectToSelectList(_irmchange.GetRMList().Result);
                _rmchangemodel.RackNoList = Helper.FillDropDownList_Empty();
                _rmchangemodel.SupplierList = Helper.FillDropDownList_Empty();
                _rmchangemodel.LotNoList = Helper.FillDropDownList_Empty();

                _rmchangemodel.IsAddIn_JWOutBal = 1;
                _rmchangemodel.SuppAddressId = 1;
                _rmchangemodel.IssueRMChangeDate = DateTime.Now.Date;
                _rmchangemodel.BranchList = Helper.ConvertObjectToSelectList(_irmchange.GetBranchList().Result);
                return View(_rmchangemodel);
            }
            catch (Exception ex)
            {
                return Json("Create " + ex.Message);
            }
        }

        public JsonResult GetRMSubCategoryList(long rmcatid)
        {
            try
            {
                return Json(_irmchange.GetRMSubCategoryList(rmcatid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRMSubCategoryList " + ex.Message);
            }
        }

        public JsonResult GetRMList(int rmscatid)
        {
            try
            {
                return Json(_irmchange.GetRMList(rmscatid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRMList " + ex.Message);
            }
        }

        public JsonResult GetRMListFromSupplier(long supplierid)
        {
            try
            {
                return Json(_irmchange.GetRMListFromSupplier(supplierid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRMListFromSupplier " + ex.Message);
            }
        }

        public JsonResult GetSupplierList(long ritemid)
        {
            try
            {
                return Json(_irmchange.GetSupplierList(ritemid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetSupplierList " + ex.Message);
            }
        }

        public JsonResult GetJWSerialNo(int jwtype)
        {
            try
            {
                return Json(_irmchange.GetIssueRMChangeNo(jwtype).Result);
            }
            catch (Exception ex)
            {
                return Json("GetJWSerialNo " + ex.Message);
            }
        }

        public JsonResult GetRackListFromRitemNSupplierid(long ritemid, long supplierid)
        {
            try
            {
                return Json(_irmchange.GetRackListFromRitemNSupplierid(ritemid, supplierid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRackListFromRitemNSupplierid " + ex.Message);
            }
        }

        public JsonResult GetRackNoList(long ritemid, long supplierid)
        {
            try
            {
                return Json(_irmchange.GetRackNoList(ritemid, supplierid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRackNoList " + ex.Message);
            }
        }

        public JsonResult GetQtyOnRack(long ritemid, long supplierid, long rackid)
        {
            try
            {
                return Json(_irmchange.GetQtyOnRack(ritemid, supplierid, rackid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetQtyOnRack " + ex.Message);
            }
        }

        public JsonResult GetRitemDetails(long ritemid)
        {
            try
            {
                return Json(_irmchange.GetRitemDetails(ritemid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRitemDetails " + ex.Message);
            }
        }

        public JsonResult GetRMSuppRate(long ritemid, long suppid)
        {
            try
            {
                return Json(_irmchange.RMSuppRate(ritemid, suppid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRMSuppRate " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult Save([FromBody] IssueRMForChangeModel IRMCH)
        {
            try
            {
                IssueRMforChangeMaster IssueRMCH = new IssueRMforChangeMaster();
                IssueRMCH.IssueRMChangeID = _irmchange.GetNewIssueRMChangeID().Result;
                IssueRMCH.IssueRMChangeNo = _irmchange.GetIssueRMChangeNo(IRMCH.InHouse_Outdoor).Result;
                IssueRMCH.IssueRMChangeSNo = _irmchange.GetIssueRMChangeSerial(IRMCH.InHouse_Outdoor).Result;
                IssueRMCH.IssueRMChangeDate = IRMCH.IssueRMChangeDate;
                IssueRMCH.ContractorID = IRMCH.ContractorID;
                IssueRMCH.AgainstNo = 0;
                IssueRMCH.OrderMasterID = 0; ;
                IssueRMCH.FitemId = 0;
                IssueRMCH.SessionYear = Helper.Create_Sort_Session();
                IssueRMCH.userId = HttpContext.Session.GetInt32("userid").Value;
                IssueRMCH.RItem_Id_For = IRMCH.RItem_Id_For;
                IssueRMCH.Remark = IRMCH.Remark;
                IssueRMCH.RItem_Id_ForQty = IRMCH.RItem_Id_ForQty;
                IssueRMCH.IsComplete = 0;
                IssueRMCH.SupplierId = IRMCH.SupplierID;
                IssueRMCH.SuppAddressId = IRMCH.SuppAddressId;
                IssueRMCH.InHouse_Outdoor = IRMCH.InHouse_Outdoor;

                IssueRMCH.TransportId = IRMCH.TransportId;
                IssueRMCH.Transport = IRMCH.Transport;
                IssueRMCH.VehicleNo = IRMCH.VehicleNo;
                IssueRMCH.TotalAmount = IRMCH.TotalAmount;
                IssueRMCH.TotalCGST = IRMCH.TotalCGST;
                IssueRMCH.TotalSGST = IRMCH.TotalSGST;
                IssueRMCH.TotalIGST = IRMCH.TotalIGST;
                IssueRMCH.TotalAmountAfterTax = IRMCH.TotalAmountAfterTax;
                IssueRMCH.AmountInWords = IRMCH.AmountInWords;
                IssueRMCH.PlaceofSupply = IRMCH.PlaceofSupply;
                IssueRMCH.StateName = IRMCH.StateName;
                IssueRMCH.StateCode = IRMCH.StateCode;
                IssueRMCH.BranchId = IRMCH.BranchId;

                IssueRMForChangeChild _issurmchild;
                List<IssueRMForChangeChild> icollection = new List<IssueRMForChangeChild>();
                long IssueRMChangeChildID = _irmchange.GetNewIssueRMChangeChildID().Result;

                for (int i = 0; i < IRMCH.IssueRMForChangeChildModel.Count; i++)
                {
                    _issurmchild = new IssueRMForChangeChild();
                    _issurmchild.IssueRMChangeChildID = IssueRMChangeChildID;
                    _issurmchild.IssueRMChangeID = IssueRMCH.IssueRMChangeID;
                    _issurmchild.RItem_Id = IRMCH.IssueRMForChangeChildModel[i].RItem_Id;
                    _issurmchild.IssueQty = IRMCH.IssueRMForChangeChildModel[i].IssueQty;
                    _issurmchild.RackId = IRMCH.IssueRMForChangeChildModel[i].RackId;
                    _issurmchild.SupplierId = IRMCH.IssueRMForChangeChildModel[i].SupplierId;
                    _issurmchild.Side = IRMCH.IssueRMForChangeChildModel[i].Side;
                    _issurmchild.Rate = IRMCH.IssueRMForChangeChildModel[i].Rate;
                    _issurmchild.Amount = IRMCH.IssueRMForChangeChildModel[i].Amount;
                    _issurmchild.Comments = IRMCH.IssueRMForChangeChildModel[i].Comments;
                    _issurmchild.IsAddIn_JWOutBal = IRMCH.IssueRMForChangeChildModel[i].IsAddIn_JWOutBal;
                    _issurmchild.HSNCode = IRMCH.IssueRMForChangeChildModel[i].HSNCode;
                    _issurmchild.TaxFullName = IRMCH.IssueRMForChangeChildModel[i].TaxFullName;
                    _issurmchild.LotNo = IRMCH.IssueRMForChangeChildModel[i].LotNo;

                    _issurmchild.TaxId = IRMCH.IssueRMForChangeChildModel[i].TaxId;
                    _issurmchild.TaxPer = IRMCH.IssueRMForChangeChildModel[i].TaxPer;
                    _issurmchild.CGSTPer = IRMCH.IssueRMForChangeChildModel[i].CGSTPer;
                    _issurmchild.CGSTAmt = IRMCH.IssueRMForChangeChildModel[i].CGSTAmt;
                    _issurmchild.SGSTPer = IRMCH.IssueRMForChangeChildModel[i].SGSTPer;
                    _issurmchild.SGSTAmt = IRMCH.IssueRMForChangeChildModel[i].SGSTAmt;
                    _issurmchild.IGSTPer = IRMCH.IssueRMForChangeChildModel[i].IGSTPer;
                    _issurmchild.IGSTAmt = IRMCH.IssueRMForChangeChildModel[i].IGSTAmt;
                    _issurmchild.AfterTax = IRMCH.IssueRMForChangeChildModel[i].AfterTax;

                    _issurmchild.SQty = IRMCH.IssueRMForChangeChildModel[i].SQty;

                    lock (icollection)
                    {
                        icollection.Add(_issurmchild);
                    }
                    IssueRMChangeChildID++;
                }
                IssueRMCH.IssueRMForChangeChild = icollection;

                IssueRMforChangeItem _item;
                List<IssueRMforChangeItem> icollection1 = new List<IssueRMforChangeItem>();
                long IssueRMChangeItemID = _irmchange.GetNewIssueRMChangeItemID().Result;
                for (int i = 0; i < IRMCH.IssueRMForChangeItemModel.Count; i++)
                {
                    _item = new IssueRMforChangeItem();
                    _item.IssueRMChangeItemID = IssueRMChangeItemID;
                    _item.IssueRMChangeID = IssueRMCH.IssueRMChangeID;
                    _item.RItem_Id = IRMCH.IssueRMForChangeItemModel[i].RItem_Id;
                    _item.JWQty = IRMCH.IssueRMForChangeItemModel[i].JWQty;

                    _item.Rate = IRMCH.IssueRMForChangeItemModel[i].Rate;
                    _item.Amount = IRMCH.IssueRMForChangeItemModel[i].Amount;

                    _item.SNo = i + 1;
                    lock (icollection1)
                    {
                        icollection1.Add(_item);
                    }
                    IssueRMChangeItemID++;
                }
                IssueRMCH.IssueRMforChangeItem = icollection1;

                string result = _irmchange.Post(IssueRMCH).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("Save " + ex.Message);
            }
        }

        public JsonResult DeleteIssueRMChange(long issuermchangeid)
        {
            try
            {
                return Json(_irmchange.DeleteIssueRMchange(issuermchangeid).Result);
            }
            catch (Exception ex)
            {
                return Json("DeleteIssueRMChange " + ex.Message);
            }
        }

        public ActionResult RMRack(long ritemid)
        {
            try
            {
                _rmchangemodel = new IssueRMForChangeModel();
                _rmchangemodel.SupplierList = Helper.FillDropDownList_Empty();
                _rmchangemodel.RackNoList = Helper.FillDropDownList_Empty();
                _rmchangemodel.RecvQty = 0;
                return View(_rmchangemodel);
            }
            catch (Exception ex)
            {
                return Json("RMRack " + ex.Message);
            }
        }

        public JsonResult GetAmtinWords(string value)
        {
            try
            {
                return Json(Helper.ConvertDoubletoWords(value));
            }
            catch (Exception ex)
            {
                return Json("GetAmtinWords " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult SaveRecvJW([FromBody] RecvJW JW)
        {
            try
            {
                RecvJW _jw = new RecvJW();
                _jw.RecvJWID = _irmchange.GetNewRecvJWID().Result;
                _jw.IssueRMChangeItemID = JW.IssueRMChangeItemID;
                _jw.RecvJWDate = DateTime.Now.Date;
                _jw.RItemId = JW.RItemId; ;
                _jw.SupplierId = JW.SupplierId;
                _jw.RackId = JW.RackId;
                _jw.RecvJWQty = JW.RecvJWQty;
                _jw.RefrenceNo = JW.RefrenceNo;
                string result = _irmchange.PostJW(_jw).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("SaveRecvJW " + ex.Message);
            }
        }

        public JsonResult IsComplete(long id)
        {
            try
            {
                return Json(_irmchange.IsComplete(id).Result);
            }
            catch (Exception ex)
            {
                return Json("IsComplete " + ex.Message);
            }
        }

        public JsonResult SupplierDetails(long supplierid)
        {
            try
            {
                return Json(_irmchange.GetSupplierDetails(supplierid).Result);
            }
            catch (Exception ex)
            {
                return Json("SupplierDetails " + ex.Message);
            }
        }

        public JsonResult GetCurrencyofSupplier(long suppid)
        {
            try
            {
                return Json(_irmchange.GetCurrencyofSupplier(suppid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetCurrencyofSupplier " + ex.Message);
            }
        }

        //public ActionResult PrintJW( long IssueRMChangeID)
        //{
        //    try
        //    {
        //        IEnumerable<ViewIssueRMForChangeMaster> data = _irmchange.GetViewIssueRMForChangeMaster(IssueRMChangeID).Result;
        //        DataTable table = new DataTable();
        //        table.TableName = "ViewIssueRMForChangeMaster";
        //        using (var reader = ObjectReader.Create(data))
        //        {
        //            table.Load(reader);
        //        }
        //        table.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewIssueRMForChangeMaster.xml"), XmlWriteMode.WriteSchema);

        //        IEnumerable<ViewIssueRMForChange> rmdata = _irmchange.GetViewIssueRMForChange(IssueRMChangeID).Result;
        //        DataTable rmtable = new DataTable();
        //        rmtable.TableName = "ViewIssueRMForChange";
        //        using (var reader = ObjectReader.Create(rmdata))
        //        {
        //            rmtable.Load(reader);
        //        }
        //        rmtable.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewIssueRMForChange.xml"), XmlWriteMode.WriteSchema);

        //        ReportClass rptH = new ReportClass();
        //        rptH.FileName = Path.Combine(_env.WebRootPath, "crystal/rpt/RPTJW.rpt");
        //        rptH.Load();
        //        rptH.Subreports[0].SetDataSource(rmtable);
        //        rptH.SetDataSource(table);
        //        Stream stream = rptH.ExportToStream(ExportFormatType.PortableDocFormat);
        //        return File(stream, "application/pdf");
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("PrintJW " + ex.Message);
        //    }
        //}

        public ActionResult JWIssueRMList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("JWIssueRMList " + ex.Message);
            }
        }

        public ActionResult JWIssueRMList_Partial()
        {
            try
            {
                long IssueRMChangeID = 0;
                return View("_JWIssueRMList", _irmchange.GetViewIssueRMForChange(IssueRMChangeID).Result);
            }
            catch (Exception ex)
            {
                return Json("JWIssueRMList_Partial " + ex.Message);
            }
        }

        public JsonResult UpdateIssueRM(long IssueRMChangeChildID)
        {
            try
            {
                return Json(_irmchange.UpdateIssueRM(IssueRMChangeChildID).Result);
            }
            catch (Exception ex)
            {
                return Json("UpdateIssueRM " + ex.Message);
            }
        }

        //public JsonResult GetCheckSFGCode(long ritemid)
        //{
        //    try
        //    {
        //        return Json(_irmchange.GetCheckSFGCode(ritemid).Result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("GetCheckSFGCode" + ex.Message);
        //    }
        //}
        public ActionResult GetMaterialItemList_Partial(long ritemid)
        {
            try
            {
                return PartialView("_MaterialItemList", _irmchange.GetMaterialItemList(ritemid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetMaterialItemList_Partial " + ex.Message);
            }
        }
        #region ReturnToSupplier RTS

        public JsonResult GetBatch_LotNoFromRM_Supp_Rack(long ritemid, long suppid, long rackid)
        {
            try
            {
                return Json(_irmchange.GetBatch_LotNoFromRM_Supp_Rack(ritemid, suppid, rackid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetBatch_LotNoFromRM_Supp_Rack " + ex.Message);
            }
        }

        //public JsonResult GetRMRackStockFromBatchLotNo(long rowidlotid)
        //{
        //    try
        //    {
        //        return Json(_irmchange.GetRMRackStockFromBatchLotNo(rowidlotid).Result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("GetRMRackStockFromBatchLotNo " + ex.Message);
        //    }
        //}

        public JsonResult GetRMRackStock(long ritemid, long suppid, long rackid, string lotno)
        {
            try
            {
                return Json(_irmchange.GetRMRackStock(ritemid, suppid, rackid, lotno).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRMRackStock " + ex.Message);
            }
        }

        public JsonResult GetRMLotStock(long ritemid, long suppid, long rackid, long branchid, string lotno)
        {
            try
            {
                return Json(_irmchange.GetRMLotStock(ritemid, suppid, rackid, branchid, lotno).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRMRackStock " + ex.Message);
            }
        }

        public ActionResult RTS()
        {
            try
            {
                _rmchangemodel = new IssueRMForChangeModel();
                _rmchangemodel.RMList = Helper.ConvertObjectToSelectList(_irmchange.GetRMList().Result);
                _rmchangemodel.SupplierList = Helper.FillDropDownList_Empty();
                _rmchangemodel.RackNoList = Helper.FillDropDownList_Empty();
                _rmchangemodel.IssueRMChangeDate = DateTime.Now.Date;
                _rmchangemodel.RTSNo = _irmchange.GetRTSNo().Result;
                _rmchangemodel.LotNoList = Helper.FillDropDownList_Empty();
                return View(_rmchangemodel);
            }
            catch (Exception ex)
            {
                return Json("RTS " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult PostRTS([FromBody] ReturnToSupplier RTS)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    RTS.RTSEntryDate = DateTime.Now.Date;
                    RTS.RTSStatus = 0;
                    RTS.RTSStatusDate = DateTime.Now.Date;
                    RTS.RTSStatus_Userid = HttpContext.Session.GetInt32("userid").Value;
                    RTS.SuppAddressId = 1;
                    RTS.Side = 0;
                    RTS.SessionYear = Helper.Create_Sort_Session();
                    RTS.userId = HttpContext.Session.GetInt32("userid").Value;
                    string result = _irmchange.PostRTS(RTS).Result;
                    return Json(result);
                }
                else
                {
                    return Json("Something went wrong.");
                }
            }
            catch (Exception ex)
            {
                return Json("PostRTS " + ex.Message);
            }
        }

        public ActionResult ViewRTS()
        {
            try
            {
                _rmchangemodel = new IssueRMForChangeModel();
                _rmchangemodel.RMCategoryList = Helper.ConvertObjectToSelectList(_irmchange.GetRMCategoryList().Result);
                _rmchangemodel.RMSubCategoryList = Helper.FillDropDownList_Empty();
                _rmchangemodel.SupplierList = Helper.ConvertObjectToSelectList(_irmchange.GetSupplierList().Result);
                _rmchangemodel.DateFrom = DateTime.Now.Date;
                _rmchangemodel.DateTo = DateTime.Now.Date;
                _rmchangemodel.SessionList = Helper.ConvertObjectToSelectList_WithText(_irmchange.GetShortSessionYearList().Result);
                _rmchangemodel.MonthList = Helper.ConvertObjectToSelectList(_irmchange.GetMonthList().Result);
                _rmchangemodel.YearList = Helper.ConvertObjectToSelectList_WithText(_irmchange.GetYearList().Result);
                return View(_rmchangemodel);
            }
            catch (Exception ex)
            {
                return Json("ViewRTS " + ex.Message);
            }
        }

        public ActionResult ViewRTS_Partial(StoreSearch obj)
        {
            try
            {
                var data = _irmchange.ViewRTS(obj).Result;
                return PartialView("_ViewRTS", data);
            }
            catch (Exception ex)
            {
                return Json("ViewRTS_Partial " + ex.Message);
            }
        }

        public JsonResult GetLastPO(long ritemid, long supplierid)
        {
            try
            {
                return Json(_irmchange.GetLastPO(ritemid, supplierid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetLastPO " + ex.Message);
            }
        }

        public JsonResult PutRTSApproved(long RTSID)
        {
            try
            {
                return Json(_irmchange.PutRTSApproved(RTSID).Result);
            }
            catch (Exception ex)
            {
                return Json("PutRTSApproved " + ex.Message);
            }
        }

        public JsonResult PutRTSDecline(long RTSID)
        {
            try
            {
                return Json(_irmchange.PutRTSDecline(RTSID).Result);
            }
            catch (Exception ex)
            {
                return Json("PutRTSDecline " + ex.Message);
            }
        }


        public ActionResult JWSummaryList()
        {
            try
            {
                _rmchangemodel = new IssueRMForChangeModel();
                _rmchangemodel.DateFrom = DateTime.Now.Date;
                _rmchangemodel.DateTo = DateTime.Now.Date;
                _rmchangemodel.BranchList = Helper.ConvertObjectToSelectList(_irmchange.GetBranchList().Result);
                _rmchangemodel.SupplierList = Helper.ConvertObjectToSelectList(_irmchange.GetSupplierList().Result);
                return View(_rmchangemodel);
            }
            catch (Exception ex)
            {
                return Json("JWSummaryList " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult JWSummaryList_Partial(IssueRMChangeSearch obj)
        {
            try
            {
                _rmchangemodel = new IssueRMForChangeModel();
                var result = _irmchange.GetIssueRMForChangeSummaryList(obj).Result;
                List<IssueRMForChangeItemModel> _listItemModel = new List<IssueRMForChangeItemModel>();
                IssueRMForChangeItemModel _oItemModel;
                List<IssueRMForChangeChildModel> _listIssueRMForChangeChildModel = new List<IssueRMForChangeChildModel>();
                IssueRMForChangeChildModel _oIssueRMForChangeChildModel;
                List<IssueRMForChangeMasterModel> _listMasterModel = new List<IssueRMForChangeMasterModel>();
                IssueRMForChangeMasterModel _oMasterModel;
                foreach (IssueRMforChangeMaster onerecord in result.IssueRMforChangeMaster)
                {
                    _oMasterModel = new IssueRMForChangeMasterModel();

                    _oMasterModel.IssueRMChangeNo = onerecord.IssueRMChangeNo;
                    _oMasterModel.IssueRMChangeDate = onerecord.IssueRMChangeDate;
                    _oMasterModel.IssueRMChangeID = onerecord.IssueRMChangeID;

                    foreach (ViewJWForGRN oneIssueRMForChangeMaste in result.OrderForJobWork.Where(x => x.IssueRMChangeID == onerecord.IssueRMChangeID))
                    {
                        _oItemModel = new IssueRMForChangeItemModel();
                        _oItemModel.BranchName = oneIssueRMForChangeMaste.BranchName;
                        _oItemModel.SupplierName = oneIssueRMForChangeMaste.SupplierName;
                        _oItemModel.Code = oneIssueRMForChangeMaste.Code;
                        _oItemModel.Name = oneIssueRMForChangeMaste.Full_Name;
                        _oItemModel.JWQty = oneIssueRMForChangeMaste.JWQty;
                        _oItemModel.Rate = oneIssueRMForChangeMaste.Rate;
                        _oItemModel.USName = oneIssueRMForChangeMaste.USName;
                        _oItemModel.Balance = oneIssueRMForChangeMaste.Balance;
                        _oItemModel.IssueRMChangeID = oneIssueRMForChangeMaste.IssueRMChangeID;
                        lock (_listItemModel)
                        {
                            _listItemModel.Add(_oItemModel);
                        }
                    }
                    _rmchangemodel.IssueRMForChangeItemModel = _listItemModel;

                    foreach (ViewIssueRMForChange oneprocess in result.IssueRawMaterial.Where(x => x.IssueRMChangeID == onerecord.IssueRMChangeID))
                    {
                        _oIssueRMForChangeChildModel = new IssueRMForChangeChildModel();
                        _oIssueRMForChangeChildModel.Code = oneprocess.Code;
                        _oIssueRMForChangeChildModel.Name = oneprocess.Name;
                        _oIssueRMForChangeChildModel.LotNo = oneprocess.LotNo;
                        _oIssueRMForChangeChildModel.RackNo = oneprocess.RackNo;
                        _oIssueRMForChangeChildModel.SupplierName = oneprocess.SupplierName;
                        _oIssueRMForChangeChildModel.IssueQty = oneprocess.IssueQty;
                        _oIssueRMForChangeChildModel.SQty = oneprocess.SQty;
                        _oIssueRMForChangeChildModel.USName = oneprocess.USName;
                        _oIssueRMForChangeChildModel.SUnit = oneprocess.SUnit;
                        _oIssueRMForChangeChildModel.IssueRMChangeID = oneprocess.IssueRMChangeID;
                        _oIssueRMForChangeChildModel.BalanceQtyF = oneprocess.IssueQty - oneprocess.ConsumeQtyF;
                        _oIssueRMForChangeChildModel.BalanceQtyS = oneprocess.SQty - oneprocess.ConsumeQtyS;
                        lock (_listIssueRMForChangeChildModel)
                        {
                            _listIssueRMForChangeChildModel.Add(_oIssueRMForChangeChildModel);
                        }
                    }
                    _rmchangemodel.IssueRMForChangeChildModel = _listIssueRMForChangeChildModel;
                    lock (_listMasterModel)
                    {
                        _listMasterModel.Add(_oMasterModel);
                    }
                }
                _rmchangemodel.IssueRMForChangeMasterModel = _listMasterModel;
                return View("_IssueRMChangeList", _rmchangemodel);

            }
            catch (Exception ex)
            {
                return Json("BalanceOrderForWP_Partial " + ex.Message);
            }
        }


        public ActionResult JWRMBalanceList(string IssueRMChangeNo)
        {
            try
            {
                _rmchangemodel = new IssueRMForChangeModel();
                _rmchangemodel.DateFrom = DateTime.Now.Date;
                _rmchangemodel.DateTo = DateTime.Now.Date;
                _rmchangemodel.BranchList = Helper.ConvertObjectToSelectList(_irmchange.GetBranchList().Result);
                _rmchangemodel.SupplierList = Helper.ConvertObjectToSelectList(_irmchange.GetSupplierList().Result);
                _rmchangemodel.IssueRMChangeNo= IssueRMChangeNo;
                return View(_rmchangemodel);
            }
            catch (Exception ex)
            {
                return Json("JWRMBalanceList " + ex.Message);
            }
        }
       
        [HttpPost]
        public ActionResult JWBalanceRMList_Partial(IssueRMChangeSearch obj)
        {
            try
            {
                //_rmchangemodel = new IssueRMForChangeModel();
                var result = _irmchange.GetIssueRMForChangeSummaryList(obj).Result;
                List<IssueRMForChangeChildModel> _listIssueRMForChangeChildModel = new List<IssueRMForChangeChildModel>();
                IssueRMForChangeChildModel _oIssueRMForChangeChildModel;
                foreach (ViewIssueRMForChange oneprocess in result.IssueRawMaterial)
                {
                    _oIssueRMForChangeChildModel = new IssueRMForChangeChildModel();
                    _oIssueRMForChangeChildModel.IssueRMChangeNo = oneprocess.IssueRMChangeNo;
                    _oIssueRMForChangeChildModel.IssueRMChangeDate = oneprocess.IssueRMChangeDate;
                    _oIssueRMForChangeChildModel.BranchName = oneprocess.BranchName;
                    _oIssueRMForChangeChildModel.SupplierName = oneprocess.SupplierName;
                    _oIssueRMForChangeChildModel.Code = oneprocess.Code;
                    _oIssueRMForChangeChildModel.Name = oneprocess.Name;
                    _oIssueRMForChangeChildModel.LotNo = oneprocess.LotNo;
                    _oIssueRMForChangeChildModel.RackNo = oneprocess.RackNo;
                    _oIssueRMForChangeChildModel.Rate = oneprocess.Rate;
                    _oIssueRMForChangeChildModel.Amount = oneprocess.Amount;
                    _oIssueRMForChangeChildModel.IssueQty = oneprocess.IssueQty;
                    _oIssueRMForChangeChildModel.SQty = oneprocess.SQty;
                    _oIssueRMForChangeChildModel.IssueAmount = oneprocess.IssueQty * oneprocess.Rate;
                    _oIssueRMForChangeChildModel.SAmount = oneprocess.SQty * oneprocess.Rate;
                    _oIssueRMForChangeChildModel.USName = oneprocess.USName;
                    _oIssueRMForChangeChildModel.SUnit = oneprocess.SUnit;
                    _oIssueRMForChangeChildModel.IssueRMChangeID = oneprocess.IssueRMChangeID;
                    _oIssueRMForChangeChildModel.BalanceQtyF = oneprocess.IssueQty - oneprocess.ConsumeQtyF;
                    _oIssueRMForChangeChildModel.BalanceQtyS = oneprocess.SQty - oneprocess.ConsumeQtyS;
                    _oIssueRMForChangeChildModel.BalanceAmountF = _oIssueRMForChangeChildModel.BalanceQtyF * oneprocess.Rate;
                    _oIssueRMForChangeChildModel.BalanceAmountS = _oIssueRMForChangeChildModel.BalanceQtyS * oneprocess.Rate;
                    _oIssueRMForChangeChildModel.Title = oneprocess.Title;
                    lock (_listIssueRMForChangeChildModel)
                    {
                        _listIssueRMForChangeChildModel.Add(_oIssueRMForChangeChildModel);
                    }
                }
                //_rmchangemodel.IssueRMForChangeChildModel = _listIssueRMForChangeChildModel;

                return PartialView("_JWRMBalanceList", _listIssueRMForChangeChildModel);

            }
            catch (Exception ex)
            {
                return Json("BalanceOrderForWP_Partial " + ex.Message);
            }
        }
        #endregion

    }
}
