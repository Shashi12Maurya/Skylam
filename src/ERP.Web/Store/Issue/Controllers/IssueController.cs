using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.Issue.Models;
using FastMember;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;

namespace ERP.Web.Areas.Issue.Controllers
{
    [AuthLogin]
    [Area("Issue")]
    public class IssueController : Controller
    {
        IssueModel _issuemodel = new IssueModel();
        IHostingEnvironment _env;
        IIssueContract _iissue;

        public IssueController(IHostingEnvironment env, IIssueContract iissue)
        {
            _env = env;
            _iissue = iissue;
        }

        public ActionResult IssueRMWPList()
        {
            try
            {
                _issuemodel = new IssueModel();
                _issuemodel.RMCategoryList = Helper.ConvertObjectToSelectList(_iissue.GetRMCategoryList().Result);
                _issuemodel.RMSubCategoryList = Helper.FillDropDownList_Empty();
                _issuemodel.IssueTypeList = Helper.FillDropDownList_IssueTypeList();
                _issuemodel.ContractorList = Helper.ConvertObjectToSelectList(_iissue.GetContractorList().Result);
                _issuemodel.SupplierList = Helper.ConvertObjectToSelectList(_iissue.GetSupplierList().Result);

                _issuemodel.DateFrom = DateTime.Now.Date;
                _issuemodel.DateTo = DateTime.Now.Date;
                _issuemodel.SessionList = Helper.ConvertObjectToSelectList_WithText(_iissue.GetSessionYearList().Result);
                _issuemodel.MonthList = Helper.ConvertObjectToSelectList(_iissue.GetMonthList().Result);
                _issuemodel.YearList = Helper.ConvertObjectToSelectList_WithText(_iissue.GetYearList().Result);
                return View(_issuemodel);
            }
            catch (Exception ex)
            {
                return Json("IssueRMWPList " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadData(StoreSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _iissue.LoadIssue(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("POList_Partial " + ex.Message);
            }
        }
        //public ActionResult IssueRMWPList_Partial(StoreSearch obj)
        //{
        //    try
        //    {
        //        List<ViewIssueRMWP> _lstViewIssueRMWP = new List<ViewIssueRMWP>();
        //        _lstViewIssueRMWP = _iissue.GetList(obj).Result;
        //        return PartialView("_IssueRMWPList", _lstViewIssueRMWP);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("IssueRMWPList_Partial " + ex.Message);
        //    }
        //}
        public JsonResult GetPRRecvNoWithProcessList(long planid)
        {
            try
            {
                return Json(_iissue.GetPRRecvNoWithProcessList(planid).Result);

            }
            catch (Exception ex)
            {
                return Json("GetPRRecvNoWithProcessList " + ex.Message);
            }
        }
        public ActionResult CreateIssueRMWP()
        {
            try
            {
                _issuemodel = new IssueModel();
                _issuemodel.IssueNo = _iissue.GetNewIssueNO().Result;
                _issuemodel.IssueSNo = _iissue.GetNewIssueSerial().Result;
                _issuemodel.IssueDate = DateTime.Now.Date;
                _issuemodel.PlanNoList = Helper.ConvertObjectToSelectList(_iissue.GetPlanNoList().Result);
                _issuemodel.BranchList = Helper.ConvertObjectToSelectList(_iissue.GetUserBranchList().Result);
                _issuemodel.SupplierList = Helper.FillDropDownList_Empty();
                _issuemodel.RackList = Helper.FillDropDownList_Empty();
                _issuemodel.LotNoList = Helper.FillDropDownList_Empty();
                _issuemodel.PRRecvNoWithProcessList = Helper.FillDropDownList_Empty();
                _issuemodel.ExtraIssueReasonList = Helper.ConvertObjectToSelectList(_iissue.GetExtraIssueReasonList().Result);
                _issuemodel.WPRequisitionNoList = Helper.FillDropDownList_Empty();
                return View(_issuemodel);
            }
            catch (Exception ex)
            {
                return Json("CreateIssueRMWP " + ex.Message);
            }
        }

        public ActionResult GetWorkPlanRMDetails(long planid)
        {
            try
            {
                List<ViewWorkPlanBOM> listVworkplan = new List<ViewWorkPlanBOM>();
                listVworkplan = _iissue.GetWorkPlanRMDetails(planid).Result;

                List<IssueRMModel> listissuerm = new List<IssueRMModel>();
                IssueRMModel issuerm;

                for (int i = 0; i < listVworkplan.Count; i++)
                {
                    issuerm = new IssueRMModel();
                    issuerm.RMCode = listVworkplan[i].Code;
                    issuerm.Full_Name = listVworkplan[i].Full_Name;
                    //issuerm.Full_Name = listVworkplan[i].CategoryName + ">" + listVworkplan[i].SubCategoryName + ">" + listVworkplan[i].Full_Name;
                    //orderbomsum.RequiredQtyUnit = _orderBomsum[i].Required + " " + _orderBomsum[i].CostUnit;
                    issuerm.RequiredQty = listVworkplan[i].Required;
                    issuerm.ReserveQty = listVworkplan[i].ReserveQty;
                    issuerm.CostUnitSName = listVworkplan[i].CostUnitSName;
                    issuerm.RItemID = listVworkplan[i].RItemID;
                    issuerm.Title = listVworkplan[i].Title;
                    issuerm.IssueQty = listVworkplan[i].IssueQty;
                    issuerm.RMStock = listVworkplan[i].RMStock;
                    issuerm.ScrapUsesQty = listVworkplan[i].ScrapUsesQty;
                    issuerm.BalanceQty = listVworkplan[i].Required - listVworkplan[i].IssueQty - listVworkplan[i].ScrapUsesQty;
                    lock (listissuerm)
                    {
                        listissuerm.Add(issuerm);
                    }
                }

                IssueModel _issuemodel = new IssueModel();
                _issuemodel.IssueRMModel = listissuerm;
                return PartialView("_IssueRMWP", _issuemodel);
            }
            catch (Exception ex)
            {
                return Json("GetWorkPlanRMDetails " + ex.Message);
            }
        }

        public ActionResult GetRequiredqtydetail(long planid, long rmid)
        {
            try
            {
                var data = _iissue.GetRequiredQtyDetail(planid, rmid).Result;
                return PartialView("_RequiredQtyDetail", data);
            }
            catch (Exception ex)
            {
                return Json("RequiredQtyDetail_Partial " + ex.Message);
            }
        }

        public ActionResult ActualVsConsumption()
        {
            try
            {
                _issuemodel = new IssueModel();
                _issuemodel.PlanNoList = Helper.ConvertObjectToSelectList(_iissue.GetPlanNoList().Result);
                return View(_issuemodel);
            }
            catch (Exception ex)
            {
                return Json("CreateIssueRMWP " + ex.Message);
            }
        }

        public ActionResult _ActualVsConsumption(long planid)
        {
            try
            {
                List<ViewWorkPlanBOM> listVworkplan = new List<ViewWorkPlanBOM>();
                listVworkplan = _iissue.GetWorkPlanRMDetails(planid).Result;

                List<IssueRMModel> listissuerm = new List<IssueRMModel>();
                IssueRMModel issuerm;

                for (int i = 0; i < listVworkplan.Count; i++)
                {
                    issuerm = new IssueRMModel();
                    issuerm.RMCode = listVworkplan[i].Code;
                    issuerm.Full_Name = listVworkplan[i].Full_Name;
                    //issuerm.Full_Name = listVworkplan[i].CategoryName + ">" + listVworkplan[i].SubCategoryName + ">" + listVworkplan[i].Full_Name;
                    //orderbomsum.RequiredQtyUnit = _orderBomsum[i].Required + " " + _orderBomsum[i].CostUnit;
                    issuerm.RequiredQty = listVworkplan[i].Required;
                    issuerm.ReserveQty = listVworkplan[i].ReserveQty;
                    issuerm.CostUnitSName = listVworkplan[i].CostUnitSName;
                    issuerm.RItemID = listVworkplan[i].RItemID;
                    issuerm.Title = listVworkplan[i].Title;
                    issuerm.IssueQty = listVworkplan[i].IssueQty;
                    issuerm.RMStock = listVworkplan[i].RMStock;
                    issuerm.BalanceQty = listVworkplan[i].Required - listVworkplan[i].IssueQty;
                    issuerm.RMCAmount = listVworkplan[i].RMCAmount * listVworkplan[i].Required;
                    issuerm.IssueAmount = listVworkplan[i].IssueAmount;
                    lock (listissuerm)
                    {
                        listissuerm.Add(issuerm);
                    }
                }

                IssueModel _issuemodel = new IssueModel();
                _issuemodel.IssueRMModel = listissuerm;
                return PartialView("_ActualVsConsumption", _issuemodel);
            }
            catch (Exception ex)
            {
                return Json("GetWorkPlanRMDetails " + ex.Message);
            }
        }

        public JsonResult GetSupplierListFromRM(long rmid)
        {
            try
            {
                return Json(_iissue.GetSupplierListFromRM(rmid).Result);

            }
            catch (Exception ex)
            {
                return Json("GetSupplierListFromRM " + ex.Message);
            }
        }

        public JsonResult GetRackListFromRitemNSupplierid(long ritemid, long supplierid)
        {
            try
            {
                return Json(_iissue.GetRackListFromRitemNSupplierid(ritemid, supplierid).Result);

            }
            catch (Exception ex)
            {
                return Json("GetRackListFromRitemNSupplierid " + ex.Message);
            }
        }

        public JsonResult GetRItemShow(long ritemid)
        {
            try
            {
                return Json(_iissue.GetRItemShow(ritemid).Result);

            }
            catch (Exception ex)
            {
                return Json("GetRItemShow " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult SaveIssueRMWP([FromBody] IssueModel IssueM)
        {
            try
            {
                IssueMaster IssueMaster = new IssueMaster();

                IssueMaster.IssueID = _iissue.GetNewIssueMasterID().Result;

                IssueMaster.BranchId = IssueM.BranchId;
                //IssueMaster.IssueSNo = _iissue.GetNewIssueSerial().Result;

                //IssueMaster.IssueNo = IssueM.IssueNo;
                //IssueMaster.IssueSNo = IssueM.IssueSNo;
                IssueMaster.IssueDate = IssueM.IssueDate;

                IssueMaster.PlanId = IssueM.PlanId;
                IssueMaster.IssueBy = IssueM.IssueBy;
                IssueMaster.ReceiveBy = IssueM.ReceiveBy; //"-";
                IssueMaster.ExtraIssue = 0; //IssueM.ExtraIssue; 
                IssueMaster.Comments = IssueM.Comments; //"-";
                IssueMaster.PCKIssue = 0; //IssueM.PCKIssue;

                IssueMaster.PRMasterId = IssueM.PRMasterId;
                IssueMaster.PRNo = IssueM.PRNo;
                IssueMaster.ProcessName = IssueM.ProcessName;
                IssueMaster.WPRequisitionId = IssueM.WPRequisitionId;


                IssueMaster.SessionYear = Helper.Create_Sort_Session();
                IssueMaster.UserID = HttpContext.Session.GetInt32("userid").Value;

                IssueChild _issuechild;
                List<IssueChild> icollection = new List<IssueChild>();
                long IssueChildID = _iissue.GetNewIssueChildID().Result;
                int sno = 1;
                for (int i = 0; i < IssueM.IssueChildModel.Count; i++)
                {
                    _issuechild = new IssueChild();
                    _issuechild.IssueChildID = IssueChildID;
                    _issuechild.IssueID = IssueMaster.IssueID;
                    _issuechild.IssueQty = IssueM.IssueChildModel[i].IssueQty;
                    _issuechild.ReqQty = IssueM.IssueChildModel[i].ReqQty;

                    _issuechild.RitemId = IssueM.IssueChildModel[i].RitemId;
                    _issuechild.RackId = IssueM.IssueChildModel[i].RackId;
                    _issuechild.SupplierId = IssueM.IssueChildModel[i].SupplierId;
                    _issuechild.Side = IssueM.IssueChildModel[i].IssueSide;
                    _issuechild.LotNo = IssueM.IssueChildModel[i].LotNo;
                    _issuechild.Rate = IssueM.IssueChildModel[i].Rate;
                    _issuechild.Amount = IssueM.IssueChildModel[i].Amount;
                    _issuechild.IssueType = IssueM.IssueChildModel[i].IssueType;
                    _issuechild.IssueReason = IssueM.IssueChildModel[i].IssueReason;
                    _issuechild.PRMasterId = IssueM.IssueChildModel[i].PRMasterId;
                    _issuechild.SNo = sno;
                    lock (icollection)
                    {
                        icollection.Add(_issuechild);
                    }
                    IssueChildID++;
                    sno++;
                }
                IssueMaster.IssueChild = icollection;
                string result = _iissue.Post(IssueMaster).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("SaveIssueRMWP " + ex.Message);
            }
        }

        public JsonResult PutIssueStatus(long issueid)
        {
            try
            {
                return Json(_iissue.PutIssueStatus(issueid).Result);

            }
            catch (Exception ex)
            {
                return Json("PutIssueStatus " + ex.Message);
            }
        }

        public ActionResult GetWorkPlanDetails(long planid)
        {
            try
            {
                List<ViewWorkPlanChild> _workplandetails = new List<ViewWorkPlanChild>();
                _workplandetails = _iissue.GetWorkPlanDetails(planid).Result;
                return PartialView("_WPItemList", _workplandetails);
            }
            catch (Exception ex)
            {
                return Json("GetWorkPlanDetails " + ex.Message);
            }
        }

        public JsonResult GetViewWorkPlan(long planid)
        {
            try
            {
                return Json(_iissue.GetViewWorkPlan(planid).Result);

            }
            catch (Exception ex)
            {
                return Json("GetViewWorkPlan " + ex.Message);
            }
        }

        public ActionResult RMIssuePrint(int id)
        {
            try
            {
                ReportClass rptH = new ReportClass();
                IEnumerable<ViewIssueRMWP> data = _iissue.GetRMIssuePrint(id).Result;
                DataTable table = new DataTable();
                table.TableName = "ViewIssueRMWP";
                using (var reader = ObjectReader.Create(data))
                {
                    table.Load(reader);
                }

                table.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewIssueRMWP.xml"), XmlWriteMode.WriteSchema);
                rptH.FileName = Path.Combine(_env.WebRootPath, "crystal/rpt/RMIssue.rpt");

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

        public ActionResult ReturnRMWP()
        {
            try
            {
                _issuemodel = new IssueModel();
                _issuemodel.IssueNo = "R";
                _issuemodel.IssueSNo = 1;
                _issuemodel.IssueDate = DateTime.Now.Date;
                _issuemodel.PlanNoList = Helper.ConvertObjectToSelectList(_iissue.GetPlanNoList().Result);
                _issuemodel.SupplierList = Helper.FillDropDownList_Empty();
                _issuemodel.RackList = Helper.FillDropDownList_Empty();
                _issuemodel.LotNoList = Helper.FillDropDownList_Empty();
                _issuemodel.BranchList = Helper.ConvertObjectToSelectList(_iissue.GetUserBranchList().Result);
                return View(_issuemodel);
            }
            catch (Exception ex)
            {
                return Json("ReturnRMWP " + ex.Message);
            }
        }

        public ActionResult ReturnRMDetails(long planid)
        {
            try
            {
                List<ViewWorkPlanBOM> listVworkplan = new List<ViewWorkPlanBOM>();
                listVworkplan = _iissue.GetWorkPlanRMDetails(planid).Result;
                return PartialView("_ReturnRMWP", listVworkplan);
            }
            catch (Exception ex)
            {
                return Json("ReturnRMDetails " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult SaveReturnRMWP([FromBody] ReturnRMWP _return)
        {
            try
            {
                string result = "";
                _return.ReturnRMWPID = _iissue.GetNewReturnID().Result;
                _return.ReturnDate = DateTime.Now.Date;
                _return.Comments = "-";
                result = _iissue.PostReturn(_return).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("SaveReturnRMWP " + ex.Message);
            }
        }

        //public ActionResult ReturnRMWPList()
        //{
        //    return View();
        //}

        //public ActionResult ReturnRMWP_PartialList(string search)
        //{
        //    try
        //    {
        //        return View("_ReturnRMWPList", _iissue.GetReturnRMWP(search).Result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(ex.Message);
        //    }
        //}

        public ActionResult ReturnRMWPList()
        {
            try
            {
                _issuemodel = new IssueModel();
                _issuemodel.RMCategoryList = Helper.ConvertObjectToSelectList(_iissue.GetRMCategoryList().Result);
                _issuemodel.RMSubCategoryList = Helper.FillDropDownList_Empty();

                //_issuemodel.ContractorList = Helper.ConvertObjectToSelectList(_iissue.GetContractorList().Result);
                _issuemodel.SupplierList = Helper.ConvertObjectToSelectList(_iissue.GetSupplierList().Result);

                _issuemodel.DateFrom = DateTime.Now.Date;
                _issuemodel.DateTo = DateTime.Now.Date;
                _issuemodel.SessionList = Helper.ConvertObjectToSelectList_WithText(_iissue.GetSessionYearList().Result);
                _issuemodel.MonthList = Helper.ConvertObjectToSelectList(_iissue.GetMonthList().Result);
                _issuemodel.YearList = Helper.ConvertObjectToSelectList_WithText(_iissue.GetYearList().Result);
                return View(_issuemodel);
            }
            catch (Exception ex)
            {
                return Json("ReturnRMWPList " + ex.Message);
            }
        }
        [HttpPost]
        public ActionResult LoadDataReturnRMWP(StoreSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _iissue.LoadIssueReturnRMWP(_Obj).Result;
                return Json(new{result.recordsFiltered,result.recordsTotal,result.data });
            }
            catch (Exception ex)
            {
                return Json("POList_Partial " + ex.Message);
            }
        }
        //public ActionResult ReturnRMWP_PartialList(StoreSearch obj)
        //{
        //    try
        //    {
        //        var data = _iissue.GetReturnRMWP(obj).Result;
        //        return PartialView("_ReturnRMWPList", data);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("ReturnRMWP_PartialList " + ex.Message);
        //    }
        //}

        public JsonResult GetRackNoList(long ritemid, long supplierid)
        {
            try
            {
                return Json(_iissue.GetRackNoList(ritemid, supplierid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRackNoList " + ex.Message);
            }
        }

        public JsonResult GetRMRackStock(long ritemid, long suppid, long rackid, long branchid, string lotno)
        {
            try
            {
                return Json(_iissue.GetRMRackStock(ritemid, suppid, rackid, branchid, lotno).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRMRackStock " + ex.Message);
            }
        }

        //public JsonResult GetRMRackStockFromBatchLotNo(long rowidlotid)
        //{
        //    try
        //    {
        //        return Json(_iissue.GetRMRackStockFromBatchLotNo(rowidlotid).Result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("GetRMRackStockFromBatchLotNo " + ex.Message);
        //    }
        //}

        public JsonResult GetLotRMRate(long rmid, long suppid, string lotno)
        {
            try
            {
                return Json(_iissue.GetLotRMRate(rmid, suppid, lotno).Result);
            }
            catch (Exception ex)
            {
                return Json("GetLotRMRate " + ex.Message);
            }
        }

        public JsonResult GetBatch_LotNoFromRM_Supp_Rack(long ritemid, long suppid, long rackid)
        {
            try
            {
                return Json(_iissue.GetBatch_LotNoFromRM_Supp_Rack(ritemid, suppid, rackid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetBatch_LotNoFromRM_Supp_Rack " + ex.Message);
            }
        }
        public JsonResult GetRMLotStock(long ritemid, long suppid, long rackid, string lotno)
        {
            try
            {
                return Json(_iissue.GetRMLotStock(ritemid, suppid, rackid, lotno).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRMRackStock " + ex.Message);
            }
        }

        #region Request RawMaterial
        //public ActionResult RequestRM()
        //{
        //    try
        //    {
        //        _issuemodel = new IssueModel();
        //        _issuemodel.RMCategoryList = Helper.ConvertObjectToSelectList(_iissue.GetRMCategoryList().Result);
        //        _issuemodel.RMSubCategoryList = Helper.FillDropDownList_Empty();
        //        _issuemodel.RMList = Helper.FillDropDownList_Empty();
        //        _issuemodel.ReqForList = Helper.FillDropDownList_ReqFor();
        //        _issuemodel.ReqRMDate = DateTime.Now.Date;
        //        _issuemodel.ReqFor = 2;
        //        _issuemodel.ReqRMNo = _iissue.GetNewReqRMNo().Result;
        //        _issuemodel.DepartmentList = Helper.ConvertObjectToSelectList(_iissue.GetDepartmentList().Result);
        //        return View(_issuemodel);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("RequestRM " + ex.Message);
        //    }
        //}

        public ActionResult RequestRM()
        {
            try
            {
                _issuemodel = new IssueModel();
                //_issuemodel.RMCategoryList = Helper.ConvertObjectToSelectList(_iissue.GetRMCategoryList().Result);
                //_issuemodel.RMSubCategoryList = Helper.FillDropDownList_Empty();
                _issuemodel.RMList = Helper.ConvertObjectToSelectList(_iissue.GetReqRMList().Result);
                _issuemodel.ReqForList = Helper.FillDropDownList_ReqFor();
                _issuemodel.ReqRMDate = DateTime.Now.Date;
                _issuemodel.ReqFor = 2;
                _issuemodel.ReqRMNo = _iissue.GetNewReqRMNo().Result;
                _issuemodel.DepartmentList = Helper.ConvertObjectToSelectList(_iissue.GetDepartmentList().Result);
                return View(_issuemodel);
            }
            catch (Exception ex)
            {
                return Json("RequestRM " + ex.Message);
            }
        }

        public JsonResult GetRMSubCategoryList(long rmcatid)
        {
            try
            {
                return Json(_iissue.GetRMSubCategoryList(rmcatid).Result);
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
                return Json(_iissue.GetRMList(rmscatid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRMList " + ex.Message);
            }
        }

        public JsonResult GetRitemDetails(long ritemid)
        {
            try
            {
                return Json(_iissue.GetRitemDetails(ritemid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRitemDetails " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult PostRequestRM([FromBody] IssueModel IssueM)
        {
            try
            {
                RequestRM ReqRM = new RequestRM();
                ReqRM.ReqRMId = IssueM.ReqRMID;
                ReqRM.ReqRMSNo = IssueM.ReqRMSNo;
                ReqRM.ReqRMNo = IssueM.ReqRMNo;
                ReqRM.ReqRMFor = IssueM.ReqFor;
                ReqRM.DepartmentId = IssueM.DepartmentId;
                ReqRM.ReqRMDate = IssueM.ReqRMDate;
                ReqRM.ReqRMRemark = IssueM.ReqRMRemark;
                ReqRM.SessionYear = Helper.Create_Sort_Session();
                ReqRM.UserId = HttpContext.Session.GetInt32("userid").Value;
                ReqRM.ReqRMStatus = 0;

                RequestRMChild _child;
                List<RequestRMChild> icollection = new List<RequestRMChild>();
                for (int i = 0; i < IssueM.IssueChildModel.Count; i++)
                {
                    _child = new RequestRMChild();
                    _child.ReqRMChildId = 0;
                    _child.ReqRMId = ReqRM.ReqRMId;
                    _child.RitemId = IssueM.IssueChildModel[i].RitemId;
                    _child.ReqQty = IssueM.IssueChildModel[i].ReqQty;
                    _child.ReqSide = 0;
                    _child.SNo = i + 1;
                    _child.Unit = IssueM.IssueChildModel[i].Unit;
                    _child.RMRemark = IssueM.IssueChildModel[i].RMRemark;
                    lock (icollection)
                    {
                        icollection.Add(_child);
                    }
                }
                ReqRM.RequestRMChild = icollection;
                string result = "";
                if (ReqRM.ReqRMId > 0)
                {
                    result = _iissue.PutRequestRM(ReqRM).Result;
                }
                else
                {
                    result = _iissue.PostRequestRM(ReqRM).Result;
                }
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("PostRequestRM " + ex.Message);
            }
        }

        public ActionResult EditRequestRM(long id)
        {
            try
            {
                _issuemodel = new IssueModel();
                _issuemodel.RMList = Helper.ConvertObjectToSelectList(_iissue.GetReqRMList().Result);
                _issuemodel.ReqForList = Helper.FillDropDownList_ReqFor();
                _issuemodel.DepartmentList = Helper.ConvertObjectToSelectList(_iissue.GetDepartmentList().Result);
                List<ViewRequestRM> icollection = new List<ViewRequestRM>();
                List<IssueChildModel> iiisuechildlist = new List<IssueChildModel>();
                icollection = _iissue.GetReqRMRecord(id).Result;
                IssueChildModel issuechild;
                for (int i = 0; i < icollection.Count; i++)
                {
                    issuechild = new IssueChildModel();
                    issuechild.RitemId = icollection[i].RitemId;
                    issuechild.RMRemark = icollection[i].RMRemark;
                    issuechild.ReqQty = icollection[i].ReqQty;
                    issuechild.Unit = icollection[i].Unit;
                    lock (iiisuechildlist)
                    {
                        iiisuechildlist.Add(issuechild);
                    }
                    _issuemodel.ReqRMDate = icollection[0].ReqRMDate;
                    _issuemodel.ReqRMNo = icollection[0].ReqRMNo;
                    _issuemodel.ReqFor = icollection[0].ReqRMFor;
                    _issuemodel.DepartmentId = icollection[0].DepartmentId;
                    _issuemodel.ReqRMRemark = icollection[0].ReqRMRemark;
                    _issuemodel.ReqRMID = icollection[0].ReqRMID;
                    _issuemodel.ReqRMSNo = icollection[0].ReqRMSNo;
                }
                _issuemodel.IssueChildModel = iiisuechildlist;
                return PartialView("RequestRM", _issuemodel);
            }
            catch (Exception ex)
            {
                return Json("_NewMaterial " + ex.Message);
            }
        }

        //public JsonResult PostRequestRM([FromBody]IssueModel IssueM)
        //{
        //    try
        //    {
        //        RequestRM ReqRM = new RequestRM();
        //        ReqRM.ReqRMId = 0;
        //        ReqRM.ReqRMSNo = 0;
        //        ReqRM.ReqRMNo = "";
        //        ReqRM.ReqRMFor = IssueM.ReqFor;
        //        ReqRM.DepartmentId = IssueM.DepartmentId;
        //        ReqRM.ReqRMDate = IssueM.ReqRMDate;
        //        ReqRM.ReqRMRemark = IssueM.ReqRMRemark;
        //        ReqRM.SessionYear = Helper.Create_Sort_Session();
        //        ReqRM.UserId = HttpContext.Session.GetInt32("userid").Value;
        //        ReqRM.ReqRMStatus = 0;

        //        RequestRMChild _child;
        //        List<RequestRMChild> icollection = new List<RequestRMChild>();
        //        for (int i = 0; i < IssueM.IssueChildModel.Count; i++)
        //        {
        //            _child = new RequestRMChild();
        //            _child.ReqRMChildId = 0;
        //            _child.ReqRMId = 0;
        //            _child.RitemId = IssueM.IssueChildModel[i].RitemId;
        //            _child.ReqQty = IssueM.IssueChildModel[i].ReqQty;
        //            _child.ReqSide = 0;
        //            _child.SNo = i + 1;
        //            _child.Unit = IssueM.IssueChildModel[i].Unit;
        //            _child.RMRemark = IssueM.IssueChildModel[i].RMRemark;
        //            lock (icollection)
        //            {
        //                icollection.Add(_child); 
        //            }
        //        }
        //        ReqRM.RequestRMChild = icollection;
        //        string result = _iissue.PostRequestRM(ReqRM).Result;
        //        return Json(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("PostRequestRM " + ex.Message);
        //    }
        //}

        //public ActionResult RequestRMList()
        //{
        //    try
        //    {
        //        _issuemodel = new IssueModel();
        //        _issuemodel.RMCategoryList = Helper.ConvertObjectToSelectList(_iissue.GetRMCategoryList().Result);
        //        _issuemodel.RMSubCategoryList = Helper.FillDropDownList_Empty();

        //        //_issuemodel.ContractorList = Helper.ConvertObjectToSelectList(_iissue.GetContractorList().Result);
        //        //_issuemodel.SupplierList = Helper.ConvertObjectToSelectList(_iissue.GetSupplierList().Result);

        //        _issuemodel.DateFrom = DateTime.Now.Date;
        //        _issuemodel.DateTo = DateTime.Now.Date;
        //        _issuemodel.SessionList = Helper.ConvertObjectToSelectList_WithText(_iissue.GetSessionYearList().Result);
        //        _issuemodel.MonthList = Helper.ConvertObjectToSelectList(_iissue.GetMonthList().Result);
        //        _issuemodel.YearList = Helper.ConvertObjectToSelectList_WithText(_iissue.GetYearList().Result);
        //        _issuemodel.DepartmentList = Helper.ConvertObjectToSelectList(_iissue.GetDepartmentList().Result);

        //        return View(_issuemodel);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("RequestRMList " + ex.Message);
        //    }
        //}

        public ActionResult RequestRMList()
        {
            try
            {
                _issuemodel = new IssueModel();
                _issuemodel.RMCategoryList = Helper.ConvertObjectToSelectList(_iissue.GetRMCategoryList().Result);
                _issuemodel.RMSubCategoryList = Helper.FillDropDownList_Empty();

                //_issuemodel.ContractorList = Helper.ConvertObjectToSelectList(_iissue.GetContractorList().Result);
                //_issuemodel.SupplierList = Helper.ConvertObjectToSelectList(_iissue.GetSupplierList().Result);

                _issuemodel.DateFrom = DateTime.Now.Date;
                _issuemodel.DateTo = DateTime.Now.Date;
                _issuemodel.SessionList = Helper.ConvertObjectToSelectList_WithText(_iissue.GetSessionYearList().Result);
                _issuemodel.MonthList = Helper.ConvertObjectToSelectList(_iissue.GetMonthList().Result);
                _issuemodel.YearList = Helper.ConvertObjectToSelectList_WithText(_iissue.GetYearList().Result);
                _issuemodel.DepartmentList = Helper.ConvertObjectToSelectList(_iissue.GetDepartmentList().Result);

                return View(_issuemodel);
            }
            catch (Exception ex)
            {
                return Json("RequestRMList " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadDataRequestRM(StoreSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _iissue.LoadIssueRequestRM(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("POList_Partial " + ex.Message);
            }
        }
        //public ActionResult _RequestRMList(StoreSearch obj)
        //{
        //    try
        //    {
        //        var data = _iissue.GetViewRequestRM(obj).Result;
        //        return PartialView(data);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("_RequestRMList " + ex.Message);
        //    }
        //}

        public ActionResult RequestRMListPending()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("RequestRMListPending " + ex.Message);
            }
        }

        public ActionResult _RequestRMListPending(string search)
        {
            try
            {
                List<ViewRequestRM> _list = _iissue.GetViewRequestRMPending(search).Result;
                return PartialView("_RequestRMListPending", _list);
            }
            catch (Exception ex)
            {
                return Json("_RequestRMListPending " + ex.Message);
            }
        }

        public ActionResult RequestRMPrint(long ReqRMID)
        {
            try
            {
                IEnumerable<ViewRequestRM> data = _iissue.RequestRMPrint(ReqRMID).Result;
                DataTable table = new DataTable();
                table.TableName = "ViewRequestRM";
                using (var reader = ObjectReader.Create(data))
                {
                    table.Load(reader);
                }
                table.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewRequestRM.xml"), XmlWriteMode.WriteSchema);

                ReportClass rptH = new ReportClass();
                rptH.FileName = Path.Combine(_env.WebRootPath, "crystal/rpt/RPTRequestRM.rpt");
                rptH.Load();
                rptH.SetDataSource(table);

                Stream stream = rptH.ExportToStream(ExportFormatType.PortableDocFormat);
                return File(stream, "application/pdf");
            }
            catch (Exception ex)
            {
                return Json("RequestRMPrint " + ex.Message);
            }
        }

        //public ActionResult RequestRMIssue()
        //{
        //    try
        //    {
        //        _issuemodel = new IssueModel();
        //        _issuemodel.DepartmentList = Helper.ConvertObjectToSelectList(_iissue.GetDepartmentList().Result);
        //        _issuemodel.BranchList = Helper.ConvertObjectToSelectList(_iissue.GetUserBranchList().Result);
        //        _issuemodel.ReqRMNoList = Helper.FillDropDownList_Empty();
        //        _issuemodel.IssueDate = DateTime.Now.Date;
        //        _issuemodel.ReqRMIssueNo = _iissue.GetNewReqRMIssueNo().Result;
        //        _issuemodel.SupplierList = Helper.FillDropDownList_Empty();
        //        _issuemodel.RackList = Helper.FillDropDownList_Empty();
        //        _issuemodel.LotNoList = Helper.FillDropDownList_Empty();
        //        return View(_issuemodel);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("RequestRMIssue " + ex.Message);
        //    }
        //}
        public ActionResult RequestRMIssue()
        {
            try
            {
                _issuemodel = new IssueModel();
                _issuemodel.DepartmentList = Helper.ConvertObjectToSelectList(_iissue.GetDepartmentList().Result);
                _issuemodel.BranchList = Helper.ConvertObjectToSelectList(_iissue.GetListBranch().Result);
                _issuemodel.IssueDate = DateTime.Now.Date;
                _issuemodel.ReqRMIssueNo = _iissue.GetNewReqRMIssueNo().Result;
                _issuemodel.SupplierList = Helper.FillDropDownList_Empty();
                _issuemodel.RackList = Helper.FillDropDownList_Empty();
                _issuemodel.LotNoList = Helper.FillDropDownList_Empty();
                _issuemodel.RMList = Helper.ConvertObjectToSelectList(_iissue.GetRMList().Result);
                return View(_issuemodel);
            }
            catch (Exception ex)
            {
                return Json("RequestRMIssue " + ex.Message);
            }
        }

        public JsonResult GetReqRMNoList(long DepartmentId)
        {
            try
            {
                return Json(_iissue.GetReqRMNoList(DepartmentId).Result);
            }
            catch (Exception ex)
            {
                return Json("GetReqRMNoList " + ex.Message);
            }
        }

        public ActionResult GetViewRequestRMForIssue(long ReqRMID)
        {
            try
            {
                List<ViewReqRMList> _list = new List<ViewReqRMList>();
                _list = _iissue.GetViewReqRMList(ReqRMID).Result;
                return View("_RequestRMForIssue", _list);
            }
            catch (Exception ex)
            {
                return Json("GetViewRequestRMForIssue " + ex.Message);
            }
        }

        public JsonResult GetRequestRMRecord(long ReqRMId)
        {
            try
            {
                return Json(_iissue.GetReqRMRecord(ReqRMId).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRequestRecord " + ex.Message);
            }
        }

        public JsonResult GetReturnRMRecord(long RetRMId)
        {
            try
            {
                return Json(_iissue.GetReturnRMRecord(RetRMId).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRequestRecord " + ex.Message);
            }
        }

        //[HttpPost]
        //public JsonResult PostRequestRMIssue([FromBody] IssueModel IssueM)
        //{
        //    try
        //    {
        //        RequestRMIssue ReqRMIssue = new RequestRMIssue();
        //        ReqRMIssue.ReqRMIssueId = 0;
        //        ReqRMIssue.ReqRMIssueSNo = 0;
        //        ReqRMIssue.ReqRMIssueNo = "";
        //        ReqRMIssue.ReqRMId = IssueM.ReqRMID;
        //        ReqRMIssue.DepartmentId = IssueM.DepartmentId;
        //        ReqRMIssue.ReqRMIssueDate = IssueM.IssueDate;
        //        ReqRMIssue.BranchId = IssueM.BranchId;
        //        ReqRMIssue.SessionYear = Helper.Create_Sort_Session();
        //        ReqRMIssue.UserId = HttpContext.Session.GetInt32("userid").Value;
        //        ReqRMIssue.IssueTo = IssueM.IssueTo;
        //        ReqRMIssue.IssueType = IssueM.IssueType;

        //        RequestRMIssueChild _child;
        //        List<RequestRMIssueChild> icollection = new List<RequestRMIssueChild>();
        //        for (int i = 0; i < IssueM.IssueChildModel.Count; i++)
        //        {
        //            _child = new RequestRMIssueChild();
        //            _child.ReqRMIssueChildId = 0;
        //            _child.ReqRMIssueId = 0;
        //            _child.RitemId = IssueM.IssueChildModel[i].RitemId;
        //            _child.IssueQty = IssueM.IssueChildModel[i].IssueQty;
        //            _child.IssueSide = IssueM.IssueChildModel[i].IssueSide;
        //            _child.SNo = i + 1;
        //            _child.Unit = IssueM.IssueChildModel[i].Unit;
        //            _child.RMRemark = IssueM.IssueChildModel[i].RMRemark;
        //            _child.SupplierId = IssueM.IssueChildModel[i].SupplierId;
        //            _child.RackId = IssueM.IssueChildModel[i].RackId;
        //            _child.LotNo = IssueM.IssueChildModel[i].LotNo;
        //            _child.ReqRMChildId = IssueM.IssueChildModel[i].ReqRMChildId;
        //            _child.Rate = IssueM.IssueChildModel[i].Rate;
        //            _child.Amount = IssueM.IssueChildModel[i].Amount;
        //            lock (icollection)
        //            {
        //                icollection.Add(_child);
        //            }
        //        }
        //        ReqRMIssue.RequestRMIssueChild = icollection;
        //        APIPostResponse aPIPostResponse = new APIPostResponse();
        //        aPIPostResponse = _iissue.PostRequestRMIssue(ReqRMIssue).Result;
        //        return Json(aPIPostResponse);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("PostRequestRMIssue " + ex.Message);
        //    }
        //}
        [HttpPost]
        public JsonResult PostRequestRMIssue([FromBody] IssueModel IssueM)
        {
            try
            {
                RequestRMIssue ReqRMIssue = new RequestRMIssue();
                ReqRMIssue.ReqRMIssueId = 0;
                ReqRMIssue.ReqRMIssueSNo = 0;
                //ReqRMIssue.ReqRMIssueNo = "";
                ReqRMIssue.ReqRMIssueNo = IssueM.ReqRMIssueNo;
                ReqRMIssue.ReqRMId = 0;//IssueM.ReqRMID;
                ReqRMIssue.DepartmentId = IssueM.DepartmentId;
                ReqRMIssue.ReqRMIssueDate = IssueM.IssueDate;
                //ReqRMIssue.ReqRMIssueDate = DateTime.Now.Date;
                ReqRMIssue.SessionYear = Helper.Create_Sort_Session();
                ReqRMIssue.UserId = HttpContext.Session.GetInt32("userid").Value;
                ReqRMIssue.IssueTo = IssueM.IssueTo;
                ReqRMIssue.BranchId = IssueM.BranchId;
                ReqRMIssue.IssueType = IssueM.IssueType;
                ReqRMIssue.StoreId = IssueM.StoreId;
                ReqRMIssue.ShiftId = IssueM.ShiftId;
                RequestRMIssueChild _child;
                List<RequestRMIssueChild> icollection = new List<RequestRMIssueChild>();
                for (int i = 0; i < IssueM.IssueChildModel.Count; i++)
                {
                    _child = new RequestRMIssueChild();
                    _child.ReqRMIssueChildId = 0;
                    _child.ReqRMIssueId = 0;
                    _child.RitemId = IssueM.IssueChildModel[i].RitemId;
                    _child.IssueQty = IssueM.IssueChildModel[i].IssueQty;
                    _child.IssueSide = IssueM.IssueChildModel[i].IssueSide;
                    _child.SNo = i + 1;
                    _child.Unit = IssueM.IssueChildModel[i].Unit;
                    _child.RMRemark = IssueM.IssueChildModel[i].RMRemark;
                    _child.SupplierId = IssueM.IssueChildModel[i].SupplierId;
                    _child.RackId = IssueM.IssueChildModel[i].RackId;
                    _child.LotNo = IssueM.IssueChildModel[i].LotNo;
                    _child.ReqRMChildId = IssueM.IssueChildModel[i].ReqRMChildId;
                    _child.Rate = IssueM.IssueChildModel[i].Rate;
                    _child.Amount = IssueM.IssueChildModel[i].Amount;
                    _child.EntryDateTime = DateTime.Now;
                    lock (icollection)
                    {
                        icollection.Add(_child);
                    }
                }
                ReqRMIssue.RequestRMIssueChild = icollection;
                string result = _iissue.PostRequestRMIssue(ReqRMIssue).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("PostRequestRMIssue " + ex.Message);
            }
        }

        //public ActionResult RequestRMIssueList()
        //{
        //    try
        //    {
        //        return View();
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("RequestRMIssueList " + ex.Message);
        //    }
        //}

        //public ActionResult _RequestRMIssueList(string search)
        //{
        //    try
        //    {
        //        List<ViewRequestRMIssue> _list = _iissue.GetViewRequestRMIssue(search).Result;
        //        return PartialView(_list);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("_RequestRMIssueList " + ex.Message);
        //    }
        //}

        public ActionResult RequestRMIssueList()
        {
            try
            {
                _issuemodel = new IssueModel();
                _issuemodel.RMCategoryList = Helper.ConvertObjectToSelectList(_iissue.GetRMCategoryList().Result);
                _issuemodel.RMSubCategoryList = Helper.FillDropDownList_Empty();
                _issuemodel.BranchList = Helper.ConvertObjectToSelectList(_iissue.GetListBranch().Result);
                //_issuemodel.ContractorList = Helper.ConvertObjectToSelectList(_iissue.GetContractorList().Result);
                _issuemodel.SupplierList = Helper.ConvertObjectToSelectList(_iissue.GetSupplierList().Result);
                _issuemodel.DepartmentList = Helper.ConvertObjectToSelectList(_iissue.GetDepartmentList().Result);
                _issuemodel.DateFrom = DateTime.Now.Date;
                _issuemodel.DateTo = DateTime.Now.Date;
                _issuemodel.SessionList = Helper.ConvertObjectToSelectList_WithText(_iissue.GetSessionYearList().Result);
                _issuemodel.MonthList = Helper.ConvertObjectToSelectList(_iissue.GetMonthList().Result);
                _issuemodel.YearList = Helper.ConvertObjectToSelectList_WithText(_iissue.GetYearList().Result);
                _issuemodel.IssueTypeList = Helper.FillDropDownList_RMIssueTypeList();
                _issuemodel.StoreNameList = Helper.ConvertObjectToSelectList(_iissue.GetStoreList().Result);
                _issuemodel.ShiftList = Helper.ConvertObjectToSelectList(_iissue.GetShiftList().Result);
                _issuemodel.RMList = Helper.ConvertObjectToSelectList(_iissue.GetRMList().Result);
                _issuemodel.RackList = Helper.ConvertObjectToSelectList(_iissue.GetRackList().Result);

                return View(_issuemodel);
            }
            catch (Exception ex)
            {
                return Json("RequestRMIssueList " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadDataRequestRMIssue(StoreSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _iissue.LoadDataRequestRMIssue(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("POList_Partial " + ex.Message);
            }
        }
        //public ActionResult _RequestRMIssueList(StoreSearch obj)
        //{
        //    try
        //    {
        //        var data = _iissue.GetViewRequestRMIssue(obj).Result;
        //        return PartialView("_RequestRMIssueList", data);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("_RequestRMIssueList " + ex.Message);
        //    }
        //}

        public JsonResult PutRequestCompleteStatus(long ReqRMID)
        {
            try
            {
                return Json(_iissue.PutRequestCompleteStatus(ReqRMID).Result);
            }
            catch (Exception ex)
            {
                return Json("PutRequestCompleteStatus " + ex.Message);
            }
        }

        public JsonResult PutRequestCancelStatus(long ReqRMID)
        {
            try
            {
                return Json(_iissue.PutRequestCancelStatus(ReqRMID).Result);
            }
            catch (Exception ex)
            {
                return Json("PutRequestCancelStatus " + ex.Message);
            }
        }

        public ActionResult ReturnRM()
        {
            try
            {
                _issuemodel = new IssueModel();
                _issuemodel.RMCategoryList = Helper.ConvertObjectToSelectList(_iissue.GetRMCategoryList().Result);
                _issuemodel.RMSubCategoryList = Helper.FillDropDownList_Empty();
                _issuemodel.RMList = Helper.FillDropDownList_Empty();
                _issuemodel.ReqRMDate = DateTime.Now.Date;
                _issuemodel.ReqRMNo = _iissue.GetNewReturnRMNo().Result;
                _issuemodel.DepartmentList = Helper.ConvertObjectToSelectList(_iissue.GetDepartmentList().Result);
                return View(_issuemodel);
            }
            catch (Exception ex)
            {
                return Json("ReturnRM " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult PostReturnRM([FromBody] IssueModel IssueM)
        {
            try
            {
                ReturnRM RetRM = new ReturnRM();
                RetRM.ReturnRMID = 0;
                RetRM.ReturnRMSNo = 0;
                RetRM.ReturnRMNo = "";
                RetRM.ReturnRMFor = 0;
                RetRM.ReturnRMDate = IssueM.ReqRMDate;
                RetRM.ReturnRMRemark = IssueM.ReqRMRemark;
                RetRM.DepartmentId = IssueM.DepartmentId;
                RetRM.SessionYear = Helper.Create_Sort_Session();
                RetRM.UserID = HttpContext.Session.GetInt32("userid").Value;
                RetRM.ReturnRMStatus = 0;

                ReturnRMChild _child;
                List<ReturnRMChild> icollection = new List<ReturnRMChild>();
                for (int i = 0; i < IssueM.IssueChildModel.Count; i++)
                {
                    _child = new ReturnRMChild();
                    _child.ReturnRMChildID = 0;
                    _child.ReturnRMID = 0;
                    _child.RitemId = IssueM.IssueChildModel[i].RitemId;
                    _child.ReturnQty = IssueM.IssueChildModel[i].ReqQty;
                    _child.ReturnSide = 0;
                    _child.SNo = i + 1;
                    _child.Unit = IssueM.IssueChildModel[i].Unit;
                    _child.RMRemark = IssueM.IssueChildModel[i].RMRemark;
                    lock (icollection)
                    {
                        icollection.Add(_child);
                    }
                }
                RetRM.ReturnRMChild = icollection;
                string result = _iissue.PostReturnRM(RetRM).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("PostReturnRM " + ex.Message);
            }
        }

        public ActionResult ReturnRMRecv()
        {
            try
            {
                _issuemodel = new IssueModel();
                _issuemodel.RetRMNoList = Helper.ConvertObjectToSelectList(_iissue.GetRetRMNoList().Result);
                _issuemodel.IssueDate = DateTime.Now.Date;
                _issuemodel.RetRMRcvNo = _iissue.GetNewReturnRMRcvNo().Result;
                _issuemodel.SupplierList = Helper.FillDropDownList_Empty();
                _issuemodel.RackList = Helper.FillDropDownList_Empty();
                _issuemodel.LotNoList = Helper.FillDropDownList_Empty();
                return View(_issuemodel);
            }
            catch (Exception ex)
            {
                return Json("ReturnRMRecv " + ex.Message);
            }
        }

        public ActionResult GetViewRetRMList(long ReturnRMID)
        {
            try
            {
                List<ViewRetRMList> _list = new List<ViewRetRMList>();
                _list = _iissue.GetViewRetRMList(ReturnRMID).Result;
                return View("_RetRM", _list);
            }
            catch (Exception ex)
            {
                return Json("GetViewRetRMList " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult PostReturnRMRecv([FromBody] IssueModel IssueM)
        {
            try
            {
                ReturnRMRecv RetRMRcv = new ReturnRMRecv();
                RetRMRcv.ReturnRMRecvID = 0;
                RetRMRcv.ReturnRMRecvSNo = 0;
                RetRMRcv.ReturnRMRecvNo = "";
                RetRMRcv.ReturnRMID = IssueM.ReturnRMID;
                RetRMRcv.DepartmentId = IssueM.DepartmentId;
                RetRMRcv.ReturnRMRecvDate = IssueM.IssueDate;
                //RetRMRcv.ReturnRMRecvDate = DateTime.Now.Date;
                RetRMRcv.SessionYear = Helper.Create_Sort_Session();
                RetRMRcv.UserID = HttpContext.Session.GetInt32("userid").Value;

                ReturnRMRecvChild _child;
                List<ReturnRMRecvChild> icollection = new List<ReturnRMRecvChild>();
                for (int i = 0; i < IssueM.IssueChildModel.Count; i++)
                {
                    _child = new ReturnRMRecvChild();
                    _child.ReturnRMRecvChildID = 0;
                    _child.ReturnRMRecvID = 0;
                    _child.RitemId = IssueM.IssueChildModel[i].RitemId;
                    _child.ReturnQty = IssueM.IssueChildModel[i].IssueQty;
                    _child.ReturnSide = 0;
                    _child.SNo = i + 1;
                    _child.Unit = IssueM.IssueChildModel[i].Unit;
                    _child.RMRemark = IssueM.IssueChildModel[i].RMRemark;
                    _child.SupplierId = IssueM.IssueChildModel[i].SupplierId;
                    _child.RackId = IssueM.IssueChildModel[i].RackId;
                    _child.LotNo = IssueM.IssueChildModel[i].LotNo;
                    lock (icollection)
                    {
                        icollection.Add(_child);
                    }
                }
                RetRMRcv.ReturnRMRecvChild = icollection;
                string result = _iissue.PostReturnRMRecv(RetRMRcv).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("PostReturnRMRecv " + ex.Message);
            }
        }

        //public ActionResult ReturnRMRecvList()
        //{
        //    return View();
        //}
        //public ActionResult _ReturnRMRecvList(string search)
        //{
        //    try
        //    {
        //        List<ViewReturnRMRecv> _list = _iissue.GetViewReturnRMRecv(search).Result;
        //        return PartialView(_list);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(ex.Message);
        //    }
        //}

        public ActionResult ReturnRMRecvList()
        {
            try
            {
                _issuemodel = new IssueModel();
                _issuemodel.RMCategoryList = Helper.ConvertObjectToSelectList(_iissue.GetRMCategoryList().Result);
                _issuemodel.RMSubCategoryList = Helper.FillDropDownList_Empty();

                //_issuemodel.ContractorList = Helper.ConvertObjectToSelectList(_iissue.GetContractorList().Result);
                _issuemodel.SupplierList = Helper.ConvertObjectToSelectList(_iissue.GetSupplierList().Result);
                _issuemodel.DepartmentList = Helper.ConvertObjectToSelectList(_iissue.GetDepartmentList().Result);

                _issuemodel.DateFrom = DateTime.Now.Date;
                _issuemodel.DateTo = DateTime.Now.Date;
                _issuemodel.SessionList = Helper.ConvertObjectToSelectList_WithText(_iissue.GetSessionYearList().Result);
                _issuemodel.MonthList = Helper.ConvertObjectToSelectList(_iissue.GetMonthList().Result);
                _issuemodel.YearList = Helper.ConvertObjectToSelectList_WithText(_iissue.GetYearList().Result);
                return View(_issuemodel);
            }
            catch (Exception ex)
            {
                return Json("ReturnRMRecvList " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadDataReturnRMRecv(StoreSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _iissue.LoadDataReturnRMRecv(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("POList_Partial " + ex.Message);
            }
        }
        //public ActionResult _ReturnRMRecvList(StoreSearch obj)
        //{
        //    try
        //    {
        //        var data = _iissue.GetViewReturnRMRecv(obj).Result;
        //        return PartialView(data);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("_ReturnRMRecvList " + ex.Message);
        //    }
        //}
        #endregion

        #region StockTransfer
        public ActionResult StockTransferRequest()
        {
            try
            {
                StockTransferRequestModel _StorermReqModel = new StockTransferRequestModel();
                _StorermReqModel.EditMode = 0;
                _StorermReqModel.StockTransferRequestId = _iissue.GetNewStockTransferRequestID().Result;
                _StorermReqModel.StockTransferRequestSNo = _iissue.GetNewStockTransferRequestSNo().Result;
                _StorermReqModel.RMList = Helper.ConvertObjectToSelectList(_iissue.GetReqRMList().Result);
                _StorermReqModel.StockTransferRequestNo = _iissue.GetStockTransferRequestNo().Result;
                _StorermReqModel.StockTransferRequestDate = DateTime.Now.Date;
                _StorermReqModel.RequestBranchList = Helper.ConvertObjectToSelectList(_iissue.GetBranchList().Result);
                _StorermReqModel.RequestToBranList = Helper.ConvertObjectToSelectList(_iissue.GetBranchList().Result);

                return View(_StorermReqModel);
            }
            catch (Exception ex)
            {
                return Json("StockTransferRequest " + ex.Message);
            }
        }

        public ActionResult StockTransferRequestList()
        {
            try
            {
                StockTransferRequestModel _StorermReqModel = new StockTransferRequestModel();
                _StorermReqModel.RMCategoryList = Helper.ConvertObjectToSelectList(_iissue.GetRMCategoryList().Result);
                _StorermReqModel.RMSubCategoryList = Helper.FillDropDownList_Empty();

                _StorermReqModel.DateFrom = DateTime.Now.Date;
                _StorermReqModel.DateTo = DateTime.Now.Date;
                _StorermReqModel.SessionList = Helper.ConvertObjectToSelectList_WithText(_iissue.GetShortSessionYearList().Result);
                _StorermReqModel.MonthList = Helper.ConvertObjectToSelectList(_iissue.GetMonthList().Result);
                _StorermReqModel.YearList = Helper.ConvertObjectToSelectList_WithText(_iissue.GetYearList().Result);
                _StorermReqModel.RequestBranchList = Helper.ConvertObjectToSelectList(_iissue.GetBranchList().Result);
                _StorermReqModel.RequestToBranList = Helper.ConvertObjectToSelectList(_iissue.GetBranchList().Result);

                return View(_StorermReqModel);
            }
            catch (Exception ex)
            {
                return Json("StockTransferRequestList" + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadDataStockTransferRequest(StoreSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _iissue.LoadDataStockTransferRequest(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("POList_Partial " + ex.Message);
            }
        }
        //public ActionResult _StockTransferRequestList(StoreSearch obj)
        //{
        //    try
        //    {
        //        var data = _iissue.GetStockTransferRequestList(obj).Result;
        //        return PartialView(data);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("_StockTransferRequestList " + ex.Message);
        //    }
        //}

        public ActionResult EditStockTransferRequest(long id)
        {
            try
            {
                ViewStockTransferRequest _StoreRMReq = new ViewStockTransferRequest();
                _StoreRMReq = _iissue.GetStockTransferRequestDetails(id).Result;

                StockTransferRequestModel _StorermReqModel = new StockTransferRequestModel();
                _StorermReqModel.EditMode = 1;
                _StorermReqModel.StockTransferRequestId = _StoreRMReq.StockTransferRequestId;
                _StorermReqModel.StockTransferRequestNo = _StoreRMReq.StockTransferRequestNo;
                _StorermReqModel.StockTransferRequestSNo = _StoreRMReq.StockTransferRequestSNo;
                _StorermReqModel.StockTransferRequestDate = _StoreRMReq.StockTransferRequestDate;
                _StorermReqModel.RequestBranchId = _StoreRMReq.RequestBranchId;
                _StorermReqModel.RequestToBranchId = _StoreRMReq.RequestToBranchId;
                _StorermReqModel.RequestRemark = _StoreRMReq.RequestRemark;

                _StorermReqModel.RMList = Helper.ConvertObjectToSelectList(_iissue.GetReqRMList().Result);
                _StorermReqModel.RequestBranchList = Helper.ConvertObjectToSelectList(_iissue.GetBranchList().Result);
                _StorermReqModel.RequestToBranList = Helper.ConvertObjectToSelectList(_iissue.GetBranchList().Result);

                StockTransferReqChildModel _childmodel;
                List<StockTransferReqChildModel> _StoreRMReqchildmodelList = new List<StockTransferReqChildModel>();
                List<ViewStockTransferRequest> icollection = new List<ViewStockTransferRequest>();
                icollection = _iissue.GetStockTransferRequestChild(id).Result;
                for (int i = 0; i < icollection.Count; i++)
                {
                    _childmodel = new StockTransferReqChildModel();
                    _childmodel.StockTransferRequestChildId = icollection[i].StockTransferRequestChildId;
                    _childmodel.RitemId = icollection[i].RitemId;
                    _childmodel.RawMaterial = icollection[i].Full_Name;
                    _childmodel.RitemRemark = icollection[i].RitemRemark;
                    _childmodel.RequestQty = icollection[i].RequestQty;
                    _childmodel.Unit = icollection[i].Unit;
                    lock (_StoreRMReqchildmodelList)
                    {
                        _StoreRMReqchildmodelList.Add(_childmodel);
                    }
                }
                _StorermReqModel.StockTransferReqChildModel = _StoreRMReqchildmodelList;
                return View("StockTransferRequest", _StorermReqModel);
            }
            catch (Exception ex)
            {
                return Json("EditStockTransferRequest " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult PostStockTransferRequest([FromBody] StockTransferRequestModel _StoreTransReqModel)
        {
            StockTransferRequest StoreRMReq = new StockTransferRequest();
            try
            {
                StoreRMReq.StockTransferRequestId = _StoreTransReqModel.StockTransferRequestId;
                StoreRMReq.StockTransferRequestSNo = _StoreTransReqModel.StockTransferRequestSNo;
                StoreRMReq.StockTransferRequestNo = _StoreTransReqModel.StockTransferRequestNo;
                StoreRMReq.StockTransferRequestDate = _StoreTransReqModel.StockTransferRequestDate;
                StoreRMReq.RequestBranchId = _StoreTransReqModel.RequestBranchId;
                StoreRMReq.RequestToBranchId = _StoreTransReqModel.RequestToBranchId;
                StoreRMReq.RequestRemark = _StoreTransReqModel.RequestRemark;
                StoreRMReq.UserId = HttpContext.Session.GetInt32("userid").Value;
                StoreRMReq.SessionYear = Helper.Create_Sort_Session();
                StoreRMReq.EntryDate = DateTime.Now.Date;

                StockTransferRequestChild _child;
                long ChildID = _iissue.GetNewStockTransferRequestChildID().Result;
                List<StockTransferRequestChild> icollection = new List<StockTransferRequestChild>();
                for (int i = 0; i < _StoreTransReqModel.StockTransferReqChildModel.Count; i++)
                {
                    _child = new StockTransferRequestChild();
                    _child.StockTransferRequestId = _iissue.GetNewStockTransferRequestID().Result;
                    _child.RitemId = _StoreTransReqModel.StockTransferReqChildModel[i].RitemId;
                    _child.RitemRemark = _StoreTransReqModel.StockTransferReqChildModel[i].RitemRemark;
                    _child.RequestQty = _StoreTransReqModel.StockTransferReqChildModel[i].RequestQty;
                    _child.Unit = _StoreTransReqModel.StockTransferReqChildModel[i].Unit;
                    _child.StockTransferRequestChildId = ChildID;
                    ChildID++;
                    lock (icollection)
                    {
                        icollection.Add(_child);
                    }
                }
                StoreRMReq.StockTransferRequestChild = icollection;
                string result = "";
                if (_StoreTransReqModel.EditMode == 1)
                {
                    result = _iissue.PutStockTransferRequest(StoreRMReq).Result;
                }
                else
                {
                    result = _iissue.PostStockTransferRequest(StoreRMReq).Result;
                }
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("PostRequestRM " + ex.Message);
            }
        }

        public ActionResult DeleteStockTransferRequest(int id)
        {
            try
            {
                string result = _iissue.DeleteStockTransferRequest(id).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("StockTransferRequest " + ex.Message);
            }
        }

        public ActionResult PrintStockTransferRequest(int id)
        {
            try
            {
                ReportClass rptH = new ReportClass();
                IEnumerable<ViewStockTransferRequest> data = _iissue.GetStockTransferRequestPrint(id).Result;
                DataTable table = new DataTable();
                table.TableName = "ViewStockTransferRequest";
                using (var reader = ObjectReader.Create(data))
                {
                    table.Load(reader);
                }

                table.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewStockTransferRequest.xml"), XmlWriteMode.WriteSchema);
                rptH.FileName = Path.Combine(_env.WebRootPath, "crystal/rpt/RPTStockTransferRequest.rpt");

                rptH.Load();
                rptH.SetDataSource(table);
                Stream stream = rptH.ExportToStream(ExportFormatType.PortableDocFormat);
                return File(stream, "application/pdf");
            }
            catch (Exception ex)
            {
                return Json("PrintStockTransferRequest " + ex.Message);
            }
        }

        public ActionResult StockTransferIssue()
        {
            try
            {
                StockTransferIssueModel _StoreTransferissueModel = new StockTransferIssueModel();
                _StoreTransferissueModel.EditMode = false;
                _StoreTransferissueModel.StockTransferIssueId = _iissue.GetNewStockTransferIssueID().Result;
                _StoreTransferissueModel.StockTransferIssueNo = _iissue.GetStockTransferIssueNo().Result;
                _StoreTransferissueModel.StockTranferRequestList = Helper.FillDropDownList_Empty();
                //_StoreTransferissueModel.StockTranferRequestList = Helper.ConvertObjectToSelectList(_iissue.GetStockTransferRequestList().Result);
                _StoreTransferissueModel.TransportList = Helper.ConvertObjectToSelectList(_iissue.TransportList().Result);
                _StoreTransferissueModel.SupplierList = Helper.FillDropDownList_Empty();
                _StoreTransferissueModel.RackList = Helper.FillDropDownList_Empty();
                _StoreTransferissueModel.LotNoList = Helper.FillDropDownList_Empty();

                _StoreTransferissueModel.GPDate = DateTime.Now.Date;
                _StoreTransferissueModel.StockTransferIssueDate = DateTime.Now.Date;
                _StoreTransferissueModel.SupplyDate = DateTime.Now.Date;
                _StoreTransferissueModel.IssueBranchList = Helper.ConvertObjectToSelectList(_iissue.GetBranchList().Result);
                _StoreTransferissueModel.IssueToBranchList = Helper.ConvertObjectToSelectList(_iissue.GetBranchList().Result);
                return View(_StoreTransferissueModel);
            }
            catch (Exception ex)
            {
                return Json("StockTransferIssue " + ex.Message);
            }
        }

        public ActionResult GetStockTransferRequestForIssue(long StockTransferRequestId)
        {
            try
            {
                List<ViewStockTransferRequest> _list = new List<ViewStockTransferRequest>();
                _list = _iissue.GetStockTransferRequestForIssue(StockTransferRequestId).Result;
                return View("_StockTransferIssue", _list);
            }
            catch (Exception ex)
            {
                return Json("GetStockTransferRequestForIssue " + ex.Message);
            }
        }

        public ActionResult EditStockTransferRequestForIssue(long id)
        {
            try
            {
                ViewStockTransferIssue _Viewstocktransferissue = new ViewStockTransferIssue();
                _Viewstocktransferissue = _iissue.GetStockTransferIssueDetails(id).Result;

                StockTransferIssueModel _StockTransferIssueReqModel = new StockTransferIssueModel();
                _StockTransferIssueReqModel.EditMode = true;
                _StockTransferIssueReqModel.StockTransferIssueId = id;
                _StockTransferIssueReqModel.StockTransferIssueNo = _Viewstocktransferissue.StockTransferRequestNo;

                _StockTransferIssueReqModel.StockTransferIssueNo = _Viewstocktransferissue.StockTransferRequestNo;
                _StockTransferIssueReqModel.GPNo = _Viewstocktransferissue.GPNo;
                _StockTransferIssueReqModel.VehicalNo = _Viewstocktransferissue.VehicalNo;
                _StockTransferIssueReqModel.StockTransferRequestId = _Viewstocktransferissue.StockTransferRequestId;
                _StockTransferIssueReqModel.IssueBranchId = _Viewstocktransferissue.IssueBranchId;
                _StockTransferIssueReqModel.IssueToBranchId = _Viewstocktransferissue.IssueToBranchId;
                _StockTransferIssueReqModel.TransportId = _Viewstocktransferissue.TransportId;
                _StockTransferIssueReqModel.StockTransferIssueDate = _Viewstocktransferissue.StockTransferIssueDate;
                _StockTransferIssueReqModel.SupplyDate = _Viewstocktransferissue.SupplyDate;
                _StockTransferIssueReqModel.GPDate = _Viewstocktransferissue.GPDate;
                _StockTransferIssueReqModel.SupplierId = _Viewstocktransferissue.SupplierId;
                _StockTransferIssueReqModel.RackId = _Viewstocktransferissue.RackId;
                _StockTransferIssueReqModel.StockTranferRequestList = Helper.ConvertObjectToSelectList(_iissue.GetStockTransferRequestList().Result);
                _StockTransferIssueReqModel.IssueBranchList = Helper.ConvertObjectToSelectList(_iissue.GetBranchList().Result);
                _StockTransferIssueReqModel.IssueToBranchList = Helper.ConvertObjectToSelectList(_iissue.GetBranchList().Result);
                _StockTransferIssueReqModel.TransportList = Helper.ConvertObjectToSelectList(_iissue.TransportList().Result);
                _StockTransferIssueReqModel.SupplierList = Helper.FillDropDownList_Empty();
                _StockTransferIssueReqModel.RackList = Helper.FillDropDownList_Empty();
                _StockTransferIssueReqModel.LotNoList = Helper.FillDropDownList_Empty();

                StockTransferIssueChildModel _childmodel;
                List<StockTransferIssueChildModel> _IssuechildmodelList = new List<StockTransferIssueChildModel>();
                List<ViewStockTransferIssue> icollection = new List<ViewStockTransferIssue>();
                icollection = _iissue.GetStockTransferIssueChild(id).Result;
                for (int i = 0; i < icollection.Count; i++)
                {
                    _childmodel = new StockTransferIssueChildModel();
                    _childmodel.StockTransferRequestChildId = icollection[i].StockTransferRequestChildId;
                    _childmodel.RawMaterial = icollection[i].Full_Name;
                    _childmodel.RitemId = icollection[i].RitemId;

                    _childmodel.RitemId = icollection[i].RitemId;
                    _childmodel.RitemRemark = icollection[i].RitemRemark;
                    _childmodel.Unit = icollection[i].Unit;
                    _childmodel.IssueQty = icollection[i].IssueQty;
                    _childmodel.RMRemark = icollection[i].RitemRemark;
                    _childmodel.RackId = icollection[i].RackId;
                    _childmodel.SupplierId = icollection[i].SupplierId;

                    _childmodel.LotNo = icollection[i].LotNo;
                    _childmodel.RequestQty = icollection[i].RequestQty;
                    _childmodel.Unit = icollection[i].Unit;
                    lock (_IssuechildmodelList)
                    {
                        _IssuechildmodelList.Add(_childmodel);
                    }
                }
                _StockTransferIssueReqModel.StockTransferIssueChildModel = _IssuechildmodelList;
                return View("StockTransferIssue", _StockTransferIssueReqModel);
            }
            catch (Exception ex)
            {
                return Json("EditStockTransferRequestForIssue " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult PostStockTransferIssue([FromBody] StockTransferIssueModel _StoreTransIssueModel)
        {
            StockTransferIssue StoreTransIssue = new StockTransferIssue();
            try
            {
                StoreTransIssue.StockTransferIssueId = _StoreTransIssueModel.StockTransferIssueId;
                StoreTransIssue.IssueBranchId = _StoreTransIssueModel.IssueBranchId;
                StoreTransIssue.IssueToBranchId = _StoreTransIssueModel.IssueToBranchId;
                StoreTransIssue.StockTransferIssueNo = _StoreTransIssueModel.StockTransferIssueNo;
                StoreTransIssue.GPNo = _StoreTransIssueModel.GPNo;
                StoreTransIssue.VehicalNo = _StoreTransIssueModel.VehicalNo;
                StoreTransIssue.StockTransferRequestId = _StoreTransIssueModel.StockTransferRequestId;
                StoreTransIssue.TransportId = _StoreTransIssueModel.TransportId;
                StoreTransIssue.StockTransferIssueDate = _StoreTransIssueModel.StockTransferIssueDate;
                StoreTransIssue.SupplyDate = _StoreTransIssueModel.SupplyDate;
                StoreTransIssue.GPDate = _StoreTransIssueModel.GPDate;

                StoreTransIssue.TotalAmount = _StoreTransIssueModel.TotalAmount;
                StoreTransIssue.TotalIGST = _StoreTransIssueModel.TotalIGST;
                StoreTransIssue.TotalCGST = _StoreTransIssueModel.TotalCGST;
                StoreTransIssue.TotalSGST = _StoreTransIssueModel.TotalSGST;

                StoreTransIssue.TotalAmountAfterTax = _StoreTransIssueModel.TotalAmountAfterTax;
                StoreTransIssue.AmountInWords = _StoreTransIssueModel.AmountInWords;

                StoreTransIssue.UserId = HttpContext.Session.GetInt32("userid").Value;
                StoreTransIssue.SessionYear = Helper.Create_Sort_Session();
                StoreTransIssue.EntryDate = DateTime.Now.Date;

                StockTransferIssueChild _child;
                long ChildID = _iissue.GetNewStockTransferIssueChildID().Result;
                int SNO = 1;
                List<StockTransferIssueChild> icollection = new List<StockTransferIssueChild>();
                for (int i = 0; i < _StoreTransIssueModel.StockTransferIssueChildModel.Count; i++)
                {
                    _child = new StockTransferIssueChild();
                    _child.StockTransferIssueId = _iissue.GetNewStockTransferRequestID().Result;
                    _child.StockTransferRequestChildId = _StoreTransIssueModel.StockTransferIssueChildModel[i].StockTransferRequestChildId;
                    _child.RitemId = _StoreTransIssueModel.StockTransferIssueChildModel[i].RitemId;
                    _child.IssueQty = _StoreTransIssueModel.StockTransferIssueChildModel[i].IssueQty;

                    _child.Unit = _StoreTransIssueModel.StockTransferIssueChildModel[i].Unit;
                    _child.RMRemark = "-";
                    _child.IssueQty = _StoreTransIssueModel.StockTransferIssueChildModel[i].IssueQty;
                    _child.SupplierId = _StoreTransIssueModel.StockTransferIssueChildModel[i].SupplierId;
                    _child.RackId = _StoreTransIssueModel.StockTransferIssueChildModel[i].RackId;
                    _child.LotNo = _StoreTransIssueModel.StockTransferIssueChildModel[i].LotNo;

                    _child.HSNCode = _StoreTransIssueModel.StockTransferIssueChildModel[i].HSNCode;
                    _child.Rate = _StoreTransIssueModel.StockTransferIssueChildModel[i].Rate;
                    _child.Amount = _StoreTransIssueModel.StockTransferIssueChildModel[i].Amount;
                    _child.TaxFullName = _StoreTransIssueModel.StockTransferIssueChildModel[i].TaxFullName;
                    _child.CGSTPer = _StoreTransIssueModel.StockTransferIssueChildModel[i].CGSTPer;
                    _child.CGSTAmt = _StoreTransIssueModel.StockTransferIssueChildModel[i].CGSTAmt;

                    _child.SGSTPer = _StoreTransIssueModel.StockTransferIssueChildModel[i].SGSTPer;
                    _child.SGSTAmt = _StoreTransIssueModel.StockTransferIssueChildModel[i].SGSTAmt;
                    _child.CGSTAmt = _StoreTransIssueModel.StockTransferIssueChildModel[i].CGSTAmt;
                    _child.IGSTPer = _StoreTransIssueModel.StockTransferIssueChildModel[i].IGSTPer;
                    _child.AfterTax = _StoreTransIssueModel.StockTransferIssueChildModel[i].AfterTax;
                    _child.TaxId = _StoreTransIssueModel.StockTransferIssueChildModel[i].TaxId;
                    _child.TaxPer = _StoreTransIssueModel.StockTransferIssueChildModel[i].TaxPer;
                    _child.StockTransferIssueChildId = ChildID;
                    _child.SNo = SNO;

                    SNO++; ChildID++;

                    lock (icollection)
                    {
                        icollection.Add(_child);
                    }
                }
                StoreTransIssue.StockTransferIssueChild = icollection;
                string result = "";
                if (_StoreTransIssueModel.EditMode == true)
                {
                    result = _iissue.PutStockTransferIssue(StoreTransIssue).Result;
                }
                else
                {
                    result = _iissue.PostStockTransferIssue(StoreTransIssue).Result;
                }
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("PostStockTransferIssue " + ex.Message);
            }
        }

        public ActionResult StockTransferIssueList()
        {
            try
            {
                StockTransferIssueModel _StorermReqModel = new StockTransferIssueModel();
                _StorermReqModel.RMCategoryList = Helper.ConvertObjectToSelectList(_iissue.GetRMCategoryList().Result);
                _StorermReqModel.RMSubCategoryList = Helper.FillDropDownList_Empty();

                _StorermReqModel.DateFrom = DateTime.Now.Date;
                _StorermReqModel.DateTo = DateTime.Now.Date;
                _StorermReqModel.RequestBranchList = Helper.ConvertObjectToSelectList(_iissue.GetBranchList().Result);
                _StorermReqModel.RequestToBranList = Helper.ConvertObjectToSelectList(_iissue.GetBranchList().Result);
                _StorermReqModel.SessionList = Helper.ConvertObjectToSelectList_WithText(_iissue.GetShortSessionYearList().Result);
                _StorermReqModel.MonthList = Helper.ConvertObjectToSelectList(_iissue.GetMonthList().Result);
                _StorermReqModel.YearList = Helper.ConvertObjectToSelectList_WithText(_iissue.GetYearList().Result);

                return View(_StorermReqModel);
            }
            catch (Exception ex)
            {
                return Json("StockTransferRequestList" + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult LoadDataStockTransferIssue(StoreSearch _Obj)
        {
            try
            {
                _Obj.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _Obj.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _Obj.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _Obj.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _Obj.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _Obj.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _iissue.LoadDataStockTransferIssue(_Obj).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json("POList_Partial " + ex.Message);
            }
        }
        //public ActionResult _StockTransferIssueList(StoreSearch obj)
        //{
        //    try
        //    {
        //        var data = _iissue.GetStockTransferIssueList(obj).Result;
        //        return PartialView(data);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("_StockTransferIssueList " + ex.Message);
        //    }
        //}
        public JsonResult GetAmtinWords(string totalaftertax)
        {
            try
            {
                return Json(Helper.ConvertDoubletoWords(totalaftertax));
            }
            catch (Exception ex)
            {
                return Json("GetAmtinWords " + ex.Message);
            }
        }

        public ActionResult PrintStockTransferIssue(int id, int ReportType)
        {
            try
            {
                ReportClass rptH = new ReportClass();
                IEnumerable<ViewStockTransferIssue> data = _iissue.GetStockTransferIssuePrint(id).Result;
                DataTable table = new DataTable();
                table.TableName = "ViewStockTransferIssue";
                using (var reader = ObjectReader.Create(data))
                {
                    table.Load(reader);
                }
                table.Columns.Add("ReportType");
                for (int i = 0; i < table.Rows.Count; i++)
                {
                    table.Rows[i]["ReportType"] = ReportType;
                }
                table.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewStockTransferIssue.xml"), XmlWriteMode.WriteSchema);
                rptH.FileName = Path.Combine(_env.WebRootPath, "crystal/rpt/RPTStockTransferIssue.rpt");

                rptH.Load();
                rptH.SetDataSource(table);
                Stream stream = rptH.ExportToStream(ExportFormatType.PortableDocFormat);
                return File(stream, "application/pdf");
            }
            catch (Exception ex)
            {
                return Json("PrintStockTransferIssue " + ex.Message);
            }
        }

        public ActionResult DeleteStockTransferIssue(int id)
        {
            try
            {
                string result = _iissue.DeleteStockTransferIssue(id).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("DeleteStockTransferIssue " + ex.Message);
            }
        }
        #endregion

        public ActionResult IssueRMForProcess()
        {
            try
            {
                _issuemodel = new IssueModel();
                _issuemodel.IssueNo = _iissue.GetNewIssueNO().Result;
                _issuemodel.IssueSNo = _iissue.GetNewIssueSerial().Result;
                _issuemodel.IssueDate = DateTime.Now.Date;
                _issuemodel.PlanNoList = Helper.ConvertObjectToSelectList(_iissue.GetPlanNoList().Result);
                _issuemodel.ProcessNoList = Helper.ConvertObjectToSelectList(_iissue.GetViewPRNoForIssueRM().Result);
                _issuemodel.BranchList = Helper.ConvertObjectToSelectList(_iissue.GetUserBranchList().Result);
                _issuemodel.SupplierList = Helper.FillDropDownList_Empty();
                _issuemodel.RackList = Helper.FillDropDownList_Empty();
                _issuemodel.LotNoList = Helper.FillDropDownList_Empty();
                return View(_issuemodel);
            }
            catch (Exception ex)
            {
                return Json("IssueRMForProcess " + ex.Message);
            }
        }

        public ActionResult GetViewProcessBOM(long prmasterid)
        {
            try
            {
                List<ViewProcessBOM> _listViewProcessBOM = new List<ViewProcessBOM>();
                _listViewProcessBOM = _iissue.GetViewProcessBOM(prmasterid).Result;
                return PartialView("_IssueRMForProcess", _listViewProcessBOM);
            }
            catch (Exception ex)
            {
                return Json("GetProcessRMDetails " + ex.Message);
            }
        }

        public JsonResult GetProcessDetails(long prmasterid)
        {
            try
            {
                ViewProcessExecutionMaster _objViewProcessExecutionMaster = new ViewProcessExecutionMaster();
                _objViewProcessExecutionMaster = _iissue.GetProcessDetails(prmasterid).Result;
                return Json(_objViewProcessExecutionMaster);

            }
            catch (Exception ex)
            {
                return Json("GetProcessDetails " + ex.Message);
            }
        }

        public ActionResult GetProcessItemList(long prmasterid)
        {
            try
            {
                List<ViewProcessExecutionMaster> _objViewProcessExecutionMaster = new List<ViewProcessExecutionMaster>();
                _objViewProcessExecutionMaster = _iissue.GetProcessItemList(prmasterid).Result;
                return PartialView("_ProcessItemList", _objViewProcessExecutionMaster);
            }
            catch (Exception ex)
            {
                return Json("GetWorkPlanDetails " + ex.Message);
            }
        }

        public ActionResult IssueRMWPListForProduction()
        {
            try
            {
                _issuemodel = new IssueModel();
                _issuemodel.RMCategoryList = Helper.ConvertObjectToSelectList(_iissue.GetRMCategoryList().Result);
                _issuemodel.RMSubCategoryList = Helper.FillDropDownList_Empty();
                _issuemodel.DateFrom = DateTime.Now.Date;
                _issuemodel.DateTo = DateTime.Now.Date;
                return View(_issuemodel);
            }
            catch (Exception ex)
            {
                return Json("IssueRMWPListForProduction " + ex.Message);
            }
        }


        //public ActionResult IssueRMWPListForProduction_Partial(StoreSearch obj)
        //{
        //    try
        //    {
        //        List<ViewIssueRMWP> _lstViewIssueRMWP = new List<ViewIssueRMWP>();
        //        _lstViewIssueRMWP = _iissue.GetList(obj).Result;
        //        return PartialView("_IssueRMWPListForProduction", _lstViewIssueRMWP);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("IssueRMWPListForProduction_Partial " + ex.Message);
        //    }
        //}

        #region DailyMaterialIssueNote
        //public ActionResult DailyMaterialIssueNote()
        //{
        //    try
        //    {
        //        _issuemodel.DateFrom = DateTime.Now.Date;
        //        _issuemodel.DateTo = DateTime.Now.Date;
        //        return View(_issuemodel);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json("DailyMaterialIssueNote " + ex.Message);
        //    }
        //}
        public ActionResult DailyMaterialIssueNote()
        {
            try
            {
                _issuemodel.RMCategoryList = Helper.ConvertObjectToSelectList(_iissue.GetRMCategoryList().Result);
                _issuemodel.RMSubCategoryList = Helper.FillDropDownList_Empty();
                _issuemodel.RMList = Helper.ConvertObjectToSelectList(_iissue.GetRMList().Result);
                _issuemodel.DateFrom = DateTime.Now.Date;
                _issuemodel.DateTo = DateTime.Now.Date;
                return View(_issuemodel);
            }
            catch (Exception ex)
            {
                return Json("DailyMaterialIssueNote " + ex.Message);
            }
        }

        public ActionResult DailyMaterialIssueNote_Partial(StoreSearch obj)
        {
            try
            {
                List<ViewIssueRMWP> _lstViewIssueRMWP = new List<ViewIssueRMWP>();
                _lstViewIssueRMWP = _iissue.GetDailyMaterialIssueNote(obj).Result;
                return PartialView("_DailyMaterialIssueNote", _lstViewIssueRMWP);
            }
            catch (Exception ex)
            {
                return Json("DailyMaterialIssueNote_Partial " + ex.Message);
            }
        }

        public ActionResult DailyMaterialIssueNoteList_Partial(StoreSearch obj)
        {
            try
            {
                List<ViewDailyMaterialIssueNote> _lstViewRequestRMIssue = new List<ViewDailyMaterialIssueNote>();
                _lstViewRequestRMIssue = _iissue.GetDailyMaterialIssueNoteList(obj).Result;
                return PartialView("_DailyMaterialIssueNoteList", _lstViewRequestRMIssue);
            }
            catch (Exception ex)
            {
                return Json("DailyMaterialIssueNoteList_Partial " + ex.Message);
            }
        }
        #endregion

        public JsonResult RefreshBranch()
        {
            try
            {
                return Json(_iissue.GetBranchList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshSupplier " + ex.Message);
            }
        }

        public JsonResult GetRequestNo(long issuebranch, long issuetobranch)
        {
            try
            {
                return Json(_iissue.GetRequestNo(issuebranch, issuetobranch).Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshSupplier " + ex.Message);
            }
        }
        public ActionResult RMIssue()
        {
            try
            {
                _issuemodel = new IssueModel();
                _issuemodel.DepartmentList = Helper.ConvertObjectToSelectList(_iissue.GetDepartmentList().Result);
                _issuemodel.StoreNameList = Helper.ConvertObjectToSelectList(_iissue.GetStoreList().Result);
                _issuemodel.BranchList = Helper.ConvertObjectToSelectList(_iissue.GetListBranch().Result);
                _issuemodel.IssueDate = DateTime.Now.Date;
                _issuemodel.ReqRMIssueNo = _iissue.GetNewReqRMIssueNo().Result;
                _issuemodel.SupplierList = Helper.FillDropDownList_Empty();
                _issuemodel.RackList = Helper.FillDropDownList_Empty();
                _issuemodel.LotNoList = Helper.FillDropDownList_Empty();
                _issuemodel.RMList = Helper.ConvertObjectToSelectList(_iissue.GetReqRMList().Result);
                _issuemodel.ShiftList = Helper.ConvertObjectToSelectList(_iissue.GetShiftList().Result);
                return View(_issuemodel);
            }
            catch (Exception ex)
            {
                return Json("RequestRMIssue " + ex.Message);
            }
        }
        public JsonResult GetIssueNo_Session(DateTime issuedate)
        {
            try
            {
                RequestRMIssue _oRequestRMIssue = new RequestRMIssue();
                _oRequestRMIssue.ReqRMIssueDate = issuedate;
                _oRequestRMIssue = _iissue.GetIssueNo_Session(_oRequestRMIssue).Result;
                return Json(_oRequestRMIssue);
            }
            catch (Exception ex)
            {
                return Json("GetGRNNo_Session " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult UpdateIssueRate([FromBody] IssueModel IssueM)
        {
            try
            {
                IssueMaster master = new IssueMaster();
                IssueChild _issuechild;
                List<IssueChild> icollection = new List<IssueChild>();
                int sno = 1;
                for (int i = 0; i < IssueM.IssueChildModel.Count; i++)
                {
                    _issuechild = new IssueChild();
                    _issuechild.IssueChildID = IssueM.IssueChildModel[i].IssueChildID;
                    _issuechild.Rate = IssueM.IssueChildModel[i].Rate;
                    _issuechild.Amount = IssueM.IssueChildModel[i].Amount;
                    lock (icollection)
                    {
                        icollection.Add(_issuechild);
                    }
                }
                master.IssueChild = icollection;
                string result = _iissue.UpdateIssueRate(master).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("SaveIssueRMWP " + ex.Message);
            }
        }

        public ActionResult RawmaterialRackStock_Partial(long ritemid, long planid,long branchid)
        {
            try
            {
                List<ViewRMStockRackWise> _vRmStockRackWise = new List<ViewRMStockRackWise>();
                _vRmStockRackWise = _iissue.GetViewRawMateriaStockRackWise(ritemid,branchid).Result;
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
                _issuemodel.PRRecvNoWithProcessList = Helper.ConvertObjectToSelectList(_iissue.GetPRRecvNoWithProcessList(planid).Result);
                _issuemodel.ExtraIssueReasonList = Helper.ConvertObjectToSelectList(_iissue.GetExtraIssueReasonList().Result);
                _issuemodel.IssueRMModel = listissuerm;
                return View("_RMRackStock", _issuemodel);
            }
            catch (Exception ex)
            {
                return Json("RMRackStock_Partial " + ex.Message);
            }
        }

        public ActionResult GetRMRackStockDetails(long ritemid, long branchid)
        {
            try
            {
                List<ViewRMStockRackWise> _vRmStockRackWise = new List<ViewRMStockRackWise>();
                _vRmStockRackWise = _iissue.GetViewRawMateriaStockRackWise(ritemid,branchid).Result;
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
                    issuerm.IssueQty = 0;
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

        public JsonResult GetRequisitionNoList(long planid)
        {
            try
            {
                return Json(_iissue.GetRequisitionNoList(planid).Result);

            }
            catch (Exception ex)
            {
                return Json("GetRequisitionNoList " + ex.Message);
            }
        }


        public ActionResult GetWPRequisitionRMDetails(long requisitionid)
        {
            try
            {
                List<ViewWPRequisitionRMDetails> listVrequisition = new List<ViewWPRequisitionRMDetails>();
                listVrequisition = _iissue.GetWPRequisitionRMDetails(requisitionid).Result;
                return PartialView("_WPRequisitionRMDetails", listVrequisition);
            }
            catch (Exception ex)
            {
                return Json("GetWorkPlanRMDetails " + ex.Message);
            }
        }
        public ActionResult WPRequisitionList_Partial(string search)
        {
            List<ViewRequisitionMasterList> _lst = new List<ViewRequisitionMasterList>();
            try
            {
                _lst= _iissue.GetWPRequisitionList(search).Result;
            }
            catch (Exception ex)
            {
                
            }
            return PartialView("_WPRequisition", _lst);
        }
        
        public ActionResult DeleteRMIssue(long id)
        {
            try
            {
                APIPostResponse aPIPostResponse = new APIPostResponse();
                aPIPostResponse = _iissue.DeleteRMIssue(id).Result;
                return Json(aPIPostResponse);
            }
            catch (Exception ex)
            {
                return Json("DeleteRMIssue " + ex.Message);
            }
        }
        
    }
}
