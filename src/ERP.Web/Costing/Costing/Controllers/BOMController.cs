using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.Costing.Models;
using ERP.Web.Areas.PO.Models;
using FastMember;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;

namespace ERP.Web.Areas.Costing.Controllers
{
    [AuthLogin]
    [Area("Costing")]
    public class BOMController : Controller
    {
        CostingModel _costingmodel = new CostingModel();
        IHostingEnvironment _env;
        IBOMContract _ibom;

        public BOMController(IHostingEnvironment env, IBOMContract bom)
        {
            _env = env;
            _ibom = bom;
        }

        public JsonResult GetSizeForCasting(long fitemid)
        {
            try
            {
                return Json(_ibom.GetSizeForCasting(fitemid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetSizeForCasting " + ex.Message);
            }
        }

        [HttpGet]
        public ActionResult BOM()
        {
            try
            {
                _costingmodel = new CostingModel();
                _costingmodel.ProductCodeList = Helper.ConvertObjectToSelectList(_ibom.GetProductList(0).Result);
                _costingmodel.SizeList = Helper.FillDropDownList_Empty();
                _costingmodel.Qty = 1;
                return View(_costingmodel);
            }
            catch (Exception ex)
            {
                return Json("BOM " + ex.Message);
            }
        }

        public ActionResult BOM_Partial(long FitemId, int sizeid, int qty)
        {
            try
            {
                long costingid = _ibom.GetCostingId(FitemId, sizeid).Result;
                ViewShowCosting _cost = new ViewShowCosting();
                _cost = _ibom.Get(costingid).Result;
                _costingmodel = new CostingModel();
                CostingRMModel _costRMmodel;
                List<CostingRMModel> _costRMmodelList = new List<CostingRMModel>();
                List<ViewCostingRM> icollection = new List<ViewCostingRM>();
                icollection = _ibom.GetCostingRM(costingid).Result;
                for (int i = 0; i < icollection.Count; i++)
                {
                    _costRMmodel = new CostingRMModel();
                    _costRMmodel.CAfterWAS = (icollection[i].CAfterWAS * qty);
                    _costRMmodel.RMCode = icollection[i].Code;
                    _costRMmodel.Full_Name = icollection[i].Full_Name;
                    _costRMmodel.Title = icollection[i].Title;
                    _costRMmodel.Unit = icollection[i].CostUnitSName;
                    lock (_costRMmodelList)
                    {
                        _costRMmodelList.Add(_costRMmodel);
                    }
                }
                _costingmodel.CostingRMModel = _costRMmodelList;
                return View("_BOM", _costingmodel);
            }
            catch (Exception ex)
            {
                return Json("BOM_Partial " + ex.Message);
            }
        }

        public ActionResult BOMPrint(long FitemId, int sizeid, int qty)
        {
            try
            {
                long costingid = _ibom.GetCostingId(FitemId, sizeid).Result;
                ReportClass rptH = new ReportClass();
                IEnumerable<ViewItemBOM> data = _ibom.GetItemBOMDetails(costingid).Result;
                DataTable table = new DataTable();
                table.TableName = "ViewItemBOM";
                using (var reader = ObjectReader.Create(data))
                {
                    table.Load(reader);
                }
                for (int i = 0; i < table.Rows.Count; i++)
                {
                    table.Rows[i]["CAfterWAS"] = Convert.ToDouble(table.Rows[i]["CAfterWAS"]) * qty;
                }
                table.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewItemBOM.xml"), XmlWriteMode.WriteSchema);
                rptH.FileName = Path.Combine(_env.WebRootPath, "crystal/rpt/RPTBOM.rpt");
                rptH.Load();
                rptH.SetDataSource(table);
                Stream stream = rptH.ExportToStream(ExportFormatType.PortableDocFormat);
                return File(stream, "application/pdf");
            }
            catch (Exception ex)
            {
                return Json("BOMPrint " + ex.Message);
            }
        }

        [HttpGet]
        public ActionResult OrderBOM()
        {
            try
            {
                _costingmodel = new CostingModel();
                _costingmodel.BuyerList = Helper.ConvertObjectToSelectList(_ibom.GetBuyerList().Result);
                _costingmodel.OrderNoList = Helper.FillDropDownList_Empty();
                return View(_costingmodel);
            }
            catch (Exception ex)
            {
                return Json("OrderBOM " + ex.Message);
            }
        }

        public JsonResult GetOrderNoList(long buyerid)
        {
            try
            {
                return Json(_ibom.GetOrderNoList(buyerid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetOrderNoList " + ex.Message);
            }
        }

        public ActionResult OrderBOM_Partial(long id)
        {
            try
            {
                CostingModel _costmodel;
                List<ViewOrderBOMSUM> _orderBomsum = new List<ViewOrderBOMSUM>();
                _orderBomsum = _ibom.GetOrderBOMSum(id).Result;

                List<OrderBOMSUM> listorderbomsum = new List<OrderBOMSUM>();
                OrderBOMSUM orderbomsum;

                for (int i = 0; i < _orderBomsum.Count; i++)
                {
                    orderbomsum = new OrderBOMSUM();
                    orderbomsum.RMCode = _orderBomsum[i].RMCode;
                    orderbomsum.CategoryName = _orderBomsum[i].CategoryName;
                    orderbomsum.SubCategoryName = _orderBomsum[i].SubCategoryName;
                    orderbomsum.Full_Name = _orderBomsum[i].Full_Name;
                    orderbomsum.RequiredQty = _orderBomsum[i].Required;
                    orderbomsum.CostUnitSName = _orderBomsum[i].CostUnitSName;
                    orderbomsum.RItemID = _orderBomsum[i].RItemID;
                    orderbomsum.Title = _orderBomsum[i].Title;
                    orderbomsum.ReserveQty = _orderBomsum[i].ReserveStock;
                    orderbomsum.CurrentQty = _orderBomsum[i].CurrentStock - _orderBomsum[i].ReserveStock;
                    lock (listorderbomsum)
                    {
                        listorderbomsum.Add(orderbomsum);
                    }
                }
                _costmodel = new CostingModel();
                _costmodel.OrderMasterId = id;
                _costmodel.OrderBOMSUM = listorderbomsum;
                return View("_OrderBOM", _costmodel);
            }
            catch (Exception ex)
            {
                return Json("OrderBOM_Partial " + ex.Message);
            }
        }

        public ActionResult OrderItemInBOM(CostingSearch obj)
        {
            try
            {
                List<ViewOrderBOM> _lstViewOrderBOM = _ibom.OrderItemInBOM(obj).Result;
                return PartialView("_OrderItemInBOM", _lstViewOrderBOM);
            }
            catch (Exception ex)
            {
                return Json("OrderItemInBOM " + ex.Message);
            }
        }

        public ActionResult OrderBOMSUMPrint(long id)
        {
            try
            {
                ReportClass rptH = new ReportClass();
                IEnumerable<ViewOrderBOMSUM> data = _ibom.GetOrderBOMSum(id).Result;
                DataTable table = new DataTable();
                table.TableName = "ViewOrderBOMSUM";
                using (var reader = ObjectReader.Create(data))
                {
                    table.Load(reader);
                }

                table.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewOrderBOMSUM.xml"), XmlWriteMode.WriteSchema);
                rptH.FileName = Path.Combine(_env.WebRootPath, "crystal/rpt/RPTOrderBOMSum.rpt");

                rptH.Load();
                rptH.SetDataSource(table);
                Stream stream = rptH.ExportToStream(ExportFormatType.PortableDocFormat);
                return File(stream, "application/pdf");
            }
            catch (Exception ex)
            {
                return Json("OrderBOMSUMPrint " + ex.Message);
            }
        }

        public ActionResult GetSupplierRecord(long rmid, double qty, string unit)
        {
            try
            {
                CostingModel _costmodel;
                List<CostingModel> _listcostM = new List<CostingModel>();
                List<ViewRMSupplier> listVrmsupp = new List<ViewRMSupplier>();
                listVrmsupp = _ibom.GetSupplierRecord(rmid).Result;
                for (int i = 0; i < listVrmsupp.Count; i++)
                {
                    _costmodel = new CostingModel();
                    _costmodel.SupplierName = listVrmsupp[i].SupplierName;
                    _costmodel.MinDays = listVrmsupp[i].MinDays;
                    _costmodel.Rate = listVrmsupp[i].Price;
                    _costmodel.SupplierId = listVrmsupp[i].SupplierId;
                    _costmodel.RItem_ID = listVrmsupp[i].RItem_Id;
                    _costmodel.RawMaterial = listVrmsupp[i].Full_Name;
                    _costmodel.RequiredQty = qty;
                    _costmodel.Unit = unit;
                    lock (_listcostM)
                    {
                        _listcostM.Add(_costmodel);
                    }
                }
                return View("_OrderBOMSuppRec", _listcostM);
            }
            catch (Exception ex)
            {
                return Json("GetSupplierRecord " + ex.Message);
            }
        }

        public JsonResult GetPOFromOrderBOM([FromBody] POModel pomodel)
        {
            try
            {
                List<TempPOChild> listtempPochild = new List<TempPOChild>();
                TempPOChild tpochild;
                for (int i = 0; i < pomodel.POChildModel.Count; i++)
                {
                    tpochild = new TempPOChild();
                    tpochild.SNo = pomodel.POChildModel[i].SNo;
                    tpochild.RItem_Id = pomodel.POChildModel[i].RItem_Id;
                    tpochild.Qty = pomodel.POChildModel[i].Qty;
                    tpochild.Rate = pomodel.POChildModel[i].Rate;
                    tpochild.Amount = pomodel.POChildModel[i].Amount;
                    tpochild.Unit = pomodel.POChildModel[i].Unit;
                    tpochild.RDesc = pomodel.POChildModel[i].RDesc;
                    tpochild.SupplierID = pomodel.POChildModel[i].SupplierId;
                    lock (listtempPochild)
                    {
                        listtempPochild.Add(tpochild);
                    }
                }
                string del = _ibom.DeleteTempPOChild().Result;
                string result = _ibom.SaveTempPOChild(listtempPochild).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("GetPOFromOrderBOM " + ex.Message);
            }
        }

        //workplan bom
        public ActionResult WorkPlanBOM()
        {
            try
            {
                CostingModel _costmodel = new CostingModel();
                _costmodel.PlanNoList = Helper.ConvertObjectToSelectList(_ibom.GetPlanNoList().Result);
                return View(_costmodel);
            }
            catch (Exception ex)
            {
                return Json("WorkPlanBOM " + ex.Message);
            }
        }

        public ActionResult GetWorkPlanRMDetails(long planid)
        {
            try
            {
                List<ViewWorkPlanBOM> listVworkplan = new List<ViewWorkPlanBOM>();
                listVworkplan = _ibom.GetWorkPlanRMDetails(planid).Result;
                List<OrderBOMSUM> listorderbomsum = new List<OrderBOMSUM>();
                OrderBOMSUM orderbomsum;
                for (int i = 0; i < listVworkplan.Count; i++)
                {
                    orderbomsum = new OrderBOMSUM();
                    orderbomsum.CategoryName = listVworkplan[i].CategoryName;
                    orderbomsum.SubCategoryName = listVworkplan[i].SubCategoryName;
                    orderbomsum.RMCode = listVworkplan[i].Code;
                    orderbomsum.Full_Name = listVworkplan[i].Full_Name;
                    orderbomsum.RequiredQty = listVworkplan[i].Required;
                    orderbomsum.CostUnitSName = listVworkplan[i].CostUnitSName;
                    orderbomsum.RItemID = listVworkplan[i].RItemID;
                    orderbomsum.Title = listVworkplan[i].Title;
                    orderbomsum.ReserveQty = listVworkplan[i].ReserveQty;
                    orderbomsum.IssueQty = listVworkplan[i].IssueQty;
                    orderbomsum.RMStock = listVworkplan[i].RMStock;
                    orderbomsum.BalanceQty = listVworkplan[i].Required - listVworkplan[i].IssueQty;

                    lock (listorderbomsum)
                    {
                        listorderbomsum.Add(orderbomsum);
                    }
                }
                CostingModel _costmodel = new CostingModel();
                _costmodel.OrderBOMSUM = listorderbomsum;
                _costmodel.OrderNo = listVworkplan.FirstOrDefault().OrderNo;
                _costmodel.BuyerCode = listVworkplan.FirstOrDefault().BuyerCode;
                return PartialView("_WorkPlanBOM", _costmodel);
            }
            catch (Exception ex)
            {
                return Json("GetWorkPlanRMDetails " + ex.Message);
            }
        }

        public JsonResult RefreshWorkplan()
        {
            try
            {
                return Json(_ibom.GetPlanNoList().Result);
            }
            catch (Exception ex)
            {
                return Json("RefreshWorkplan " + ex.Message);
            }
        }

        [HttpGet]
        public ActionResult MultipleOrderIndent()
        {
            try
            {
                _costingmodel = new CostingModel();
                _costingmodel.OrderNoList = Helper.ConvertObjectToSelectList(_ibom.GetOrderNoListWithBuyer().Result);
                return View(_costingmodel);
            }
            catch (Exception ex)
            {
                return Json("OrderBOM " + ex.Message);
            }
        }

        public ActionResult MultipleOrderIndent_Partial(long[] OrderMasterId)
        {
            try
            {
                CostingModel _costmodel;
                List<ViewOrderBOMSUM> _orderBomsum = new List<ViewOrderBOMSUM>();
                _orderBomsum = _ibom.MultipleOrderIndent_Partial(OrderMasterId).Result;

                List<OrderBOMSUM> listorderbomsum = new List<OrderBOMSUM>();
                OrderBOMSUM orderbomsum;

                foreach (var order in _orderBomsum)
                {
                    orderbomsum = new OrderBOMSUM();
                    orderbomsum.RMCode = order.RMCode;
                    orderbomsum.CategoryName = order.CategoryName;
                    orderbomsum.SubCategoryName = order.SubCategoryName;
                    orderbomsum.Full_Name = order.Full_Name;
                    orderbomsum.RequiredQty = order.Required;
                    orderbomsum.CostUnitSName = order.CostUnitSName;
                    orderbomsum.RItemID = order.RItemID;
                    orderbomsum.Title = order.Title;
                    orderbomsum.CurrentQty = order.CurrentStock - order.ReserveStock;
                    lock (listorderbomsum)
                    {
                        listorderbomsum.Add(orderbomsum);
                    }
                }
                _costmodel = new CostingModel();
                _costmodel.OrderBOMSUM = listorderbomsum;
                return View("_MultipleOrderIndent", _costmodel);
            }
            catch (Exception ex)
            {
                return Json("MultipleOrderIndent_Partial " + ex.Message);
            }
        }

        [HttpGet]
        public ActionResult GetReserveStock(double RequiredQty, double StockQty, long RitemId, long OrderId)
        {
            try
            {
                CostingModel _costingmodel = new CostingModel();
                _costingmodel.RequiredQty = RequiredQty;
                _costingmodel.StockQty = StockQty;
                _costingmodel.RitemId = RitemId;
                _costingmodel.OrderId = OrderId;
                return PartialView("_ReserveStock", _costingmodel);
            }
            catch (Exception ex)
            {
                return Json("GetReserveStock " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult SaveReserveStock([FromBody] CostingModel _costingmodel)
        {
            try
            {
                ReserveStockMaster _reserveMaster = new ReserveStockMaster();
                _reserveMaster.ReserveId = _ibom.GetNewReserveStockId().Result;
                _reserveMaster.ReserveNo = "-";
                _reserveMaster.ReserveDate = DateTime.Now.Date;
                _reserveMaster.ReserveQty = _costingmodel.ReserveQty;
                _reserveMaster.SupplierId = _costingmodel.SupplierId;
                _reserveMaster.RitemId = _costingmodel.RitemId;
                _reserveMaster.FitemId = _costingmodel.FitemId;
                _reserveMaster.OrderId = _costingmodel.OrderId;
                _reserveMaster.ReserveStatus = _costingmodel.ReserveStatus;
                _reserveMaster.SessionYear = Helper.Create_Session();
                _reserveMaster.UserId = HttpContext.Session.GetInt32("userid").Value;
                string result = _ibom.PostReserveStock(_reserveMaster).Result;
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("SaveReserveStock " + ex.Message);
            }
        }

        public ActionResult ReserveReportList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("ReserveReportList " + ex.Message);
            }
        }

        public ActionResult ReserveReportList_Partial(string search)
        {
            try
            {
                return PartialView("_ReserveReportList", _ibom.GetReserveReportList(search).Result);
            }
            catch (Exception ex)
            {
                return Json("ReserveReportList_Partial " + ex.Message);
            }
        }

        public JsonResult PutReserveStatus(long reserveid)
        {
            try
            {
                return Json(_ibom.PutReserveStatus(reserveid).Result);
            }
            catch (Exception ex)
            {
                return Json("PutReserveStatus " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult SaveRequisition([FromBody] CostingModel _costingmodel)
        {
            try
            {
                APIPostResponse _oaPIPostResponse = new APIPostResponse();
                List<TempRequisitionRMDetails> listtemprequisitionrm = new List<TempRequisitionRMDetails>();
                TempRequisitionRMDetails trrmdetails;
                foreach (var onerow in _costingmodel.OrderBOMSUM)
                {
                    trrmdetails = new TempRequisitionRMDetails();
                    trrmdetails.SNo = onerow.SNo;
                    trrmdetails.PlanNo = onerow.PlanNo;
                    trrmdetails.CategoryName = onerow.CategoryName;
                    trrmdetails.SubCategoryName = onerow.SubCategoryName;
                    trrmdetails.RMCode = onerow.RMCode;
                    trrmdetails.Full_Name = onerow.Full_Name;
                    trrmdetails.RequiredQty = onerow.RequiredQty;
                    trrmdetails.CostUnitSName = onerow.CostUnitSName;
                    trrmdetails.ReserveQty = onerow.ReserveQty;
                    trrmdetails.IssueQty = onerow.IssueQty;
                    trrmdetails.BalanceQty = onerow.BalanceQty;
                    trrmdetails.RMStock = onerow.RMStock;
                    trrmdetails.Title = onerow.Title;
                    trrmdetails.PlanId = onerow.PlanId;
                    trrmdetails.OrderNo = onerow.OrderNo;
                    trrmdetails.BuyerCode = onerow.BuyerCode;
                    lock (listtemprequisitionrm)
                    {
                        listtemprequisitionrm.Add(trrmdetails);
                    }
                }
                _oaPIPostResponse = _ibom.SaveTempRequisitionRMDetails(listtemprequisitionrm).Result;
                return Json(_oaPIPostResponse);
            }
            catch (Exception ex)
            {
                return Json("GetPOFromOrderBOM " + ex.Message);
            }
        }

    }
}