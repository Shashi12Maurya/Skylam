using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.Issue.Models;
using ERP.Web.Areas.IssueRMForSample.Models;
using FastMember;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;

namespace ERP.Web.Areas.IssueRMForSample.Controllers
{
    [AuthLogin]
    [Area("IssueRMForSample")]
    public class IssueRMForSampleController : Controller
    {
        IssueRMForSampleModel _rmsamplemodel = new IssueRMForSampleModel();
        IHostingEnvironment _env;
        IIssueRMForSampleContract _irmsample;

        public IssueRMForSampleController(IHostingEnvironment env, IIssueRMForSampleContract irmsp)
        {
            _env = env;
            _irmsample = irmsp;
        }

        public ActionResult Create()
        {
            try
            {
                _rmsamplemodel = new IssueRMForSampleModel();
                _rmsamplemodel.CodeList = Helper.ConvertObjectToSelectList(_irmsample.GetSampleCode().Result);
                _rmsamplemodel.RMList = Helper.ConvertObjectToSelectList(_irmsample.GetRMList().Result);
                _rmsamplemodel.BranchList = Helper.ConvertObjectToSelectList(_irmsample.GetUserBranchList().Result);
                _rmsamplemodel.SupplierList = Helper.FillDropDownList_Empty();
                _rmsamplemodel.RackNoList = Helper.FillDropDownList_Empty();
                _rmsamplemodel.LotNoList = Helper.FillDropDownList_Empty();
                _rmsamplemodel.IssueRMSampleDate = DateTime.Now.Date;
                _rmsamplemodel.IssueRMSampleNo = _irmsample.GetIssueRMSampleNo().Result;
                return View(_rmsamplemodel);
            }
            catch (Exception ex)
            {
                return Json("Create " + ex.Message);
            }
        }
        public ActionResult List()
        {
            try
            {
                _rmsamplemodel = new IssueRMForSampleModel();

                _rmsamplemodel.SupplierList = Helper.ConvertObjectToSelectList(_irmsample.GetSupplierList().Result);

                _rmsamplemodel.DateFrom = DateTime.Now.Date;
                _rmsamplemodel.DateTo = DateTime.Now.Date;
                _rmsamplemodel.SessionList = Helper.ConvertObjectToSelectList_WithText(_irmsample.GetSessionYearList().Result);
                _rmsamplemodel.MonthList = Helper.ConvertObjectToSelectList(_irmsample.GetMonthList().Result);
                _rmsamplemodel.YearList = Helper.ConvertObjectToSelectList_WithText(_irmsample.GetYearList().Result);
                return View(_rmsamplemodel);
            }
            catch (Exception ex)
            {
                return Json("List " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadDataIssueRMForSample(StoreSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _irmsample.LoadDataIssueRMForSample(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("POList_Partial " + ex.Message);
            }
        }
        //public ActionResult _List(StoreSearch obj)
        //{
        //    try
        //    {
        //        List<ViewIssueRMForSampleMaster> _lstViewIssueRMSample = new List<ViewIssueRMForSampleMaster>();
        //        _lstViewIssueRMSample = _irmsample.GetIssueRMSampleList(obj).Result;
        //        return PartialView("_List", _lstViewIssueRMSample);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("IssueRMSampleList_Partial " + ex.Message);
        //    }
        //}
        public JsonResult GetSupplierList(long ritemid)
        {
            try
            {
                return Json(_irmsample.GetSupplierList(ritemid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetSupplierList " + ex.Message);
            }
        }
        public JsonResult GetRItemShow(long ritemid)
        {
            try
            {
                return Json(_irmsample.GetRItemShow(ritemid).Result);

            }
            catch (Exception ex)
            {
                return Json("GetRItemShow " + ex.Message);
            }
        }
        public JsonResult GetRackList()
        {
            try
            {
                return Json(_irmsample.GetRackList().Result);

            }
            catch (Exception ex)
            {
                return Json("GetRackList " + ex.Message);
            }
        }


        public JsonResult GetRackNoList(long suppid, long rmid)
        {
            try
            {
                return Json(_irmsample.GetRackNoList(suppid, rmid).Result);

            }
            catch (Exception ex)
            {
                return Json("GetRackNoList " + ex.Message);
            }
        }
        public JsonResult GetRMRackStock(long ritemid, long suppid, long rackid, string lotno)
        {
            try
            {
                return Json(_irmsample.GetRMRackStock(ritemid, suppid, rackid, lotno).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRMRackStock " + ex.Message);
            }
        }
        public JsonResult GetLotRMRate(long ritemid, long suppid, string lotno)
        {
            try
            {
                return Json(_irmsample.GetLotRMRate(ritemid, suppid, lotno).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRMRackStock " + ex.Message);
            }
        }
        public JsonResult GetBatch_LotNoFromRM_Supp_Rack(long ritemid, long suppid, long rackid)
        {
            try
            {
                return Json(_irmsample.GetBatch_LotNoFromRM_Supp_Rack(ritemid, suppid, rackid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetBatch_LotNoFromRM_Supp_Rack " + ex.Message);
            }
        }
        [HttpPost]
        public JsonResult SaveIssueRMForSample([FromBody] IssueRMForSampleModel _model)
        {
            try
            {
                bool status = false;
                IssueRMForSampleMaster sMaster = new IssueRMForSampleMaster();
                sMaster.IssueRMSampleMasterId = _irmsample.GetNewIssueRMSampleID().Result;
                sMaster.IssueRMSampleSerialNo = 0;
                sMaster.IssueRMSampleNo = "";
                sMaster.IssueRMSampleDate = _model.IssueRMSampleDate;
                sMaster.FitemId = _model.FitemId;
                sMaster.IssueRMSampleTo = _model.IssueRMSampleTo;
                sMaster.SessionYear = Helper.Create_Session();
                sMaster.UserId = HttpContext.Session.GetInt32("userid").Value;
                sMaster.EntryDate = DateTime.Now.Date;
                sMaster.BranchId = _model.BranchId;
                IssueRMForSampleChild _schild;
                List<IssueRMForSampleChild> icollection = new List<IssueRMForSampleChild>();
                long IssueRMSampleChildID = _irmsample.GetNewIssueRMSampleChildID().Result;
                for (int i = 0; i < _model.IssueRMForSampleChildModel.Count; i++)
                {
                    _schild = new IssueRMForSampleChild();
                    _schild.IssueRMSampleChildId = IssueRMSampleChildID;
                    _schild.IssueRMSampleMasterId = sMaster.IssueRMSampleMasterId;
                    _schild.RitemID = _model.IssueRMForSampleChildModel[i].RitemID;
                    _schild.RackID = _model.IssueRMForSampleChildModel[i].RackID;
                    _schild.SupplierID = _model.IssueRMForSampleChildModel[i].SupplierID;
                    _schild.LotNo = _model.IssueRMForSampleChildModel[i].LotNo;
                    _schild.IssueQty = _model.IssueRMForSampleChildModel[i].IssueQty;
                    _schild.IssueRate = _model.IssueRMForSampleChildModel[i].IssueRate;
                    _schild.Amount = _model.IssueRMForSampleChildModel[i].Amount;
                    _schild.Remark = _model.IssueRMForSampleChildModel[i].Remark;
                    _schild.SNo = i + 1;
                    lock (icollection)
                    {
                        icollection.Add(_schild);
                    }
                    IssueRMSampleChildID++;
                }
                sMaster.IssueRMForSampleChild = icollection;
                string result = _irmsample.Post(sMaster).Result;
                status = true;
                return Json(new { status = status });
            }
            catch (Exception ex)
            {
                return Json("SaveIssueRMForSample " + ex.Message);
            }
        }
        public ActionResult IssueRMSamplePrint(int id)
        {
            try
            {
                ReportClass rptH = new ReportClass();
                IEnumerable<ViewIssueRMForSampleMaster> data = _irmsample.GetIssueRMSamplePrint(id).Result;
                DataTable table = new DataTable();
                table.TableName = "ViewIssueRMForSampleMaster";
                using (var reader = ObjectReader.Create(data))
                {
                    table.Load(reader);
                }

                table.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewIssueRMForSampleMaster.xml"), XmlWriteMode.WriteSchema);
                rptH.FileName = Path.Combine(_env.WebRootPath, "crystal/rpt/RPTIssueRMForSample.rpt");

                rptH.Load();
                rptH.SetDataSource(table);
                Stream stream = rptH.ExportToStream(ExportFormatType.PortableDocFormat);
                return File(stream, "application/pdf");
            }
            catch (Exception ex)
            {
                return Json("IssueRMForSample " + ex.Message);
            }
        }
        public ActionResult Delete(int id)
        {
            try
            {
                string result = _irmsample.Delete(id).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("List" + ex.Message);
            }
        }
        public ActionResult IssueRMList()
        {
            try
            {
                _rmsamplemodel = new IssueRMForSampleModel();
                _rmsamplemodel.SizeList = Helper.FillDropDownList_Empty();
                _rmsamplemodel.CodeList = Helper.ConvertObjectToSelectList(_irmsample.GetSampleCode().Result);
                return View(_rmsamplemodel);
            }
            catch (Exception ex)
            {
                return Json("IssueRMList " + ex.Message);
            }
        }

        //public ActionResult IssueRMList_Partial(long id)
        //{
        //    try
        //    {
        //        List<ViewSampleRMForMaterialAnalysis> _lstViewIssueRMSample = new List<ViewSampleRMForMaterialAnalysis>();
        //        _lstViewIssueRMSample = _irmsample.GetIssueRMSample(id).Result;
        //        return PartialView("_IssueRMList", _lstViewIssueRMSample);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("IssueRMList_Partial " + ex.Message);
        //    }
        //}

        public ActionResult IssueRMList_Partial(long id, int checkable)
        {
            try
            {

                List<ViewSampleRMForMaterialAnalysis> _lstViewIssueRMSample = new List<ViewSampleRMForMaterialAnalysis>();
                HttpContext.Session.SetInt32("checkable", checkable);
                _lstViewIssueRMSample = _irmsample.GetIssueRMSample(id).Result;
                return PartialView("_IssueRMList", _lstViewIssueRMSample);
            }
            catch (Exception ex)
            {
                return Json("IssueRMList_Partial " + ex.Message);
            }
        }

        public ActionResult IssueRMListPrint(long FitemId)
        {
            try
            {
                ReportClass rptH = new ReportClass();
                IEnumerable<ViewIssueRMForSampleMaster> data = _irmsample.GetIssueRMSampleprint(FitemId).Result;
                DataTable table = new DataTable();
                table.TableName = "ViewIssueRMForSampleMaster";
                using (var reader = ObjectReader.Create(data))
                {
                    table.Load(reader);
                }

                table.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewIssueRMForSampleMaster.xml"), XmlWriteMode.WriteSchema);
                rptH.FileName = Path.Combine(_env.WebRootPath, "crystal/rpt/RPTIssueRMForSample.rpt");

                rptH.Load();
                rptH.SetDataSource(table);
                Stream stream = rptH.ExportToStream(ExportFormatType.PortableDocFormat);
                return File(stream, "application/pdf");
            }
            catch (Exception ex)
            {
                return Json("RMIssuePrint " + ex.Message);
            }
        }

        public JsonResult CheckSampleCostingId(long FitemId)
        {
            try
            {
                return Json(_irmsample.CheckSampleCostingId(FitemId).Result);
            }
            catch (Exception ex)
            {
                return Json("CheckSampleCostingId " + ex.Message);
            }
        }
        public JsonResult GetSampleSizeList(long FitemId)
        {
            try
            {
                return Json(_irmsample.GetSampleSizeList(FitemId).Result);
            }
            catch (Exception ex)
            {
                return Json("GetSampleSizeList " + ex.Message);
            }
        }
        [HttpPost]
        public JsonResult IssueRMForSampleReturn([FromBody] IssueRMForSampleModel _model)
        {
            try
            {
                IssueRMForSampleReturn _sreturn = new IssueRMForSampleReturn();
                _sreturn.IssueRMForSampleReturnID = 0;
                _sreturn.IssueRMSampleChildId = _model.IssueRMSampleChildId;
                _sreturn.UserID = HttpContext.Session.GetInt32("userid").Value;
                _sreturn.ReturnDate = DateTime.Now.Date;
                _sreturn.FitemID = _model.FitemId;
                _sreturn.RitemID = _model.RitemID;
                _sreturn.RackID = _model.RackID;
                _sreturn.SupplierID = _model.SupplierID;
                _sreturn.LotNo = _model.LotNo;
                _sreturn.Quantity = _model.IssueQty;
                _sreturn.Rate = _model.IssueRate;
                _sreturn.Amount = _model.Amount;
                _sreturn.ReturnQty = _model.ReturnQty;
                _sreturn.Unit = _model.Unit;

                string result = _irmsample.PostIssueRMForSampleReturn(_sreturn).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("SaveIssueRMForSample " + ex.Message);
            }
        }
        public ActionResult ReturnIssueRMList()
        {
            try
            {
                _rmsamplemodel = new IssueRMForSampleModel();
                _rmsamplemodel.SupplierList = Helper.ConvertObjectToSelectList(_irmsample.GetSupplierList().Result);
                _rmsamplemodel.CodeList = Helper.ConvertObjectToSelectList(_irmsample.GetSampleCode().Result);
                _rmsamplemodel.DateFrom = DateTime.Now.Date;
                _rmsamplemodel.DateTo = DateTime.Now.Date;
                _rmsamplemodel.MonthList = Helper.ConvertObjectToSelectList(_irmsample.GetMonthList().Result);
                _rmsamplemodel.YearList = Helper.ConvertObjectToSelectList_WithText(_irmsample.GetYearList().Result);
                return View(_rmsamplemodel);
            }
            catch (Exception ex)
            {
                return Json("ReturnIssueRMList " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadDataIssueRMSampleReturn(StoreSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _irmsample.LoadDataIssueRMSampleReturn(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("LoadDataIssueRMSampleReturn " + ex.Message);
            }
        }
        //public ActionResult IssueRMSampleReturnList_Partial(StoreSearch obj)
        //{
        //    try
        //    {
        //        List<ViewIssueRMForSampleReturn> _lstViewIssueRMSampleReturn = new List<ViewIssueRMForSampleReturn>();
        //        _lstViewIssueRMSampleReturn = _irmsample.GetIssueRMSampleReturnList(obj).Result;
        //        return PartialView("_ReturnIssueRMList", _lstViewIssueRMSampleReturn);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("IssueRMSampleReturnList_Partial " + ex.Message);
        //    }
        //}
        public ActionResult GetRMRackStockDetails(long ritemid)
        {
            try
            {
                List<ViewRMStockRackWise> _vRmStockRackWise = new List<ViewRMStockRackWise>();
                _vRmStockRackWise = _irmsample.GetViewRawMateriaStockRackWise(ritemid).Result;
                List<IssueRMModel> listissuerm = new List<IssueRMModel>();
                IssueRMModel issuerm;

                for (int i = 0; i < _vRmStockRackWise.Count; i++)
                {
                    issuerm = new IssueRMModel();
                    issuerm.RItemID = _vRmStockRackWise[i].RItem_Id;
                    issuerm.SupplierId = _vRmStockRackWise[i].SupplierId;
                    issuerm.SupplierName = _vRmStockRackWise[i].SupplierName;
                    issuerm.LotNo = _vRmStockRackWise[i].LotNo;
                    issuerm.RackId = _vRmStockRackWise[i].RackId;
                    issuerm.RackNo = _vRmStockRackWise[i].RackNo;
                    issuerm.CurrentStock = _vRmStockRackWise[i].CurrentStock;
                    issuerm.Rate = _vRmStockRackWise[i].Rate;
                    issuerm.CostUnitSName = _vRmStockRackWise[i].CostUnitSName;
                    issuerm.StoreId = _vRmStockRackWise[i].StoreId;
                    issuerm.StoreName = _vRmStockRackWise[i].StoreName;
                    issuerm.BranchId = _vRmStockRackWise[i].BranchId;
                    issuerm.BranchCode = _vRmStockRackWise[i].BranchCode;
                    lock (listissuerm)
                    {
                        listissuerm.Add(issuerm);
                    }
                }
                IssueModel _issuemodel = new IssueModel();
                _issuemodel.IssueRMModel = listissuerm;
                return View("_RMRackStockIssue", _issuemodel);
            }
            catch (Exception ex)
            {
                return Json("GetRMRackStockDetails " + ex.Message);
            }
        }
    }

}
