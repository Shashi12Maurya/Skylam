using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.RMStock.Models;
using FastMember;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;

namespace ERP.Web.Areas.RMStock.Controllers
{
    [AuthLogin]
    [Area("RMStock")]
    public class RMStockController : Controller
    {
        RMStockModel _RmStockmodel = new RMStockModel();
        IHostingEnvironment _env;
        IRMStockContract _irmstock;

        public RMStockController(IHostingEnvironment env, IRMStockContract rmsc)
        {
            _env = env;
            _irmstock = rmsc;
        }

        public JsonResult GetRMSubCategoryList(long rmcatid)
        {
            try
            {
                return Json(_irmstock.GetRMSubCategoryList(rmcatid).Result);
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
                return Json(_irmstock.GetRMList(rmscatid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetRMList " + ex.Message);
            }
        }

        public ActionResult RMStock()
        {
            try
            {
                _RmStockmodel = new RMStockModel();
                _RmStockmodel.RMCategoryList = Helper.ConvertObjectToSelectList(_irmstock.GetRMCategoryList().Result);
                _RmStockmodel.RMSubCategoryList = Helper.FillDropDownList_Empty();
                _RmStockmodel.RMList = Helper.ConvertObjectToSelectList(_irmstock.GetRMList().Result);
                _RmStockmodel.StockFilterList = Helper.FillDropDownList_StockFilter();
                _RmStockmodel.StoreList = Helper.ConvertObjectToSelectList(_irmstock.GetStoreList().Result);
                _RmStockmodel.BranchList = Helper.ConvertObjectToSelectList(_irmstock.GetBranchList().Result);
                return View(_RmStockmodel);
            }
            catch (Exception ex)
            {
                return Json("RMStock " + ex.Message);
            }
        }

        public ActionResult RMStock_Partial(RMSearch rms)
        {
            try
            {
                List<ViewRMStock> _listViewRMStock = _irmstock.GetViewRMCurrentStock(rms).Result;
                return View("_RMStock", _listViewRMStock);
            }
            catch (Exception ex)
            {
                return Json("RMStock_Partial " + ex.Message);
            }
        }

        public ActionResult RMRackStock_Partial(long ritemid, int storeid, int branchid)
        {
            try
            {
                List<ViewRMStockRackWise> _vRmStockRackWise = new List<ViewRMStockRackWise>();
                _vRmStockRackWise = _irmstock.GetViewRMStockRackWise(ritemid, storeid, branchid).Result;
                return View("_RMRackStock", _vRmStockRackWise);
            }
            catch (Exception ex)
            {
                return Json("RMRackStock_Partial " + ex.Message);
            }
        }
        public ActionResult RawmaterialRackStock_Partial(long ritemid)
        {
            try
            {
                List<ViewRMStockRackWise> _vRmStockRackWise = new List<ViewRMStockRackWise>();
                _vRmStockRackWise = _irmstock.GetViewRawMateriaStockRackWise(ritemid).Result;
                return View("_RMRackStock", _vRmStockRackWise);
            }
            catch (Exception ex)
            {
                return Json("RMRackStock_Partial " + ex.Message);
            }
        }

        public ActionResult RMStockPrint(long rmcatid, long rmscatid, string rmcode, string rmname, int storeid, int branchid, int stockfilterid)
        {
            try
            {
                RMSearch rms = new RMSearch();
                rms.RMCategory_ID = rmcatid;
                rms.RMSubCategory_ID = rmscatid;
                rms.RMCode = rmcode;
                rms.RMName = rmname;
                rms.StoreId = storeid;
                rms.BranchId = branchid;
                rms.StockFilterId = stockfilterid;

                ReportClass rptH = new ReportClass();
                IEnumerable<ViewRMStock> data = _irmstock.GetViewRMCurrentStock(rms).Result;
                DataTable table = new DataTable();
                table.TableName = "ViewRMStock";
                using (var reader = ObjectReader.Create(data))
                {
                    table.Load(reader);
                }
                table.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewRMStock.xml"), XmlWriteMode.WriteSchema);
                rptH.FileName = Path.Combine(_env.WebRootPath, "crystal/rpt/RMStockPrint.rpt");
                rptH.Load();
                rptH.SetDataSource(table);
                Stream stream = rptH.ExportToStream(ExportFormatType.PortableDocFormat);
                return File(stream, "application/pdf");
            }
            catch (Exception ex)
            {
                return Json("RMStockPrint " + ex.Message);
            }
        }

        public ActionResult RMMovement()
        {
            try
            {
                RMSearch RMS = new RMSearch();
                RMS.CreateDateFrom = DateTime.Now.Date;
                RMS.CreateDateTo = DateTime.Now.Date;
                return View(RMS);
            }
            catch (Exception ex)
            {
                return Json("RMMovement " + ex.Message);
            }
        }

        public ActionResult RMMovementList_Partial(RMSearch RMS)
        {
            try
            {
                List<RMMovement> _list = new List<RMMovement>();
                _list = _irmstock.GetRMMovement(RMS).Result;
                return View("_RMMovement", _list);
            }
            catch (Exception ex)
            {
                return Json("RMMovementList_Partial " + ex.Message);
            }
        }

        public ActionResult RMMovementPrint()
        {
            try
            {
                ReportClass rptH = new ReportClass();
                IEnumerable<RMMovement> data = _irmstock.RMMovementPrint().Result;
                DataTable table = new DataTable();
                table.TableName = "RMMovement";
                using (var reader = ObjectReader.Create(data))
                {
                    table.Load(reader);
                }
                table.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/RMMovement.xml"), XmlWriteMode.WriteSchema);
                rptH.FileName = Path.Combine(_env.WebRootPath, "crystal/rpt/RPTRMMovement.rpt");
                rptH.Load();
                rptH.SetDataSource(table);
                Stream stream = rptH.ExportToStream(ExportFormatType.PortableDocFormat);
                return File(stream, "application/pdf");
            }
            catch (Exception ex)
            {
                return Json("RMMovementPrint " + ex.Message);
            }
        }

        public ActionResult RMLedger(long id)
        {
            try
            {
                //_RmStockmodel = new RMStockModel();
                //_RmStockmodel.RMCategoryList = Helper.ConvertObjectToSelectList(_irmstock.GetRMCategoryList().Result);
                //_RmStockmodel.RMSubCategoryList = Helper.FillDropDownList_Empty();
                //_RmStockmodel.RMList = Helper.FillDropDownList_Empty();
                //_RmStockmodel.RMStockDate = DateTime.Now.Date;
                //_RmStockmodel.RMStockDateTo = DateTime.Now.Date;
                //return View(_RmStockmodel);
                _RmStockmodel = new RMStockModel();
                _RmStockmodel.RMList = Helper.ConvertObjectToSelectList(_irmstock.GetRMList().Result);
                _RmStockmodel.StoreList = Helper.ConvertObjectToSelectList(_irmstock.GetStoreList().Result);
                _RmStockmodel.BranchList = Helper.ConvertObjectToSelectList(_irmstock.GetBranchList().Result);
                _RmStockmodel.RMStockDate = DateTime.Now.Date;
                _RmStockmodel.RitemID = id;
                _RmStockmodel.RMStockDateTo = DateTime.Now.Date;
                return View(_RmStockmodel);
            }
            catch (Exception ex)
            {
                return Json("RMLedger " + ex.Message);
            }
        }

        public ActionResult RMLedger_Partial(RMSearch rms)
        {
            try
            {
                List<ViewRMLedger> _listViewRMLedger = FuncRMLedger(rms);
                return View("_RMLedger", _listViewRMLedger);
            }
            catch (Exception ex)
            {
                return Json("RMLedger_Partial " + ex.Message);
            }
        }

        public ActionResult RMLedgerPrint(long ritemid, DateTime Fromdt, DateTime ToDate, int IsFromDt, int IsToDt)
        {
            try
            {
                RMSearch rms = new RMSearch();
                rms.RItemId = ritemid;
                rms.CreateDateFrom = Fromdt;
                rms.CreateDateTo = ToDate;
                rms.ChkCreateDateFromInt = IsFromDt;
                rms.ChkCreateDateToInt = IsToDt;

                ReportClass rptH = new ReportClass();
                IEnumerable<ViewRMLedger> data = FuncRMLedger(rms);
                DataTable table = new DataTable();
                table.TableName = "ViewRMLedger";
                using (var reader = ObjectReader.Create(data))
                {
                    table.Load(reader);
                }
                table.WriteXml(Path.Combine(_env.WebRootPath, "crystal/xml/ViewRMLedger.xml"), XmlWriteMode.WriteSchema);
                rptH.FileName = Path.Combine(_env.WebRootPath, "crystal/rpt/RMLedgerPrint.rpt");
                rptH.Load();
                rptH.SetDataSource(table);
                Stream stream = rptH.ExportToStream(ExportFormatType.PortableDocFormat);
                return File(stream, "application/pdf");
            }
            catch (Exception ex)
            {
                return Json("RMLedgerPrint " + ex.Message);
            }
        }

        private List<ViewRMLedger> FuncRMLedger(RMSearch rms)
        {
            List<ViewRMLedger> _listViewRMLedger = _irmstock.GetViewRMLedger(rms).Result;
            double DayOpeningBalance = 0;

            ViewRMLedger _ViewRMLedger = new ViewRMLedger();
            if (rms.ChkCreateDateFromInt == 1)
            {
                DayOpeningBalance = _irmstock.GetViewRMLedgerOPOnDate(rms).Result;
                _ViewRMLedger = new ViewRMLedger();
                _ViewRMLedger.RecordName = "Day Opening Stock";
                _ViewRMLedger.RecordType = 0;
                _ViewRMLedger.OperationName = "IN";
                _ViewRMLedger.OperationType = 500;
                _ViewRMLedger.RecordMasterId = 500;
                _ViewRMLedger.RecordDate = rms.CreateDateFrom;
                _ViewRMLedger.RecordNo = "-";
                _ViewRMLedger.UserID = 500;
                _ViewRMLedger.RecordChildId = 500;
                _ViewRMLedger.RitemId = 500;
                _ViewRMLedger.SupplierId = 500;
                _ViewRMLedger.RackId = 500;
                _ViewRMLedger.LotNo = "";
                _ViewRMLedger.INQty = 0;
                _ViewRMLedger.OUTQty = 0;
                _ViewRMLedger.Rate = 0;
                _ViewRMLedger.Amount = 0;
                _ViewRMLedger.Stock = DayOpeningBalance;
                if (_listViewRMLedger.Count > 0)
                {
                    _ViewRMLedger.USName = _listViewRMLedger[0].USName;
                    _listViewRMLedger.Insert(0, _ViewRMLedger);

                }
                else
                {
                    _ViewRMLedger.USName = "-";
                    _listViewRMLedger.Add(_ViewRMLedger);
                }
            }

            if (_listViewRMLedger.Count > 0)
            {
                //ViewRMLedger _ViewRMLedger = new ViewRMLedger();
                //if (rms.ChkCreateDateFromInt == 1)
                //{
                //    DayOpeningBalance = _irmstock.GetViewRMLedgerOPOnDate(rms).Result;
                //    _ViewRMLedger = new ViewRMLedger();
                //    _ViewRMLedger.RecordName = "Day Opening Stock";
                //    _ViewRMLedger.RecordType = 0; // for day opening stock only
                //    _ViewRMLedger.OperationName = "IN";
                //    _ViewRMLedger.OperationType = 500;
                //    _ViewRMLedger.RecordMasterId = 500;
                //    _ViewRMLedger.RecordDate = rms.CreateDateFrom;
                //    _ViewRMLedger.RecordNo = "-";
                //    _ViewRMLedger.UserID = 500;
                //    _ViewRMLedger.RecordChildId = 500;
                //    _ViewRMLedger.RitemId = 500;
                //    _ViewRMLedger.SupplierId = 500;
                //    _ViewRMLedger.RackId = 500;
                //    _ViewRMLedger.LotNo = "";
                //    _ViewRMLedger.INQty = 0;
                //    _ViewRMLedger.OUTQty = 0;
                //    _ViewRMLedger.Rate = 0;
                //    _ViewRMLedger.Amount = 0;
                //    _ViewRMLedger.Stock = DayOpeningBalance;
                //    _ViewRMLedger.USName = _listViewRMLedger[0].USName;
                //    _listViewRMLedger.Insert(0, _ViewRMLedger);
                //}

                double total_inqty = 0;
                double total_outqty = 0;
                double stock = 0;
                foreach (ViewRMLedger l in _listViewRMLedger)
                {
                    if (l.RecordType == 0) // for day opening stock only
                    {
                        total_inqty += DayOpeningBalance; // DayOpeningBalance is inqty for stock cloumn in display
                        total_outqty += 0;
                        stock = total_inqty - total_outqty;
                        l.Stock = stock;
                    }
                    else
                    {
                        total_inqty += l.INQty;
                        total_outqty += l.OUTQty;
                        stock = total_inqty - total_outqty;
                        l.Stock = stock;
                    }
                }

                ////_ViewRMLedger = new ViewRMLedger();
                ////_ViewRMLedger.RecordName = "Total";
                ////_ViewRMLedger.RecordType = 500;
                ////_ViewRMLedger.OperationName = "Total";
                ////_ViewRMLedger.OperationType = 500;
                ////_ViewRMLedger.RecordMasterId = 500;
                ////_ViewRMLedger.RecordDate = DateTime.Now.Date;
                ////_ViewRMLedger.RecordNo = "Total";
                ////_ViewRMLedger.UserID = 500;
                ////_ViewRMLedger.RecordChildId = 500;
                ////_ViewRMLedger.RitemId = 500;
                ////_ViewRMLedger.SupplierId = 500;
                ////_ViewRMLedger.RackId = 500;
                ////_ViewRMLedger.LotNo = "Total";
                ////_ViewRMLedger.INQty = total_inqty;
                ////_ViewRMLedger.OUTQty = total_outqty;
                ////_ViewRMLedger.Rate = 0;
                ////_ViewRMLedger.Amount = 0;
                ////_ViewRMLedger.Stock = stock;
                //_listViewRMLedger.Add(_ViewRMLedger);
            }
            return _listViewRMLedger;
        }

        public ActionResult RMStockRackWise()
        {
            try
            {
                _RmStockmodel = new RMStockModel();
                _RmStockmodel.RMCategoryList = Helper.ConvertObjectToSelectList(_irmstock.GetRMCategoryList().Result);
                _RmStockmodel.RMSubCategoryList = Helper.FillDropDownList_Empty();
                _RmStockmodel.RMList = Helper.ConvertObjectToSelectList(_irmstock.GetRMList().Result);
                _RmStockmodel.StockFilterList = Helper.FillDropDownList_StockFilter();
                _RmStockmodel.StoreList = Helper.ConvertObjectToSelectList(_irmstock.GetStoreList().Result);
                _RmStockmodel.RackList = Helper.ConvertObjectToSelectList(_irmstock.GetRackList().Result);
                return View(_RmStockmodel);
            }
            catch (Exception ex)
            {
                return Json("RMStockRackWise " + ex.Message);
            }
        }

        public ActionResult RMStockRackWise_Partial(RMSearch rms)
        {
            try
            {
                List<ViewRMStockRackWise> _listViewRMStockRackWise = _irmstock.GetViewRMStockRackWise(rms).Result;
                return View("_RMStockRackWise", _listViewRMStockRackWise);
            }
            catch (Exception ex)
            {
                return Json("RMStockRackWise_Partial " + ex.Message);
            }
        }


        public ActionResult RMStatus()
        {
            try
            {
                _RmStockmodel = new RMStockModel();
                _RmStockmodel.RMCategoryList = Helper.ConvertObjectToSelectList(_irmstock.GetRMCategoryList().Result);
                _RmStockmodel.RMSubCategoryList = Helper.FillDropDownList_Empty();
                _RmStockmodel.RMList = Helper.FillDropDownList_Empty();
                _RmStockmodel.StockFilterList = Helper.FillDropDownList_StockFilter();
                //_RmStockmodel.StoreList = Helper.ConvertObjectToSelectList(_irmstock.GetStoreList().Result);
                return View(_RmStockmodel);
            }
            catch (Exception ex)
            {
                return Json("RMStatus " + ex.Message);
            }
        }

        public ActionResult RMStatus_Partial(RMSearch rms)
        {
            try
            {
                List<ViewRMStatus> _listViewRMStatus = _irmstock.GetViewRMStatus(rms).Result;
                return View("_RMStatus", _listViewRMStatus);
            }
            catch (Exception ex)
            {
                return Json("RMStatus_Partial " + ex.Message);
            }
        }

        public ActionResult CalculateStatus()
        {
            try
            {
                string res = _irmstock.CalculateRMStatus().Result;
                return Json(res);
            }
            catch (Exception ex)
            {
                return Json("CalculateStatus " + ex.Message);
            }
        }


        public ActionResult _WPBomPendingRM(RMSearch rms)
        {
            try
            {
                List<ViewWorkPlanBOMRuning> _list = _irmstock.GetViewWorkPlanBOMRuning(rms).Result;
                if (_list == null) { return Json("No record found."); }
                return PartialView("_WPBomPendingRM", _list);
            }
            catch (Exception ex)
            {
                return Json("_WPBomPendingRM" + ex.Message);
            }
        }
        public ActionResult _SaleOrderItemBalBOM(RMSearch rms)
        {
            try
            {
                List<ViewSaleOrderItemBalBOM> _list = _irmstock.GetViewSaleOrderItemBalBOM(rms).Result;
                if (_list == null) { return Json("No record found."); }
                return PartialView("_SaleOrderItemBalBOM", _list);
            }
            catch (Exception ex)
            {
                return Json("_SaleOrderItemBalBOM" + ex.Message);
            }
        }
        public ActionResult RMDeadStock()
        {
            try
            {
                _RmStockmodel = new RMStockModel();
                _RmStockmodel.RMCategoryList = Helper.ConvertObjectToSelectList(_irmstock.GetRMCategoryList().Result);
                _RmStockmodel.RMSubCategoryList = Helper.FillDropDownList_Empty();
                _RmStockmodel.RMList = Helper.ConvertObjectToSelectList(_irmstock.GetRMList().Result);
                return View(_RmStockmodel);
            }
            catch (Exception ex)
            {
                return Json("RMDeadStock " + ex.Message);
            }
        }

        public ActionResult RMDeadStock_Partial(RMSearch rms)
        {
            try
            {
                List<ViewRMDeadStock> _listViewRMDeadStock = _irmstock.GetViewRMDeadStock(rms).Result;
                return View("_RMDeadStock", _listViewRMDeadStock);
            }
            catch (Exception ex)
            {
                return Json("RMDeadStock_Partial " + ex.Message);
            }
        }

        public ActionResult DeadStockDetails_Partial(long ritemid)
        {
            try
            {
                List<ViewRMDeadStockBase> _vRmDeadStock = new List<ViewRMDeadStockBase>();
                _vRmDeadStock = _irmstock.GetViewRMDeadStockBase(ritemid).Result;
                return View("_RMDeadStockDetails", _vRmDeadStock);
            }
            catch (Exception ex)
            {
                return Json("DeadStockDetails_Partial " + ex.Message);
            }
        }
        public ActionResult RMStockByDate()
        {
            try
            {
                _RmStockmodel = new RMStockModel();
                _RmStockmodel.StoreList = Helper.ConvertObjectToSelectList(_irmstock.GetStoreList().Result);
                _RmStockmodel.BranchList = Helper.ConvertObjectToSelectList(_irmstock.GetBranchList().Result);
                _RmStockmodel.RMStockDate = DateTime.Now.Date;
                return View(_RmStockmodel);
            }
            catch (Exception ex)
            {
                return Json("RMMovement " + ex.Message);
            }
        }

        public ActionResult RMStockByDateList_Partial(RMSearch RMS)
        {
            try
            {
                List<ViewRMLedger> _list = new List<ViewRMLedger>();
                _list = _irmstock.GetRMStockDateList(RMS).Result;
                return View("_RMStockByDate", _list);
            }
            catch (Exception ex)
            {
                return Json("RMMovementList_Partial " + ex.Message);
            }
            //try
            //{
            //    List<RMStockAsOnDate> _list = new List<RMStockAsOnDate>();
            //    _list = _irmstock.GetRMStockDateList(RMS).Result;
            //    return View("_RMStockByDate", _list);
            //}
            //catch (Exception ex)
            //{
            //    return Json("RMMovementList_Partial " + ex.Message);
            //}
        }

        public ActionResult CalculateRMStockByDateList_Partial(RMSearch RMS)
        {
            try
            {
                string res = _irmstock.CalculateRMStockDateList(RMS).Result;
                return Json(res);
            }
            catch (Exception ex)
            {
                return Json("CalculateRMStockByDateList_Partial " + ex.Message);
            }
        }

        #region RackView
        public ActionResult RackView()
        {
            try
            {
                _RmStockmodel = new RMStockModel();
                _RmStockmodel.StoreList = Helper.ConvertObjectToSelectList(_irmstock.GetStoreList().Result);
                return View(_RmStockmodel);
            }
            catch (Exception ex)
            {
                return Json("RackView " + ex.Message);
            }
        }
        [HttpPost]
        public ActionResult RackView_Partial(RMSearch values)
        {
            try
            {
                _RmStockmodel = new RMStockModel();
                return View("_RackView", _irmstock.GetRackMasterList(values).Result);
            }
            catch (Exception ex)
            {
                return Json("RackView_Partial " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult GetRackStockForView(RMSearch values)
        {
            try
            {
                List<ViewRMStockRackWise> _listViewRMStockRackWise = _irmstock.GetViewRMStockRackWise(values).Result;
                return View("_RackRMView", _listViewRMStockRackWise);
            }
            catch (Exception ex)
            {
                return Json("GetRackStockForView " + ex.Message);
            }
        }
        #endregion

    }
}
