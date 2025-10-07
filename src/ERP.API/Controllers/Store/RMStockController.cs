using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class RMStockController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public RMStockController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        //GET api/values
        [HttpGet]
        public IQueryable<ViewRMStock> Get()
        {
            return _context.ViewRMStock
                .OrderByDescending(x => x.RItem_Id)
                .AsQueryable();

            //return _context.ViewOpStockDetails.OrderByDescending(x=> x.OpeningStockID).AsQueryable();
            //return _context.OpeningStockDetails.AsQueryable();
        }

        [HttpGet]
        [Route("{id}")]
        public IActionResult Get(long id)
        {
            try
            {
                return Ok(_context.ViewRMStock.Where(x => x.RItem_Id == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetViewRMCurrentStock/{rmcatid}/{rmscatid}/{ritemid}")]
        public IActionResult GetViewRMCurrentStock(long rmcatid, long rmscatid, long ritemid)
        {
            try
            {
                if (ritemid == 0 && rmscatid == 0)
                {
                    return Ok(_context.ViewRMStock.OrderBy(x => x.CategoryName).ThenBy(x => x.SubCategoryName).ThenBy(x => x.Full_Name)
                        .Where(x => x.CategoryID == rmcatid));

                }
                else if (ritemid == 0 && rmscatid != 0)
                {
                    return Ok(_context.ViewRMStock.OrderBy(x => x.CategoryName).ThenBy(x => x.SubCategoryName).ThenBy(x => x.Full_Name)
                        .Where(x => x.SubCategoryID == rmscatid));
                }
                else
                {
                    return Ok(_context.ViewRMStock.OrderBy(x => x.CategoryName).ThenBy(x => x.SubCategoryName).ThenBy(x => x.Full_Name)
                        .Where(x => x.RItem_Id == ritemid));
                }

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetViewRMStockRackWise/{ritemid}/{storeid}/{branchid}")]
        public IActionResult GetViewRMStockRackWise(long ritemid, int storeid, int branchid)
        {
            List<ViewRMStockRackWise> result = new List<ViewRMStockRackWise>();
            try
            {
                result = _context.ViewRMStockRackWise.OrderBy(x => x.SupplierName).ThenBy(x => x.RackNo)
                    .Where(x => x.RItem_Id == ritemid && x.StoreId == storeid && x.BranchId == branchid).ToList();

            }
            catch (Exception ex)
            {
                //return Ok(ex.InnerException);
            }
            return Ok(result);
        }

        [HttpPost]
        [Route("GetViewRMCurrentStock")]
        public IActionResult GetViewRMCurrentStock([FromBody] RMSearch RMS)
        {
            try
            {
                double grnrate = 0;
                double grnamount = 0;
                IQueryable<ViewRMStock> query = _context.ViewRMStock;
                if (RMS.StockFilterId > 0)
                {
                    //if (RMS.StockFilterId == 1)
                    //    query = query.Where(x => x.CurrentStock == RMS.RMCategory_ID); //All
                    //else 
                    if (RMS.StockFilterId == 2)
                        query = query.Where(x => x.CurrentStock > 0); //> 0
                    else if (RMS.StockFilterId == 3)
                        query = query.Where(x => x.CurrentStock == 0); //= 0
                }
                if (RMS.BranchId > 0)
                    query = query.Where(x => x.BranchId == RMS.BranchId);
                if (RMS.StoreId > 0)
                    query = query.Where(x => x.StoreId == RMS.StoreId);
                if (RMS.RMCategory_ID > 0)
                    query = query.Where(x => x.CategoryID == RMS.RMCategory_ID);
                if (RMS.RMSubCategory_ID > 0)
                    query = query.Where(x => x.SubCategoryID == RMS.RMSubCategory_ID);
                if (RMS.RItemId > 0)
                    query = query.Where(x => x.RItem_Id == RMS.RItemId);
                if (!string.IsNullOrEmpty(RMS.RMCode))
                    query = query.Where(x => x.Code.Contains(RMS.RMCode) || x.Name.Contains(RMS.RMName));
                if (!string.IsNullOrEmpty(RMS.RMName))
                    query = query.Where(x => x.Name.Contains(RMS.RMName));
                query = query.OrderBy(x => x.Code);
                var record = query.ToList();
                foreach (var onerow in record)
                {
                    double stock = onerow.CurrentStock;
                    grnrate = 0;
                    grnamount = 0;
                    if (stock > 0)
                    {
                        var grnchildvalues = _context.StoreKeepingChild.Where(x => x.RitemID == onerow.RItem_Id).OrderByDescending(x => x.StoreKeepingChildID).ToList();
                        foreach (var grnchild in grnchildvalues)
                        {
                            if (grnchild.StoreKeepingQty < stock)
                            {
                                //grnrate += grnchild.FUnitRate;
                                grnamount += grnchild.StoreKeepingQty * grnchild.Rate;
                                stock = stock - grnchild.StoreKeepingQty;
                            }
                            else
                            {
                                //grnrate += grnchild.FUnitRate;                              
                                grnamount += stock * grnchild.Rate;
                                break;
                            }
                           
                        }
                        onerow.GRNRate = grnchildvalues.Select(x=>x.Rate).LastOrDefault();
                        onerow.GRNAmount = grnamount;
                    }
                }

                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }



        [HttpGet]
        [Route("GetLotRMRate/{rmid}/{suppid}/{lotno}")]
        public IActionResult GetLotRMRate(long rmid, long suppid, string lotno)
        {
            try
            {
                double rmlotrate;
                var record = _context.ViewRMLotRate.Where(x => x.RitemID == rmid && x.SupplierID == suppid && x.LotNo == lotno).FirstOrDefault();
                if (record != null) { rmlotrate = record.Rate; }
                else
                {
                    var obj = _context.RitemMaster.Where(x => x.RitemId == rmid).FirstOrDefault();
                    rmlotrate = obj.CostPrice;
                }
                return Ok(rmlotrate);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //[Route("GetRMRackStockFromBatchLotNo/{rowidlotid}")]
        //public IActionResult GetRMRackStockFromBatchLotNo(long rowidlotid)
        //{
        //    try
        //    {
        //        double stock;
        //        var record = _context.ViewRMStockRackWise.Where(x => x.RowID == rowidlotid).SingleOrDefault();
        //        stock = record.CurrentStock;
        //        return Ok(stock);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}
        
        [HttpGet]
        [Route("GetRMRackStock/{ritemid}/{suppid}/{rackid}")]
        public IActionResult GetRMRackStock(long ritemid, long suppid, long rackid, string lotno)
        {
            try
            {
                double stock;
                var record = _context.ViewRMStockRackWise.Where(x => x.RItem_Id == ritemid && x.SupplierId == suppid && x.RackId == rackid && x.LotNo == lotno).FirstOrDefault();
                stock = record.CurrentStock;
                return Ok(stock);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //[HttpGet]
        //[Route("GetRMLotStock/{ritemid}/{suppid}/{rackid}/{BranchId}")]
        //public IActionResult GetRMLotStock(long ritemid, long suppid, long rackid,long branchid, string lotno)
        //{
        //    try
        //    {
        //        var record = _context.ViewRMStockRackWise.Where(x => x.RItem_Id == ritemid && x.SupplierId == suppid && x.RackId == rackid && x.LotNo == lotno && x.BranchId== branchid).SingleOrDefault();
        //        return Ok(record);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}
        [HttpGet]
        [Route("GetRMLotStock/{ritemid}/{suppid}/{rackid}")]
        public IActionResult GetRMLotStock(long ritemid, long suppid, long rackid, string lotno)
        {
            try
            {
                var record = _context.ViewRMStockRackWise.Where(x => x.RItem_Id == ritemid && x.SupplierId == suppid && x.RackId == rackid && x.LotNo == lotno).SingleOrDefault();
                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetBatch_LotNoFromRM_Supp_Rack/{ritemid}/{suppid}/{rackid}")]
        public IActionResult GetBatch_LotNoFromRM_Supp_Rack(long ritemid, long suppid, long rackid)
        {
            try
            {
                object batch_lotNoList;
                batch_lotNoList = _context.ViewRMStockRackWise.Where(x => x.RItem_Id == ritemid && x.SupplierId == suppid && x.RackId == rackid)
                                         .OrderBy(x => x.RowID)
                                         .Select(x => new { Id = x.RowID, Value = x.LotNo }).ToList();
                return Ok(batch_lotNoList);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("GetRMMovement")]
        public IActionResult GetRMMovement([FromBody] RMSearch RMS)
        {
            try
            {
                _context.Database.ExecuteSqlRaw("EXEC SPRMStockDateWise '" + string.Format("{0:dd/MMM/yyyy}", RMS.CreateDateFrom) + "','" + string.Format("{0:dd/MMM/yyyy}", RMS.CreateDateTo) + "' ");
                var record = _context.RMMovement.ToList();
                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("RMMovementPrint")]
        public IActionResult RMMovementPrint([FromBody] RMSearch RMS)
        {
            try
            {
                var record = _context.RMMovement.ToList();
                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("GetViewRMLedger")]
        public IActionResult GetViewRMLedger([FromBody] RMSearch RMS)
        {
            try
            {
                IQueryable<ViewRMLedger> query = _context.ViewRMLedger.Where(x => x.RitemId == RMS.RItemId);
                if (RMS.BranchId > 0)
                    query = query.Where(x => x.BranchId == RMS.BranchId);
                if (RMS.StoreId > 0)
                    query = query.Where(x => x.StoreId == RMS.StoreId);
                if (RMS.ChkCreateDateFromInt == 1)
                    query = query.Where(x => x.RecordDate >= RMS.CreateDateFrom);
                if (RMS.ChkCreateDateFromInt == 1 && RMS.ChkCreateDateToInt == 1)
                    query = query.Where(x => x.RecordDate >= RMS.CreateDateFrom && x.RecordDate <= RMS.CreateDateTo);
                query = query.OrderBy(x => x.RecordDate).ThenBy(x => x.RecordType).ThenBy(x => x.RecordMasterId);
                var record = query.ToList();

                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("GetViewRMLedgerOPOnDate")]
        public IActionResult GetViewRMLedgerOPOnDate([FromBody] RMSearch RMS)
        {
            try
            {
                double balance = 0;
                if (RMS.StoreId > 0)
                {
                    var totalinqty = _context.ViewRMLedger.Where(x => x.RitemId == RMS.RItemId && x.StoreId == RMS.StoreId).Where(x => x.RecordDate < RMS.CreateDateFrom).Sum(x => x.INQty);
                    var totalout = _context.ViewRMLedger.Where(x => x.RitemId == RMS.RItemId && x.StoreId == RMS.StoreId).Where(x => x.RecordDate < RMS.CreateDateFrom).Sum(x => x.OUTQty);
                    balance = totalinqty - totalout;

                }
                else
                {
                    var totalinqty = _context.ViewRMLedger.Where(x => x.RitemId == RMS.RItemId).Where(x => x.RecordDate < RMS.CreateDateFrom).Sum(x => x.INQty);
                    var totalout = _context.ViewRMLedger.Where(x => x.RitemId == RMS.RItemId).Where(x => x.RecordDate < RMS.CreateDateFrom).Sum(x => x.OUTQty);
                    balance = totalinqty - totalout;
                }


                return Ok(balance);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("GetViewRMStatus")]
        public IActionResult GetViewRMStatus([FromBody] RMSearch RMS)
        {
            try
            {
                IQueryable<ViewRMStatus> query = _context.ViewRMStatus;
                if (RMS.RMCategory_ID > 0)
                    query = query.Where(x => x.MasterBelongTo == RMS.RMCategory_ID);
                if (RMS.RMSubCategory_ID > 0)
                    query = query.Where(x => x.BelongTo == RMS.RMSubCategory_ID);
                if (RMS.RItemId > 0)
                    query = query.Where(x => x.RitemID == RMS.RItemId);
                if (!string.IsNullOrEmpty(RMS.RMCode))
                    query = query.Where(x => x.Code.Contains(RMS.RMCode));
                if (!string.IsNullOrEmpty(RMS.RMName))
                    query = query.Where(x => x.Code.Contains(RMS.RMName));

                query = query.OrderBy(x => x.Full_Name);
                var record = query.ToList();

                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("CalculateRMStatus")]
        public IActionResult CalculateRMStatus()
        {
            try
            {
                int sp_res = _context.Database.ExecuteSqlRaw("exec SP_RMStatus");
                return Ok("Calculation Complete.");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }


        [HttpPost]
        [Route("GetViewWorkPlanBOMRuning")]
        public IActionResult GetViewWorkPlanBOMRuning([FromBody] RMSearch RMS)
        {
            try
            {
                IQueryable<ViewWorkPlanBOMRuning> query = _context.ViewWorkPlanBOMRuning.Where(x => x.RItemID == RMS.RItemId && x.IssueQty < x.Required).OrderBy(x => x.PlanId);
                var record = query.ToList();
                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("GetViewSaleOrderItemBalBOM")]
        public IActionResult GetViewSaleOrderItemBalBOM([FromBody] RMSearch RMS)
        {
            try
            {
                IQueryable<ViewSaleOrderItemBalBOM> query = _context.ViewSaleOrderItemBalBOM.Where(x => x.RItemID == RMS.RItemId).OrderBy(x => x.Code).ThenBy(x => x.ProductSizeName);
                var record = query.ToList();
                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetViewRawMaterialStockRack/{ritemid}/{branchid}")]
        public IActionResult GetViewRawMaterialStockRack(long ritemid, long branchid)
        {
            List<ViewRMStockRackWise> result = new List<ViewRMStockRackWise>();
            try
            {
                result = _context.ViewRMStockRackWise.OrderBy(x => x.SupplierName).ThenBy(x => x.RackNo)
                    .Where(x => x.RItem_Id == ritemid && x.BranchId== branchid).ToList();

            }
            catch (Exception ex)
            {
                //return Ok(ex.InnerException);
            }
            return Ok(result);
        }

        [HttpGet]
        [Route("GetViewRawMaterialStockRack/{ritemid}")]
        public IActionResult GetViewRawMaterialStockRack(long ritemid)
        {
            List<ViewRMStockRackWise> result = new List<ViewRMStockRackWise>();
            try
            {
                result = _context.ViewRMStockRackWise.OrderBy(x => x.SupplierName).ThenBy(x => x.RackNo)
                    .Where(x => x.RItem_Id == ritemid).ToList();

            }
            catch (Exception ex)
            {
                //return Ok(ex.InnerException);
            }
            return Ok(result);
        }
        [HttpPost]
        [Route("GetViewRMDeadStock")]
        public IActionResult GetViewRMDeadStock([FromBody] RMSearch RMS)
        {
            try
            {
                IQueryable<ViewRMDeadStock> query = _context.ViewRMDeadStock;
                if (RMS.RItemId > 0)
                    query = query.Where(x => x.RitemId == RMS.RItemId);
                if (RMS.RMCategory_ID > 0)
                    query = query.Where(x => x.CategoryID == RMS.RMCategory_ID);
                if (RMS.RMSubCategory_ID > 0)
                    query = query.Where(x => x.SubCategoryID == RMS.RMSubCategory_ID);
                if (RMS.Days > 0)
                    query = query.Where(x => x.Days > RMS.Days);
                var record = query.OrderByDescending(x => x.Days).ToList();
                return Ok(record);
                //var totalinqty = _context.ViewRMDeadStock.Where(x => x.RitemId == RMS.RItemId).Sum(x => x.INQty);
                //var totalout = _context.ViewRMLedger.Where(x => x.RitemId == RMS.RItemId).Sum(x => x.OUTQty);
                //var balance = totalinqty - totalout;
                //return Ok(balance);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetViewRMDeadStockBase/{ritemid}")]
        public IActionResult GetViewRMDeadStockBase(long ritemid)
        {
            List<ViewRMDeadStockBase> result = new List<ViewRMDeadStockBase>();
            try
            {
                result = _context.ViewRMDeadStockBase.OrderByDescending(x => x.RecordDate)
                    .Where(x => x.RitemId == ritemid).ToList();

            }
            catch (Exception ex)
            {
                //return Ok(ex.InnerException);
            }
            return Ok(result);
        }
        [HttpPost]
        [Route("GetRMStockDateList")]
        public IActionResult GetRMStockDateList([FromBody] RMSearch RMS)
        {
            try
            {
                double Amount = 0;
                IQueryable<ViewRMLedger> query = _context.ViewRMLedger;
                if (RMS.BranchId > 0)
                    query = query.Where(x => x.BranchId == RMS.BranchId);
                if (RMS.StoreId > 0)
                    query = query.Where(x => x.StoreId == RMS.StoreId);
                //if (RMS.ChkCreateDateFromInt == 1)
                query = query.Where(x => x.RecordDate < RMS.RMStockDate);
                var record = query.GroupBy(x => new { x.RitemId, x.Code, x.Full_Name, x.StoreName, x.StoreId, x.BranchCode, x.BranchId, x.RackNo, x.USName })
                             .Select(g => new
                             {
                                 g.Key.RitemId,
                                 g.Key.Code,
                                 g.Key.Full_Name,
                                 g.Key.StoreName,
                                 g.Key.BranchCode,
                                 g.Key.StoreId,
                                 g.Key.BranchId,
                                 g.Key.RackNo,
                                 g.Key.USName,
                                 Stock = g.Sum(x => x.INQty) - g.Sum(x => x.OUTQty),
                                 Amount,
                                 ToDate = RMS.CreateDateFrom
                             }).ToList().OrderBy(x => x.Full_Name);




                //List<RMStockAsOnDate> record = new List<RMStockAsOnDate>();
                //record = _context.RMStockAsOnDate.ToList();

                List<ViewRMLedger> _lstViewRMLedger = new List<ViewRMLedger>();


                List<ViewGRNChild> _lstViewGRNChild = _context.ViewGRNChild.Where(x => x.GRNDate < RMS.RMStockDate).ToList();

                double grnamount = 0;
                double grnrate = 0;

                foreach (var onerow in record)
                {
                    ViewRMLedger v = new ViewRMLedger();
                    v.RitemId = onerow.RitemId;
                    v.Code = onerow.Code;
                    v.Full_Name = onerow.Full_Name;
                    v.StoreName = onerow.StoreName;
                    v.BranchCode = onerow.BranchCode;
                    v.StoreId = onerow.StoreId;
                    v.BranchId = onerow.BranchId;
                    v.RackNo = onerow.RackNo;
                    v.USName = onerow.USName;
                    v.Stock = onerow.Stock;
                    v.Amount = onerow.Amount;

                    double stock = onerow.Stock;
                    grnamount = 0;
                    if (stock > 0)
                    {
                        //var grnchildvalues = _context.ViewGRNChild.Where(x => x.RItem_Id == onerow.RitemID && x.GRNDate < RMS.RMStockDate).OrderByDescending(x => x.GRNChildID).ToList();
                        var grnchildvalues = _lstViewGRNChild.Where(x => x.RItem_Id == onerow.RitemId).OrderByDescending(x => x.GRNChildID).ToList();

                        if (grnchildvalues.Count() > 0)
                        {
                            foreach (var grnchild in grnchildvalues)
                            {
                                grnrate = 0;
                                if (grnchild.GRNQty < stock)
                                {
                                    grnamount += grnchild.GRNQty * grnchild.FUnitRate;
                                    stock = stock - grnchild.GRNQty;
                                    grnrate = grnchild.FUnitRate;
                                }
                                else
                                {
                                    grnamount += stock * grnchild.FUnitRate;
                                    break;
                                }

                            }
                            if (stock > 0)
                            {
                                grnamount += stock * grnrate;
                            }
                        }
                        else
                        {
                            var oschildvalues = _context.OpeningStockDetails.Where(x => x.RitemID == onerow.RitemId && x.OpeningStockEntryDate < RMS.RMStockDate).OrderByDescending(x => x.OpeningStockID).LastOrDefault();
                            if (oschildvalues != null)
                            {
                                grnamount += stock * oschildvalues.Rate;
                            }
                        }
                        v.Amount = grnamount;

                    }
                    _lstViewRMLedger.Add(v);
                }


                return Ok(_lstViewRMLedger);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //[HttpPost]
        //[Route("GetRMStockDateList")]
        //public IActionResult GetRMStockDateList([FromBody] RMSearch RMS)
        //{
        //    try
        //    {
        //        List<RMStockAsOnDate> record = new List<RMStockAsOnDate>();    
        //        double grnamount = 0;
        //        double grnrate = 0;

        //             record = _context.RMStockAsOnDate.ToList();
        //            foreach (var onerow in record)
        //            {
        //                double stock = onerow.CurrentStock;
        //                grnamount = 0;
        //                if (stock > 0)
        //                {
        //                    var grnchildvalues = _context.ViewGRNChild.Where(x => x.RItem_Id == onerow.RitemID && x.GRNDate < RMS.RMStockDate).OrderByDescending(x => x.GRNChildID).ToList();
        //                    if (grnchildvalues.Count() > 0)
        //                    {
        //                        foreach (var grnchild in grnchildvalues)
        //                        {
        //                            grnrate = 0;
        //                            if (grnchild.GRNQty < stock)
        //                            {
        //                                grnamount += grnchild.GRNQty * grnchild.FUnitRate;
        //                                stock = stock - grnchild.GRNQty;
        //                                grnrate = grnchild.FUnitRate;
        //                            }
        //                            else
        //                            {
        //                                grnamount += stock * grnchild.FUnitRate;
        //                                break;
        //                            }

        //                        }
        //                        if (stock > 0)
        //                        {
        //                            grnamount += stock * grnrate;
        //                        }
        //                    }
        //                    else
        //                    {
        //                        var oschildvalues = _context.OpeningStockDetails.Where(x => x.RitemID == onerow.RitemID && x.OpeningStockEntryDate < RMS.RMStockDate).OrderByDescending(x => x.OpeningStockID).LastOrDefault();
        //                        if (oschildvalues != null)
        //                        {
        //                            grnamount += stock * oschildvalues.Rate;
        //                        }

        //                    }


        //                    onerow.StockAmount = grnamount;
        //                }
        //            }


        //        return Ok(record);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}


        [HttpPost]
        [Route("CalculateRMStockDateList")]
        public IActionResult CalculateRMStockDateList([FromBody] RMSearch RMS)
        {
            try
            {
                _context.Database.ExecuteSqlRaw("EXEC SPRMStockAsOnDate '" + string.Format("{0:dd/MMM/yyyy}", RMS.RMStockDate) + "' ");
                return Ok("Calculate Successfully");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("GetViewRMStockRackWise")]
        public IActionResult GetViewRMStockRackWise([FromBody] RMSearch RMS)
        {
            try
            {
                IQueryable<ViewRMStockRackWise> query = _context.ViewRMStockRackWise;
                if (RMS.StockFilterId > 0)
                {
                    if (RMS.StockFilterId == 2)
                        query = query.Where(x => x.CurrentStock > 0);
                    else if (RMS.StockFilterId == 3)
                        query = query.Where(x => x.CurrentStock == 0);
                }
                if (!string.IsNullOrEmpty(RMS.RMCode))
                    query = query.Where(x => x.Code.Contains(RMS.RMCode));
                if (RMS.StoreId > 0)
                    query = query.Where(x => x.StoreId == RMS.StoreId);
                if (!string.IsNullOrEmpty(RMS.RMName))
                    query = query.Where(x => x.Full_Name.Contains(RMS.RMName));
                if (!string.IsNullOrEmpty(RMS.RackNo))
                    query = query.Where(x => x.RackNo.Contains(RMS.RackNo));
                if (RMS.RackId > 0)
                    query = query.Where(x => x.RackId == RMS.RackId);
                if (RMS.RItemId > 0)
                    query = query.Where(x => x.RItem_Id == RMS.RItemId);
                if (!string.IsNullOrEmpty(RMS.LotNo))
                    query = query.Where(x => x.LotNo.Contains(RMS.LotNo));
                query = query.OrderBy(x => x.StoreName).ThenBy(x => x.RackNo).ThenBy(x => x.Full_Name);
                var record = query.ToList();
                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
