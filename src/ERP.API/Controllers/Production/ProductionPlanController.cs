using ERP.Api;
using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Server.HttpSys;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Xml;
using Microsoft.VisualBasic;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class ProductionPlanController : ControllerBase
    {
        DBContext _context;
        IMemoryCache _memoryCache;
        string sort_session = "";
        UserTokenInfo _UserTokenInfo;
        private readonly IConfiguration _configuration;
        public ProductionPlanController(IMemoryCache memoryCache, DBContext context, IConfiguration configuration)
        {
            _memoryCache = memoryCache;
            _context = context;
            sort_session = API.Helper.Create_Sort_Session();
            _context.Database.SetCommandTimeout(360);
            _configuration = configuration;
        }

        [HttpGet]
        [Route("GetNewLoadNo/{pressid}")]
        public IActionResult GetNewLoadNo(long pressid)
        {
            try
            {
                var lastPlan = _context.ProductionPlanMaster
                   .Where(x => x.PressId == pressid)
                   .OrderByDescending(x => x.ProductionPlanId).FirstOrDefault();

                long loadNo = NewLoadNo(pressid);
                long SideId = (lastPlan?.ProductionSideId ?? 0);
                return Ok(new { loadNo, SideId });
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        public long NewLoadNo(long pressid)
        {
            long loadNo = 0;
            DateTime CurrDate = DateTime.Now.Date;
            var Hour = DateTime.Now.Hour;
            // if (DateTime.Now.Date.Hour < 8)
            if (DateTime.Now.Hour < 8)
                CurrDate = DateTime.Now.Date.AddDays(-1);
            var lastPlan = _context.ProductionPlanMaster
               .Where(x => x.PlanDate == CurrDate.Date && x.PressId == pressid)
               .OrderByDescending(x => x.LoadNo)
               .FirstOrDefault();
            loadNo = (lastPlan?.LoadNo ?? 0) + 1;
            return loadNo;
        }
        [HttpGet]
        [Route("GetNewPRDID")]
        public IActionResult GetNewPRDID()
        {
            long PRDID = 0;
            try
            {
                var lastPlan = _context.ProductionPlanMaster.OrderBy(x => x.PRDId).LastOrDefault();
                PRDID = (lastPlan == null ? 0 : lastPlan.PRDId) + 1;
            }
            catch (Exception)
            {

            }
            return Ok(PRDID);
        }

        public long NewPRDID()
        {
            var lastPlan = _context.ProductionPlanMaster.OrderBy(x => x.PRDId).LastOrDefault();
            long PRDID = (lastPlan == null ? 0 : lastPlan.PRDId) + 1;
            return PRDID;
        }

        public long NewProductionPlanId()
        {
            var lastProductPO = _context.ProductionPlanMaster.OrderBy(x => x.ProductionPlanId).LastOrDefault();
            return (lastProductPO == null ? 0 : lastProductPO.ProductionPlanId) + 1;
        }

        public long NewProductionPlanChildId()
        {
            var lastProductPOChild = _context.ProductionPlanChild.OrderBy(x => x.ProductionPlanChildId).LastOrDefault();
            return (lastProductPOChild == null ? 0 : lastProductPOChild.ProductionPlanChildId) + 1;
        }

        //[HttpPost]
        //public IActionResult Post([FromBody] ProductionPlanMaster value)
        //{
        //    try
        //    {
        //        APIPostResponse _oAPIPostResponse = new APIPostResponse();
        //        if (value != null)
        //        {
        //            var ExistingPrdMaster = _context.ProductionPlanMaster.FirstOrDefault(x => x.ProductionPlanId == value.ProductionPlanId);
        //            ProductionPlanMaster _ProductionPlanMaster = new ProductionPlanMaster();
        //            long ProductionPlanId = NewProductionPlanId();
        //            long ProductionPlanChildId = NewProductionPlanChildId();
        //            if (ExistingPrdMaster != null)
        //            {
        //                ProductionPlanId = value.ProductionPlanId;
        //                foreach (ProductionPlanChild child in value.ProductionPlanChild)
        //                {
        //                    var ExistingPrdChild = _context.ProductionPlanChild.Where(x => x.ProductionPlanChildId == child.ProductionPlanChildId).FirstOrDefault();
        //                    if (ExistingPrdChild == null)
        //                    {
        //                        child.ProductionPlanChildId = ProductionPlanChildId;
        //                        child.ProductionPlanId = ProductionPlanId;
        //                        _context.ProductionPlanChild.Add(child);
        //                        //ProductionPlanChildId++;
        //                    }
        //                    else
        //                    {
        //                        ExistingPrdChild.ProductionPlanChildId = child.ProductionPlanChildId;
        //                        ExistingPrdChild.ProductionPlanId = child.ProductionPlanId;
        //                        ExistingPrdChild.DayLiteId = child.DayLiteId;
        //                        ExistingPrdChild.ProductId = child.ProductId;
        //                        ExistingPrdChild.MasterFinishId = child.MasterFinishId;
        //                        ExistingPrdChild.ThicknessId = child.ThicknessId;
        //                        ExistingPrdChild.PlanQty = child.PlanQty;
        //                        ExistingPrdChild.OrderId = child.OrderId;
        //                        ExistingPrdChild.SNo = child.SNo;
        //                        ExistingPrdChild.NoOfPlate = child.NoOfPlate;
        //                        ExistingPrdChild.RunningDayLiteId = child.RunningDayLiteId;
        //                        _context.ProductionPlanChild.Update(ExistingPrdChild);
        //                    }
        //                    _oAPIPostResponse.Status = 202;
        //                }
        //            }
        //            else
        //            {
        //                List<ProductionPlanChild> _lstProductionPlanChild = new List<ProductionPlanChild>();
        //                foreach (ProductionPlanChild child in value.ProductionPlanChild)
        //                {
        //                    child.ProductionPlanChildId = ProductionPlanChildId;
        //                    child.ProductionPlanId = ProductionPlanId;
        //                    _lstProductionPlanChild.Add(child);
        //                    ProductionPlanChildId++;
        //                }
        //                value.ProductionPlanChild = _lstProductionPlanChild;
        //                value.ProductionPlanId = ProductionPlanId;
        //                long loadNo = NewLoadNo(value.PressId);
        //                value.LoadNo = loadNo;
        //                value.PRDId = NewPRDID();
        //                if (DateTime.Now.Hour < 8)
        //                    value.PlanDate = value.PlanDate.AddDays(-1);
        //                _context.ProductionPlanMaster.Add(value);

        //                _oAPIPostResponse.Status = 200;
        //            }
        //            _oAPIPostResponse.DocId = ProductionPlanId;
        //            _oAPIPostResponse.DocType = "Production Plan";
        //            _oAPIPostResponse.DocDate = DateTime.Now.Date;                    
        //            _oAPIPostResponse.Message = "Record Save";
        //            _oAPIPostResponse.DocChildId = ProductionPlanChildId;
        //            _context.SaveChanges();
        //            //return Ok(_oAPIPostResponse);
        //            //return Ok("Record Save");
        //        }
        //        else
        //        {
        //            _oAPIPostResponse.DocId = 0;
        //            _oAPIPostResponse.DocType = "Production Plan";
        //            _oAPIPostResponse.DocDate = DateTime.Now.Date;
        //            _oAPIPostResponse.Status = 404;
        //            _oAPIPostResponse.Message = "Record not found";
        //            _oAPIPostResponse.DocChildId = 0;
        //            //return Ok(new { StatusCode = 404, message = "Record not found", productionplanid = 0, productionplanchildid = 0 });
        //        }
        //        return Ok(_oAPIPostResponse);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        [HttpPost]
        public IActionResult Post([FromBody] ProductionPlanMaster value)
        {
            try
            {
                APIPostResponse _oAPIPostResponse = new APIPostResponse();
                if (value != null)
                {
                    long ProductionPlanId = NewProductionPlanId();
                    long ProductionPlanChildId = NewProductionPlanChildId();
                    List<ProductionPlanChild> _lstProductionPlanChild = new List<ProductionPlanChild>();
                    foreach (ProductionPlanChild child in value.ProductionPlanChild)
                    {
                        child.ProductionPlanChildId = ProductionPlanChildId;
                        child.ProductionPlanId = ProductionPlanId;
                        _lstProductionPlanChild.Add(child);
                        ProductionPlanChildId++;
                    }
                    value.ProductionPlanChild = _lstProductionPlanChild;
                    value.ProductionPlanId = ProductionPlanId;
                    long loadNo = NewLoadNo(value.PressId);
                    value.LoadNo = loadNo;
                    value.PRDId = NewPRDID();
                    if (DateTime.Now.Hour < 8)
                        value.PlanDate = value.PlanDate.AddDays(-1);
                    _context.ProductionPlanMaster.Add(value);
                    _oAPIPostResponse.Status = 200;
                    _oAPIPostResponse.DocId = ProductionPlanId;
                    _oAPIPostResponse.DocType = "Production Plan";
                    _oAPIPostResponse.DocDate = DateTime.Now.Date;
                    _oAPIPostResponse.Message = "Record Save";
                    _oAPIPostResponse.DocChildId = ProductionPlanChildId;
                    _context.SaveChanges();
                }
                else
                {
                    _oAPIPostResponse.DocId = 0;
                    _oAPIPostResponse.DocType = "Production Plan";
                    _oAPIPostResponse.DocDate = DateTime.Now.Date;
                    _oAPIPostResponse.Status = 404;
                    _oAPIPostResponse.Message = "Record not found";
                    _oAPIPostResponse.DocChildId = 0;
                }
                return Ok(_oAPIPostResponse);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPut]
        [Route("UpdatePRDPlanChild")]
        public IActionResult UpdatePRDPlanChild([FromBody] ProductionPlanChild value)
        {
            try
            {
                APIPostResponse _oAPIPostResponse = new APIPostResponse();

                var existingPrdPlan = _context.ProductionPlanMaster.FirstOrDefault(x => x.ProductionPlanId == value.ProductionPlanId);
                if (existingPrdPlan != null)
                {
                    var existingPrdPlanChild = _context.ProductionPlanChild.FirstOrDefault(x => x.ProductionPlanChildId == value.ProductionPlanChildId);

                    if (existingPrdPlanChild == null)
                    {
                        var affectedRecords = _context.ProductionPlanChild.Where(x => x.ProductionPlanId == value.ProductionPlanId && x.SNo >= value.SNo)
                                                                     .OrderBy(x => x.SNo).ToList();
                        foreach (var record in affectedRecords)
                        {
                            record.SNo += 1;
                        }
                        _context.ProductionPlanChild.UpdateRange(affectedRecords);
                        _context.SaveChanges();

                        long ProductionPlanChildId = NewProductionPlanChildId();
                        value.ProductionPlanChildId = ProductionPlanChildId;
                        _context.ProductionPlanChild.Add(value);
                    }
                    else
                    {
                        existingPrdPlanChild.ProductId = value.ProductId;
                        existingPrdPlanChild.OrderId = value.OrderId;
                        existingPrdPlanChild.PlanQty = value.PlanQty;
                        existingPrdPlanChild.MasterFinishId = value.MasterFinishId;
                        existingPrdPlanChild.ThicknessId = value.ThicknessId;
                        existingPrdPlanChild.NoOfPlate = value.NoOfPlate;
                        existingPrdPlanChild.RunningDayLiteId = value.RunningDayLiteId;
                        existingPrdPlanChild.ChildEntryDate = value.ChildEntryDate;
                        _context.ProductionPlanChild.Update(existingPrdPlanChild);
                    }

                    _oAPIPostResponse.DocId = value.ProductionPlanId;
                    _oAPIPostResponse.DocType = "Production Plan";
                    _oAPIPostResponse.DocDate = DateTime.Now.Date;
                    _oAPIPostResponse.Status = 200;
                    _oAPIPostResponse.Message = "Record Updated";
                    _oAPIPostResponse.DocChildId = value.ProductionPlanChildId;
                    _context.SaveChanges();
                    var _lstViewProductionPlanDetails = _context.ViewProductionPlanDetails.Where(x => x.ProductionPlanId == value.ProductionPlanId).OrderBy(x => x.DayLiteId).ThenBy(X => X.SNo).ToList();
                    //return Ok(new { StatusCode = 200, message = "Record Updated", productionplanid = value.ProductionPlanId, productionplanchildid = value.ProductionPlanChild.FirstOrDefault().ProductionPlanChildId });
                    //return Ok("Record Updated");
                    return Ok(new { _oAPIPostResponse, _lstViewProductionPlanDetails });
                }
                else
                {
                    _oAPIPostResponse.DocId = 0;
                    _oAPIPostResponse.DocType = "Production Plan";
                    _oAPIPostResponse.DocDate = DateTime.Now.Date;
                    _oAPIPostResponse.Status = 404;
                    _oAPIPostResponse.Message = "Record not found";
                    _oAPIPostResponse.DocChildId = 0;
                    //return Ok(new { StatusCode = 404, message = "Record not found", productionplanid = 0, productionplanchildid = 0 });
                    //return Ok("Record not found");
                    return Ok(new { _oAPIPostResponse, _lstViewProductionPlanDetails = "" });
                }

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //[HttpGet]
        //[Route("GetBalanceOrderForProduction")]
        //public IActionResult GetBalanceOrderForProduction(string search)
        //{
        //    try
        //    {
        //        if (string.IsNullOrEmpty(search))
        //            return Ok(_context.ViewBalanceOrderWithScanQty.OrderByDescending(x => x.FitemId));
        //        else
        //            return Ok(_context.ViewBalanceOrderWithScanQty
        //                .Where(x => x.Code.Contains(search) || x.GradeCode.Contains(search))
        //                .OrderByDescending(x => x.FitemId));
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        //[HttpPost]
        //[Route("GetBalanceOrderForProduction")]
        //public IActionResult GetBalanceOrderForProduction([FromBody] ProductionPlanSearch _osearch)
        //{
        //    try
        //    {
        //        IQueryable<ViewBalanceOrderForProduction> query = _context.ViewBalanceOrderForProduction;
        //        if (_osearch.OrderId > 0)
        //            query = query.Where(x => x.OrderMasterID == _osearch.OrderId);
        //        if (_osearch.ProductId > 0)
        //            query = query.Where(x => x.FitemId == _osearch.ProductId);
        //        if (_osearch.MasterFinishId > 0)
        //            query = query.Where(x => x.FinishId == _osearch.MasterFinishId);
        //        var result = query.OrderByDescending(x => x.OrderMasterID).ThenBy(x => x.FitemId).ToList();
        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, $"Internal server error: {ex.Message}");
        //    }
        //}

        [HttpGet]
        [Route("GetDayLitePlan/{sideid}/{pressid}")]
        public IActionResult GetDayLitePlan(int sideid, int pressid)
        {
            try
            {
                long lastproductionplanid = _context.ProductionPlanMaster.OrderByDescending(x => x.ProductionPlanId).Where(x => x.ProductionSideId == sideid && x.PressId == pressid).Select(x => x.ProductionPlanId).FirstOrDefault();
                var result = _context.ViewProductionPlanDetails.OrderBy(x => x.DayLiteId).ThenBy(x => x.ProductionPlanChildId).Where(x => x.ProductionPlanId == lastproductionplanid).ToList();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpGet]
        [Route("GetDayLiteDetails")]
        public IActionResult GetDayLiteDetails()
        {
            try
            {
                return Ok(_context.TblDayLite.OrderBy(x => x.DayLiteId).ToList());
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpGet]
        [Route("GetProductionSideList")]
        public IActionResult GetProductionSideList()
        {
            try
            {
                var ProductionSide = _context.ProductionSide
                                             .OrderBy(c => c.ProductionSideId)
                                             .Select(x => new { Id = x.ProductionSideId, Value = x.ProductionSideName }).ToList();
                return Ok(ProductionSide);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }
        //[HttpPost]
        //[Route("GetProductionPlanMasterList")]
        //public IActionResult GetProductionPlanMasterList([FromBody] ProductionPlanSearch _osearch)
        //{
        //    try
        //    {
        //        var prdids = new List<long>();
        //        if (_osearch.ProductId > 0 || _osearch.ThicknessId > 0)
        //        {
        //            var _query = _context.ProductionPlanChild.AsQueryable();

        //            if (_osearch.ProductId > 0)
        //                _query = _query.Where(x => x.ProductId == _osearch.ProductId);

        //            if (_osearch.ThicknessId > 0)
        //                _query = _query.Where(x => x.ThicknessId == _osearch.ThicknessId);

        //            prdids = _query.Select(x => x.ProductionPlanId).Distinct().ToList();
        //        }

        //        //var presslist = _context.TblPressMaster.Select(x => x.PressMasterId).ToList();
        //        //var lastPlanData = _context.ProductionPlanMaster.Where(x => presslist.Contains(x.PressId)).OrderByDescending(x => x.ProductionPlanId).Select(x => x.ProductionPlanId).FirstOrDefault();

        //        var presslist = _context.TblPressMaster.Select(x => x.PressMasterId).ToList();
        //        var lastPlanDataByPress = _context.ProductionPlanMaster.Where(x => presslist.Contains(x.PressId)).GroupBy(x => x.PressId)
        //                                                                .Select(g => new { PressId = g.Key, LastProductionPlanId = g.OrderByDescending(x => x.ProductionPlanId).FirstOrDefault().ProductionPlanId }).ToList();

        //        IQueryable<ViewProductionPlanMaster> query = _context.ViewProductionPlanMaster;
        //        if (_osearch.PressId > 0)
        //            query = query.Where(x => x.PressId == _osearch.PressId);
        //        if (_osearch.LoadNo > 0)
        //            query = query.Where(x => x.LoadNo == _osearch.LoadNo);
        //        if (_osearch.PRDId > 0)
        //            query = query.Where(x => x.PRDId == _osearch.PRDId);

        //        if (prdids != null && prdids.Any())
        //            query = query.Where(x => prdids.Contains(x.ProductionPlanId));

        //        if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 1)
        //            query = query.Where(x => x.PlanDate >= (_osearch.DateFrom) && x.PlanDate <= _osearch.DateTo);

        //        if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 0)
        //            query = query.Where(x => x.PlanDate == (_osearch.DateFrom));
        //        if (lastPlanIds.Any() || lastPlanData > 0)
        //        {
        //            var combinedIds = lastPlanIds.ToList(); // Ensure it's a list
        //            if (lastPlanData > 0 && !combinedIds.Contains(lastPlanData))
        //            {
        //                combinedIds.Add(lastPlanData);
        //            }

        //            query = query.Where(x => combinedIds.Contains(x.ProductionPlanId))
        //                         .Select(x => new ViewProductionPlanMaster
        //                         {
        //                             ProductionPlanId = x.ProductionPlanId,
        //                             PlanDate = x.PlanDate,
        //                             PressId = x.PressId,
        //                             LoadNo = x.LoadNo,
        //                             PRDId = x.PRDId,
        //                             IsPlanMoveToNextDay = x.ProductionPlanId == lastPlanData ? 1 : x.IsPlanMoveToNextDay
        //                         });
        //        }
        //        query = query.OrderByDescending(x => x.ProductionPlanId).ThenBy(x => x.PlanDate);
        //        int pageSize = _osearch.length != null ? Convert.ToInt32(_osearch.length) : 0;
        //        int skip = _osearch.start != null ? Convert.ToInt32(_osearch.start) : 0;
        //        int recordsTotal = 0;

        //        recordsTotal = query.Count();
        //        var record = query.Skip(skip).Take(pageSize).ToList();
        //        var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
        //        return Ok(jsonData);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex.InnerException);
        //    }
        //}

        [HttpPost]
        [Route("GetProductionPlanMasterList")]
        public IActionResult GetProductionPlanMasterList([FromBody] ProductionPlanSearch _osearch)
        {
            try
            {
                var prdids = new List<long>();

                // Fetch ProductionPlanId based on ProductId and ThicknessId
                if (_osearch.ProductId > 0 || _osearch.ThicknessId > 0)
                {
                    var _query = _context.ProductionPlanChild.AsQueryable();

                    if (_osearch.ProductId > 0)
                        _query = _query.Where(x => x.ProductId == _osearch.ProductId);

                    if (_osearch.ThicknessId > 0)
                        _query = _query.Where(x => x.ThicknessId == _osearch.ThicknessId);

                    prdids = _query.Select(x => x.ProductionPlanId).Distinct().ToList();
                }

                var presslist = _context.TblPressMaster.Select(x => x.PressMasterId).ToList();
                var lastPlanDataByPress = _context.ProductionPlanMaster
                    .Where(x => presslist.Contains(x.PressId))
                    .AsEnumerable().GroupBy(x => x.PressId).Select(g => new { PressId = g.Key, LastProductionPlanId = g.OrderByDescending(x => x.ProductionPlanId).FirstOrDefault().ProductionPlanId }).ToList();

                var lastPlanIds = lastPlanDataByPress.Select(x => x.LastProductionPlanId).ToList();

                IQueryable<ViewProductionPlanMaster> query = _context.ViewProductionPlanMaster;

                if (_osearch.PressId > 0)
                    query = query.Where(x => x.PressId == _osearch.PressId);
                if (_osearch.LoadNo > 0)
                    query = query.Where(x => x.LoadNo == _osearch.LoadNo);
                if (_osearch.PRDId > 0)
                    query = query.Where(x => x.PRDId == _osearch.PRDId);

                if (prdids.Any())
                    query = query.Where(x => prdids.Contains(x.ProductionPlanId));

                if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 1)
                    query = query.Where(x => x.PlanDate >= _osearch.DateFrom && x.PlanDate <= _osearch.DateTo);

                if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 0)
                    query = query.Where(x => x.PlanDate == _osearch.DateFrom);

                query = query.OrderByDescending(x => x.ProductionPlanId).ThenBy(x => x.PlanDate);
                int pageSize = _osearch.length != null ? Convert.ToInt32(_osearch.length) : 0;
                int skip = _osearch.start != null ? Convert.ToInt32(_osearch.start) : 0;
                int recordsTotal = 0;

                recordsTotal = query.Count();
                var record = query.Skip(skip).Take(pageSize).ToList();
                //update Last Records 
                foreach (var onerecord in record)
                {
                    if (lastPlanIds.Contains(onerecord.ProductionPlanId))
                    {
                        onerecord.MoveToNextDay = 1;
                    }
                    else
                    {
                        onerecord.MoveToNextDay = 0;
                    }
                }

                var updatedRecords = record.Select(x => new ViewProductionPlanMaster
                {
                    ApproveStatus = x.ApproveStatus,
                    ProductionPlanId = x.ProductionPlanId,
                    PlanDate = x.PlanDate,
                    PressId = x.PressId,
                    LoadNo = x.LoadNo,
                    PRDId = x.PRDId,
                    MoveToNextDay = x.MoveToNextDay,
                    PressName = x.PressName,
                    ProductionSideName = x.ProductionSideName,
                    TotalPlanQty = x.TotalPlanQty,
                    BatchNo = x.BatchNo,
                }).ToList();

                // Return the updated records
                //query = query.AsQueryable();

                //var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = query };
                //return Ok(jsonData);

                query = query.AsQueryable();
                pageSize = _osearch.length != null ? Convert.ToInt32(_osearch.length) : 0;
                skip = _osearch.start != null ? Convert.ToInt32(_osearch.start) : 0;
                recordsTotal = 0;
                recordsTotal = query.Count();
                var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }


        [HttpGet]
        [Route("GetProductionPlanMasterDetails/{productionplanid}")]
        public IActionResult GetProductionPlanMasterDetails(long productionplanid)
        {
            try
            {
                return Ok(_context.ViewProductionPlanMaster.Where(x => x.ProductionPlanId == productionplanid).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetProductionPlanDetails/{productionplanid}")]
        public IActionResult GetProductionPlanDetails(long productionplanid)
        {
            var result = _context.ViewProductionPlanDetails.Where(x => x.ProductionPlanId == productionplanid).OrderBy(x => x.DayLiteId).ThenBy(x => x.SNo).ToList();
            return Ok(result);
        }

        [HttpGet]
        [Route("GetCraftDesignPrint/{productionplanid}")]
        public IActionResult GetCraftDesignPrint(long productionplanid)
        {
            var result = _context.ViewProductionPlanPackDetails.Where(x => x.ProductionPlanId == productionplanid).ToList();
            return Ok(result);
        }

        [HttpPut]
        public IActionResult Put([FromBody] ProductionPlanMaster value)
        {
            try
            {
                APIPostResponse _oAPIPostResponse = new APIPostResponse();
                var existingPrdPlan = _context.ProductionPlanMaster.Include(x => x.ProductionPlanChild).SingleOrDefault(x => x.ProductionPlanId == value.ProductionPlanId);
                if (existingPrdPlan != null)
                {
                    long ProductionPlanChildId = NewProductionPlanChildId();
                    _context.Entry(existingPrdPlan).CurrentValues.SetValues(value);
                    _context.ProductionPlanChild.RemoveRange(existingPrdPlan.ProductionPlanChild);
                    foreach (var childprdplan in value.ProductionPlanChild)
                    {
                        childprdplan.ProductionPlanId = existingPrdPlan.ProductionPlanId;
                        childprdplan.ProductionPlanChildId = ProductionPlanChildId;
                        _context.ProductionPlanChild.Add(childprdplan);
                        ProductionPlanChildId++;
                    }
                    _oAPIPostResponse.DocId = value.ProductionPlanId;
                    _oAPIPostResponse.DocType = "Production Plan";
                    _oAPIPostResponse.DocDate = DateTime.Now.Date;
                    _oAPIPostResponse.Status = 200;
                    _oAPIPostResponse.Message = "Record Updated";
                    _oAPIPostResponse.DocChildId = value.ProductionPlanChild.FirstOrDefault().ProductionPlanChildId;
                    _context.SaveChanges();
                    //return Ok(new { StatusCode = 200, message = "Record Updated", productionplanid = value.ProductionPlanId, productionplanchildid = value.ProductionPlanChild.FirstOrDefault().ProductionPlanChildId });
                    //return Ok("Record Updated");
                }
                else
                {
                    _oAPIPostResponse.DocId = 0;
                    _oAPIPostResponse.DocType = "Production Plan";
                    _oAPIPostResponse.DocDate = DateTime.Now.Date;
                    _oAPIPostResponse.Status = 404;
                    _oAPIPostResponse.Message = "Record not found";
                    _oAPIPostResponse.DocChildId = 0;
                    //return Ok(new { StatusCode = 404, message = "Record not found", productionplanid = 0, productionplanchildid = 0 });
                    //return Ok("Record not found");
                }
                return Ok(_oAPIPostResponse);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpDelete]
        [Route("Delete/{id}/{userid}")]
        public IActionResult Delete(long id, int userid)
        {
            try
            {
                var existingPrdPlan = _context.ProductionPlanMaster
                       .Where(x => x.ProductionPlanId == id)
                       .Include(x => x.ProductionPlanChild)
                       .SingleOrDefault();

                if (existingPrdPlan != null)
                {
                    var logEntry = new DelLog_ProductionPlan
                    {
                        ProductionPlanId = existingPrdPlan.ProductionPlanId,
                        PlanDelDateTime = DateTime.Now,
                        UserId = userid
                    };
                    _context.DelLog_ProductionPlan.Add(logEntry);
                    _context.SaveChanges();
                    _context.ProductionPlanMaster.Remove(existingPrdPlan);
                    _context.SaveChanges();
                    return Ok("Record Deleted");
                }
                else
                {
                    return Ok("Not Found");
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpGet]
        [Route("GetProductionPlanPackDetails/{productionplanid}")]
        public IActionResult GetProductionPlanPackDetails(long productionplanid)
        {
            var result = _context.ViewProductionPlanPackDetails.Where(x => x.ProductionPlanId == productionplanid).ToList();
            return Ok(result);
        }

        [HttpGet]
        [Route("ViewPrdPackDetails/{productionPlanId}")]
        public IActionResult ViewPrdPackDetails(long productionPlanId)
        {
            try
            {
                return Ok((_context.ViewProductionPlanPackDetails.Where(x => x.ProductionPlanId == productionPlanId)).ToList());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("PostPrdPlanPackDetails")]
        public IActionResult PostPrdPlanPackDetails([FromBody] List<ProductionPlanPack> value)
        {
            try
            {
                var existingPrdPlanPack = _context.ProductionPlanPack.Where(x => x.ProductionPlanId == value.FirstOrDefault().ProductionPlanId).ToList();
                if (existingPrdPlanPack != null)
                {
                    _context.ProductionPlanPack.RemoveRange(existingPrdPlanPack);
                    _context.SaveChanges();
                }

                var lastPrdPlanPack = _context.ProductionPlanPack.OrderBy(x => x.ProductionPlanPackId).LastOrDefault();
                long ProductionPlanPackId = (lastPrdPlanPack == null ? 0 : lastPrdPlanPack.ProductionPlanPackId) + 1;
                List<ProductionPlanPack> _lstProductionPlanPack = new List<ProductionPlanPack>();
                foreach (ProductionPlanPack child in value)
                {
                    child.ProductionPlanPackId = ProductionPlanPackId;
                    child.ProductionPlanId = child.ProductionPlanId;
                    child.PackMasterId = child.PackMasterId;
                    child.PackChildId = child.PackChildId;
                    child.RItemId = child.RItemId;
                    child.ThicknessId = child.ThicknessId;
                    child.FinishId = child.FinishId;
                    child.Quantity = child.Quantity;
                    child.EntryDate = DateTime.Now.Date;
                    child.SessionYear = API.Helper.Create_Session();
                    child.UserId = child.UserId;
                    _lstProductionPlanPack.Add(child);
                    ProductionPlanPackId++;
                }
                _context.ProductionPlanPack.AddRange(_lstProductionPlanPack);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpGet]
        [Route("TissueOrBarrierList")]
        public IActionResult TissueOrBarrierList()
        {
            try
            {
                var tissueorbarrier = _context.TblTissueOrBarrier
                                             .OrderBy(c => c.TissueOrBarrierName)
                                             .Select(x => new { Id = x.TissueOrBarrierId, Value = x.TissueOrBarrierName }).ToList();
                return Ok(tissueorbarrier);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }
        [HttpGet]
        [Route("RangeList")]
        public IActionResult RangeList()
        {
            try
            {
                var tissueorbarrier = _context.TblRange
                                             .OrderBy(c => c.RangeName)
                                             .Select(x => new { Id = x.RangeId, Value = x.RangeName }).ToList();
                return Ok(tissueorbarrier);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }
        [HttpGet]
        [Route("RCList")]
        public IActionResult RCList()
        {
            try
            {
                var tissueorbarrier = _context.TblRC
                                             .OrderBy(c => c.RCName)
                                             .Select(x => new { Id = x.RCId, Value = x.RCName }).ToList();
                return Ok(tissueorbarrier);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }

        //[HttpGet]
        //[Route("GetOrderSearch/{FinishId}/{OrderId}/{ProductId}/{ThicknessId}/{MasterFinishId}")]
        //public IActionResult GetOrderSearch(int FinishId, int OrderId, int ProductId, int ThicknessId,int MasterFinishId)
        //{
        //    try
        //    {
        //        IQueryable<ViewBalanceOrderForProduction> query = _context.ViewBalanceOrderForProduction;
        //        if (MasterFinishId > 0)
        //        {
        //            query = query.Where(x => x.MasterFinishId == MasterFinishId);
        //        }
        //        if (FinishId > 0)
        //        {
        //            query = query.Where(x => x.FinishId == FinishId);
        //        }
        //        if (OrderId > 0)
        //        {
        //            query = query.Where(x => x.OrderMasterID == OrderId);
        //        }
        //        if (ProductId > 0)
        //        {
        //            query = query.Where(x => x.FitemId == ProductId);
        //        }
        //        if (ThicknessId > 0)
        //        {
        //            query = query.Where(x => x.ThicknessId == ThicknessId);
        //        }
        //        query = query.OrderBy(x => x.OrderNo).ThenBy(x => x.Code);
        //        var result = query.ToList();
        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, $"Internal server error: {ex.Message}");
        //    }
        //}
        //[HttpPost]
        //[Route("GetOrderSearch")]
        //public IActionResult GetOrderSearch([FromBody] ProductionPlanSearch _osearch)
        //{
        //    try
        //    {
        //        IQueryable<ViewBalanceOrderForProduction> query = _context.ViewBalanceOrderForProduction.Where(x=>x.Planned >0 && x.OrderSheetCloseId == 0);
        //        int tobeplanqty = 0;

        //        if (_osearch.MasterFinishId > 0)
        //        {
        //            query = query.Where(x => x.MasterFinishId == _osearch.MasterFinishId);
        //        }
        //        if (_osearch.FinishId > 0)
        //        {
        //            query = query.Where(x => x.FinishId == _osearch.FinishId);
        //        }
        //        if (_osearch.OrderId > 0)
        //        {
        //            query = query.Where(x => x.OrderMasterID == _osearch.OrderId);
        //        }
        //        if (_osearch.ProductId > 0)
        //        {
        //            query = query.Where(x => x.FitemId == _osearch.ProductId);
        //        }
        //        if (_osearch.ThicknessId > 0)
        //        {
        //            query = query.Where(x => x.ThicknessId == _osearch.ThicknessId);
        //        }
        //        if (_osearch.ToBePlanQty > 0)
        //        {
        //            tobeplanqty = _osearch.ToBePlanQty * 2;
        //            query = query.Where(x => x.Planned >= tobeplanqty);
        //        }
        //        query = query.OrderBy(x => x.OrderNo).ThenBy(x => x.Code);
        //        int pageSize =  _osearch.length != null ? Convert.ToInt32(_osearch.length) : 0;
        //        int skip = _osearch.start != null ? Convert.ToInt32(_osearch.start) : 0;
        //        int recordsTotal = 0;

        //        recordsTotal = query.Count();
        //        var record = query.Skip(skip).Take(pageSize).ToList();
        //        var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
        //        return Ok(jsonData);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex.InnerException);
        //    }
        //}
        [HttpPost]
        [Route("GetOrderSearch")]
        public IActionResult GetOrderSearch([FromBody] ProductionPlanSearch _osearch)
        {
            try
            {
                //IQueryable<ViewBalanceOrderForProduction> query = _context.ViewBalanceOrderForProduction.Where(x => x.Planned > 0 && x.OrderSheetCloseId == 0 && x.CancelStatus == 0);
                IQueryable<ViewBalanceOrderForProduction> query = _context.ViewBalanceOrderForProduction;
                int tobeplanqty = _osearch.ToBePlanQty * 2;
                if (_osearch.MasterFinishId > 0)
                {
                    query = query.Where(x => x.MasterFinishId == _osearch.MasterFinishId);
                }
                if (_osearch.FinishId > 0)
                {
                    query = query.Where(x => x.FinishId == _osearch.FinishId);
                }
                if (_osearch.OrderId > 0)
                {
                    query = query.Where(x => x.OrderMasterID == _osearch.OrderId);
                }
                if (_osearch.ProductId > 0)
                {
                    query = query.Where(x => x.FitemId == _osearch.ProductId);
                }
                if (_osearch.ThicknessId > 0)
                {
                    query = query.Where(x => x.ThicknessId == _osearch.ThicknessId);
                }

                query = query.OrderBy(x => x.MasterFinishName);//.OrderBy(x => x.OrderNo).ThenBy(x => x.Code);

                int pageSize = _osearch.length != null ? Convert.ToInt32(_osearch.length) : 0;
                int skip = _osearch.start != null ? Convert.ToInt32(_osearch.start) : 0;

                int recordsTotal = query.Count();

                var record = query.Skip(skip).Take(pageSize)
                    .Select(x => new
                    {
                        x.OrderNo,
                        x.Code,
                        x.Planned,
                        x.FitemId,
                        x.MasterFinishId,
                        x.FinishId,
                        x.ThicknessId,
                        x.OrderMasterID,
                        x.MasterFinish,
                        x.MasterFinishName,
                        x.THName,
                        x.OrderQty,
                        x.PlannedQty,
                        x.BalanceToPlan,
                        ToBePlanQty = tobeplanqty > x.Planned ? x.Planned : tobeplanqty,
                    }).ToList();

                return Ok(new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }

        //[HttpGet]
        //[Route("GetPRDIdList")]
        //public IActionResult GetPRDIdList()
        //{
        //    try
        //    {
        //        var prdid = _context.ViewProductionPlanDetails.Where(x => x.ProductionQCId == 0)
        //                                     .OrderBy(c => c.PRDId)
        //                                     .Select(x => new { Id = x.ProductionPlanId, Value = x.PRDId }).Distinct();
        //        return Ok(prdid);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex.InnerException);
        //    }
        //}

        [HttpPost]
        [Route("PostProductionQC")]
        public IActionResult PostProductionQC([FromBody] List<ProductionPlanQC> value)
        {
            try
            {
                var lastPrdQC = _context.ProductionPlanQC.OrderBy(x => x.ProductionQCId).LastOrDefault();
                long ProductionQCId = (lastPrdQC == null ? 0 : lastPrdQC.ProductionQCId) + 1;
                List<ProductionPlanQC> _lstProductionPlanQC = new List<ProductionPlanQC>();
                foreach (ProductionPlanQC child in value)
                {
                    child.ProductionQCId = ProductionQCId;
                    child.ProductionPlanChildId = child.ProductionPlanChildId;
                    child.BGradeQty = child.BGradeQty;
                    child.ErrorCodeId = child.ErrorCodeId;
                    child.EntryDate = DateTime.Now.Date;
                    child.SessionYear = API.Helper.Create_Session();
                    child.UserId = child.UserId;
                    _lstProductionPlanQC.Add(child);
                    ProductionQCId++;
                }
                _context.ProductionPlanQC.AddRange(_lstProductionPlanQC);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //private string GenerateBatchNo()
        //{
        //    //var uniqueId = Guid.NewGuid().ToString("N").Substring(0, 8); // Short unique identifier
        //    //return $"BATCH-{DateTime.Now:yyyyMMdd}-{uniqueId}";

        //    // Simple incremental batch number logic
        //    var lastBatch = _context.ProductOpStockDetails.OrderByDescending(p => p.ProductOpStockId).FirstOrDefault();
        //    int nextBatchNo = (lastBatch == null ? 0 : int.Parse(lastBatch.BatchNo.TrimStart('B').TrimStart('0'))) + 1;
        //    return $"B{nextBatchNo:D4}"; // Example: B0001
        //}
        private long GenerateBatchSNo(string prefix)
        {
            var lastBatch = _context.ProductOpStockDetails.Where(x => x.BatchPrefix == prefix).OrderBy(X => X.BatchSNo).LastOrDefault();
            long BatchSNo = (lastBatch == null ? 0 : lastBatch.BatchSNo) + 1;
            return BatchSNo;
        }
        private string GenerateUniqueQRCode()
        {
            using (var rng = new RNGCryptoServiceProvider())
            {
                var buffer = new byte[8];
                rng.GetBytes(buffer);
                //var qrCode = BitConverter.ToString(buffer).Replace("-", "").Substring(0, 10);
                var qrCode = BitConverter.ToString(buffer).Replace("-", "").Substring(0, 5);
                return qrCode;
            }
        }
        private long GetNewProductOPStockId()
        {
            var lastOPStock = _context.ProductOpStockDetails.OrderByDescending(x => x.ProductOpStockId).FirstOrDefault();
            return (lastOPStock?.ProductOpStockId ?? 0) + 1;
        }

        [HttpGet]
        [Route("UpdatePrdStatus/{productionid}/{userid}")]
        public IActionResult UpdatePrdStatus(long productionid, int userid)
        {
            try
            {
                var factoryId = _configuration.GetValue<string>("AppSettings:FactoryId");
                var prdplan = _context.ProductionPlanMaster.FirstOrDefault(x => x.ProductionPlanId == productionid);
                if (prdplan == null)
                {
                    return Ok("Data not found.");
                }
                string prefix = "B";
                long BatchSNo = GenerateBatchSNo(prefix);
                // Generate a unique BatchNo
                string batchNo = prefix + string.Format("{0:000}", BatchSNo);
                var generatedQRCodes = new HashSet<string>();
                long productOpStockId = GetNewProductOPStockId();

                //List<ProductionPlanChild> _lstProductionPlanChild = _context.ProductionPlanChild.Where(x => x.ProductionPlanId == productionid).ToList();
                List<ViewProductionPlanDetails> _lstProductionPlanChild = _context.ViewProductionPlanDetails.Where(x => x.ProductionPlanId == productionid).OrderBy(x => x.SNo).ToList();
                List<ProductOpStockDetails> _lstProductOpStockDetails = new List<ProductOpStockDetails>();
                int SNo = 1;
                if (_lstProductionPlanChild.Count > 0)
                {
                    foreach (var prdplandetails in _lstProductionPlanChild)
                    {
                        if(prdplandetails.ProductId == 0) { continue; }
                        var qrprefix = _context.ViewProductForList.Where(x => x.FitemId == prdplandetails.ProductId).FirstOrDefault().QRPrefix;
                        int qty = prdplandetails.PlanQty;
                        for (int i = 0; i < qty; i++)
                        {
                            string qrCode;
                            do
                            {
                                qrCode = factoryId.ToString()+ qrprefix + GenerateUniqueQRCode() + batchNo;
                            }
                            while (generatedQRCodes.Contains(qrCode));

                            generatedQRCodes.Add(qrCode);

                            ProductOpStockDetails _oProductOpStockDetails = new ProductOpStockDetails
                            {
                                ProductOpStockId = productOpStockId++,
                                ProductId = prdplandetails.ProductId,
                                RackId = 1,
                                QRCode = qrCode,
                                ProductOpStockEntryDate = prdplan.PlanDate,//DateTime.Now.Date,
                                EntryDate = DateTime.Now,
                                SessionYear = API.Helper.Create_Session(),
                                UserId = userid,
                                Verify = 0,
                                Quantity = 1,
                                BatchNo = batchNo,
                                GradeCode = "A",
                                PRDQR = "NA",
                                Presss = prdplandetails.PressName,
                                LoadId = prdplandetails.LoadNo.ToString(),
                                Delite = Convert.ToInt32(prdplandetails.DayLiteId),
                                SNo = SNo++,
                                Reason = "NA",
                                QRDispatchStatus = 0,
                                VerifiedBy = 0,
                                VerifiedDate = DateTime.Now,
                                ErrorCodeId = 0,
                                BatchSNo = BatchSNo,
                                BatchPrefix = prefix,
                                PRDId = prdplandetails.PRDId,
                                SourceOfQR = 3,
                                OrderMasterId = prdplandetails.OrderId,
                                ProductionPlanChildId = prdplandetails.ProductionPlanChildId
                            };

                            _lstProductOpStockDetails.Add(_oProductOpStockDetails);
                        }
                    }
                    _context.ProductOpStockDetails.AddRange(_lstProductOpStockDetails);
                }

                prdplan.ApproveStatus = 1;
                prdplan.ApprovedBy = userid;
                prdplan.ApproveDate = DateTime.Now;
                prdplan.BatchNo = batchNo;
                _context.ProductionPlanMaster.Update(prdplan);
                _context.SaveChanges();

                return Ok("Production Plan Verified Successfully!");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }

        [HttpDelete]
        [Route("DeleteProductionChild/{prdchildid}")]
        public IActionResult DeleteProductionChild(long prdchildid)
        {
            try
            {
                var existingPrdPlanChild = _context.ProductionPlanChild.SingleOrDefault(x => x.ProductionPlanChildId == prdchildid);
                if (existingPrdPlanChild != null)
                {
                    var affectedRecords = _context.ProductionPlanChild.Where(x => x.ProductionPlanId == existingPrdPlanChild.ProductionPlanId && x.SNo > existingPrdPlanChild.SNo)
                                             .OrderBy(x => x.SNo).ToList();
                    foreach (var record in affectedRecords)
                    {
                        record.SNo -= 1;
                    }
                    _context.ProductionPlanChild.UpdateRange(affectedRecords);
                    _context.SaveChanges();

                    _context.ProductionPlanChild.Remove(existingPrdPlanChild);
                }
                var remainingPrdPlanChild = _context.ProductionPlanChild.Where(x => x.ProductionPlanId == existingPrdPlanChild.ProductionPlanId).ToList();
                if (remainingPrdPlanChild.Count == 1)
                {
                    var existingPrdPlan = _context.ProductionPlanMaster.SingleOrDefault(x => x.ProductionPlanId == remainingPrdPlanChild.FirstOrDefault().ProductionPlanId);
                    _context.ProductionPlanMaster.Remove(existingPrdPlan);
                }
                _context.SaveChanges();
                return Ok("Record Deleted");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetDayLitePlanForEdit/{sideid}/{pressid}/{PRDId}")]
        public IActionResult GetDayLitePlanForEdit(long sideid, long pressid, long PRDId)
        {
            try
            {
                PRDId = PRDId - 1;
                long lastproductionplanid = _context.ProductionPlanMaster
                    .Where(x => x.ProductionSideId == sideid && x.PressId == pressid && x.PRDId == PRDId)
                    .Where(x => x.ProductionSideId == sideid && x.PressId == pressid)
                    .OrderByDescending(x => x.ProductionPlanId).Select(x => x.ProductionPlanId).FirstOrDefault();

                var result = _context.ViewProductionPlanDetails.OrderBy(x => x.DayLiteId).ThenBy(x => x.ProductionPlanChildId)
                    .Where(x => x.ProductionPlanId == lastproductionplanid).ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet]
        [Route("GetRunningDayLite/{pressid}")]
        public IActionResult GetRunningDayLite(int pressid)
        {
            try
            {
                long lastproductionplanid = _context.ProductionPlanMaster.OrderByDescending(x => x.ProductionPlanId).Where(x => x.PressId == pressid).Select(x => x.ProductionPlanId).FirstOrDefault();
                var result = _context.ViewProductionPlanDetails.OrderBy(x => x.DayLiteId).ThenBy(x => x.SNo).ThenBy(x => x.ProductionPlanChildId).Where(x => x.ProductionPlanId == lastproductionplanid && x.RunningDayLiteId == 1).ToList();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        //[HttpPost]
        //[Route("QuartineStockList")]
        //public IActionResult QuartineStockList([FromBody] ProductionPlanSearch _osearch)
        //{
        //    try
        //    {
        //        IQueryable<ViewQuartineStockList> query = _context.ViewQuartineStockList;
        //        //if (_osearch.PressId > 0)
        //        //    query = query.Where(x => x.PressId == _osearch.PressId);
        //        //if (_osearch.LoadNo > 0)
        //        //    query = query.Where(x => x.LoadNo == _osearch.LoadNo);
        //        //if (_osearch.PRDId > 0)
        //        //    query = query.Where(x => x.PRDId == _osearch.PRDId);

        //        //if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 1)
        //        //    query = query.Where(x => x.PlanDate >= (_osearch.DateFrom) && x.PlanDate <= _osearch.DateTo);

        //        //if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 0)
        //        //    query = query.Where(x => x.PlanDate == (_osearch.DateFrom));

        //        query = query.OrderBy(x => x.Code);
        //        int pageSize = _osearch.length != null ? Convert.ToInt32(_osearch.length) : 0;
        //        int skip = _osearch.start != null ? Convert.ToInt32(_osearch.start) : 0;
        //        int recordsTotal = 0;

        //        recordsTotal = query.Count();
        //        var record = query.Skip(skip).Take(pageSize).ToList();
        //        var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
        //        return Ok(jsonData);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex.InnerException);
        //    }
        //}

        [HttpPost]
        [Route("QuartineStockList")]
        public IActionResult QuartineStockList([FromBody] ProductionPlanSearch _osearch)
        {
            try
            {
                IQueryable<ViewQuartineStockList> query = _context.ViewQuartineStockList;
                //if (_osearch.PressId > 0)
                //    query = query.Where(x => x.PressId == _osearch.PressId);
                //if (_osearch.LoadNo > 0)
                //    query = query.Where(x => x.LoadNo == _osearch.LoadNo);
                //if (_osearch.PRDId > 0)
                //    query = query.Where(x => x.PRDId == _osearch.PRDId);

                //if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 1)
                //    query = query.Where(x => x.PlanDate >= (_osearch.DateFrom) && x.PlanDate <= _osearch.DateTo);

                //if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 0)
                //    query = query.Where(x => x.PlanDate == (_osearch.DateFrom));
                if (_osearch.ProductId > 0)
                    query = query.Where(x => x.FitemId == _osearch.ProductId);

                if (!string.IsNullOrEmpty(_osearch.MasterCode) && _osearch.MasterCode != "-- Select --")
                    query = query.Where(x => x.MasterCode == _osearch.MasterCode);

                //if (!string.IsNullOrEmpty(_osearch.Code))
                //    query = query.Where(x => x.Code.Contains(_osearch.Code) || x.Code.Contains(_osearch.Code));

                query = query.OrderBy(x => x.FitemId).ThenBy(x => x.Code);
                query = query.OrderBy(x => x.MasterCode);
                int pageSize = _osearch.length != null ? Convert.ToInt32(_osearch.length) : 0;
                int skip = _osearch.start != null ? Convert.ToInt32(_osearch.start) : 0;
                int recordsTotal = 0;

                recordsTotal = query.Count();
                var record = query.Skip(skip).Take(pageSize).ToList();
                var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }

        //For Quarantine List
        [HttpGet]
        [Route("GetProductCodesByItemCode/{itemcode}")]
        public IActionResult GetProductCodesByItemCode(string itemcode)
        {
            try
            {
                object productCodes;
                productCodes = _context.ViewQuartineStockList
                                    .Where(x => x.MasterCode == itemcode)
                                    .OrderBy(c => c.Code)
                                    .Select(x => new { Id = x.FitemId, Value = x.Code }).ToList();
                return Ok(productCodes);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }

        }

        [HttpGet]
        [Route("GetPRDQCPrint/{QCVerifyId}")]
        public IActionResult GetPRDQCPrint(long QCVerifyId)
        {
            var result = _context.ViewProductionQCVerifyDetails.Where(x => x.QCVerifyId == QCVerifyId).OrderByDescending(x => x.QCVerifyChildId).ToList();
            return Ok(result);
        }

        [HttpGet]
        [Route("GetProductByMFinish/{mfid}")]
        public IActionResult GetProductByMFinish(int mfid)
        {
            try
            {
                object mfProduct;
                mfProduct = _context.ViewProductForList.Where(x => x.MasterFinishId == mfid).OrderBy(c => c.Code).Select(x => new { Id = x.FitemId, Value = x.Code }).ToList();
                return Ok(mfProduct);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("UpdateRemarks/{PRDPlanId}")]
        public IActionResult UpdateRemarks(long PRDPlanId, string remarks)
        {
            try
            {
                var existingPlan = _context.ProductionPlanMaster.Find(PRDPlanId);
                existingPlan.Remarks = remarks;
                _context.ProductionPlanMaster.Update(existingPlan);
                _context.SaveChanges();
                return Ok("Record Updated");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetPRDReportTypeList")]
        public IActionResult GetPRDReportTypeList()
        {
            try
            {
                object reporttype;
                reporttype = _context.PRDReportType
                                    .Select(x => new { Id = x.RepotTypeId, Value = x.RepotType }).ToList();
                return Ok(reporttype);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("GetProductionPlanDetailsForReport")]
        public IActionResult GetProductionPlanDetailsForReport([FromBody] PRDPrintReportSearch search)
        {
            try
            {
                IQueryable<ViewProductionPlanDetails> query = _context.ViewProductionPlanDetails;
                if (search.ChkDateFromInt == 1 && search.ChkDateToInt == 1)
                    query = query.Where(x => x.PlanDate >= search.DateFrom && x.PlanDate <= search.DateTo);
                if (search.ChkDateFromInt == 1 && search.ChkDateToInt == 0)
                    query = query.Where(x => x.PlanDate == (search.DateFrom));
                if (search.ProductionPlanId.Count() > 0)
                    query = query.Where(x => search.ProductionPlanId.Contains(x.ProductionPlanId));

                if (search.ProductId > 0)
                    query = query.Where(x => x.ProductId == search.ProductId);
                if (search.ThicknessId > 0)
                    query = query.Where(x => x.ThicknessId == search.ThicknessId);
                if (search.PressId > 0)
                    query = query.Where(x => x.PressId == search.PressId);
                if (search.LoadNo > 0)
                    query = query.Where(x => x.LoadNo == search.LoadNo);
                if (search.PRDId > 0)
                    query = query.Where(x => x.PRDId == search.PRDId);

                query = query.OrderBy(x => x.LoadNo).ThenBy(x => x.SNo);
                var record = query.ToList();
                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //Update API

        [HttpGet]
        [Route("UpdateOrderAndPlan/{ProductionPlanId}")]
        public IActionResult UpdateOrderAndPlan(long ProductionPlanId)
        {
            try
            {

               List< ProductionPlanMaster> _lstProductionPlanMaster = new List<ProductionPlanMaster>();
                _lstProductionPlanMaster = _context.ProductionPlanMaster.Where(x => x.ApproveStatus == 1 && x.ProductionPlanId == ProductionPlanId).ToList();

                foreach (ProductionPlanMaster oneplanmaster in _lstProductionPlanMaster)
                {
                    var productionPlanDetails = _context.ViewProductionPlanDetails.Where(x => x.ProductionPlanId == oneplanmaster.ProductionPlanId).OrderBy(x => x.ProductionPlanId).ThenBy(x => x.SNo).ToList();
                    if (!productionPlanDetails.Any())
                    {
                        return Ok(new { StatusCode = 404, Message = "Production plan details not found." });
                    }
                    int SNo = 0;
                    foreach (var oneplan in productionPlanDetails)
                    {
                        int qty = oneplan.PlanQty;
                        for (int i = 0; i < qty; i++)
                        {
                            SNo++;
                            var records = _context.ProductOpStockDetails.FirstOrDefault(x => x.PRDId == oneplan.PRDId && x.ProductId == oneplan.ProductId && x.Delite == oneplan.DayLiteId && x.SNo == SNo && x.SourceOfQR == 3);
                            if (records != null)
                            {
                                records.OrderMasterId = oneplan.OrderId;
                                records.ProductionPlanChildId = oneplan.ProductionPlanChildId;
                                _context.ProductOpStockDetails.Update(records);
                                _context.SaveChanges();
                            }
                        }
                    }
                }    
                return Ok(new { StatusCode = 200, Message = "Production Plan Verified Successfully!" });
                
            }
            catch (Exception ex)
            {
                return BadRequest(new { StatusCode = 500, Message = ex.InnerException?.Message ?? ex.Message });
            }
        }

        [HttpGet]
        [Route("MoveToNextLoad")]
        public IActionResult MoveToNextLoad()
        {
            try
            {
                var latestPlanDateForP1 = _context.ProductionPlanMaster.Where(x => x.PressId == 1 && x.ApproveStatus == 0).OrderByDescending(x => x.PlanDate).FirstOrDefault().PlanDate;
                var loadnoformovePressP1 = _context.ProductionPlanMaster.Where(x => x.PressId == 1 && x.PlanDate == latestPlanDateForP1 && x.ApproveStatus == 0).OrderBy(x => x.ProductionPlanId).ToList();

                var latestPlanDateForP2 = _context.ProductionPlanMaster.Where(x => x.PressId == 2 && x.ApproveStatus == 0).OrderByDescending(x => x.PlanDate).FirstOrDefault().PlanDate;
                var loadnoformovePressP2 = _context.ProductionPlanMaster.Where(x => x.PressId == 2 && x.PlanDate == latestPlanDateForP2 && x.ApproveStatus == 0).OrderBy(x=>x.ProductionPlanId).ToList();

                foreach(var onerecordForP1 in loadnoformovePressP1)
                {
                    if (DateTime.Now.Hour < 8)
                        onerecordForP1.PlanDate = DateTime.Now.Date.AddDays(-1);
                    else
                        onerecordForP1.PlanDate = DateTime.Now.Date;

                    onerecordForP1.LoadNo = NewLoadNo(onerecordForP1.PressId);

                    _context.ProductionPlanMaster.Update(onerecordForP1);
                    _context.SaveChanges();
                }
                foreach (var onerecordForP2 in loadnoformovePressP2)
                {
                    if (DateTime.Now.Hour < 8)
                        onerecordForP2.PlanDate = DateTime.Now.Date.AddDays(-1);
                    else
                        onerecordForP2.PlanDate = DateTime.Now.Date;

                    onerecordForP2.LoadNo = NewLoadNo(onerecordForP2.PressId);

                    _context.ProductionPlanMaster.Update(onerecordForP2);
                    _context.SaveChanges();
                }
                return Ok(new {StatusCode=200});
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("GetProductionPlanArticleWiseList")]
        public IActionResult GetProductionPlanArticleWiseList([FromBody] ProductionPlanSearch _osearch)
        {
            try
            {
                IQueryable<ViewProductionPlanArticleWise> query = _context.ViewProductionPlanArticleWise;

                if (!string.IsNullOrEmpty(_osearch.MasterCode) && _osearch.MasterCode != "-- Select --")
                    query = query.Where(x => x.ItemCode == _osearch.MasterCode);

                //if (_osearch.PressId > 0)
                //    query = query.Where(x => x.PressId == _osearch.PressId);
                if (_osearch.LoadNo > 0)
                    query = query.Where(x => x.LoadNo == _osearch.LoadNo);
                if (_osearch.PRDId > 0)
                    query = query.Where(x => x.PRDId == _osearch.PRDId);

                if (_osearch.ProductId > 0)
                    query = query.Where(x => x.ProductId == _osearch.ProductId);

                //if (_osearch.OrderId > 0)
                //    query = query.Where(x => x.OrderId == _osearch.OrderId);

                //if (_osearch.BuyerId > 0)
                //    query = query.Where(x => x.BuyerId == _osearch.BuyerId);

                //if (_osearch.ThicknessId > 0)
                //    query = query.Where(x => x.ThicknessId == _osearch.ThicknessId);
                if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 1)
                    query = query.Where(x => x.PlanDate >= _osearch.DateFrom && x.PlanDate <= _osearch.DateTo);

                if (_osearch.ChkDateFromInt == 1 && _osearch.ChkDateToInt == 0)
                    query = query.Where(x => x.PlanDate == _osearch.DateFrom);

                //query = query.OrderByDescending(x => x.ProductionPlanId);
                query = query.OrderByDescending(x => x.PlanDate);
                int pageSize = _osearch.length != null ? Convert.ToInt32(_osearch.length) : 0;
                int skip = _osearch.start != null ? Convert.ToInt32(_osearch.start) : 0;
                int recordsTotal = 0;

                recordsTotal = query.Count();
                var record = query.Skip(skip).Take(pageSize).ToList();
                var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
