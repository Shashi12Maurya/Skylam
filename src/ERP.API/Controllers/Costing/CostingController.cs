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
    public class CostingController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        UserTokenInfo _UserTokenInfo;
        public CostingController(IMemoryCache memoryCache, DBContext context)
        {
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        // GET api/values
        [HttpGet]
        public IQueryable<ViewShowCosting> Get()
        {
            return _context.ViewShowCosting.AsQueryable();
        }

        [HttpGet]
        [Route("{id}")]
        public IActionResult Get(long id)
        {
            try
            {

                return Ok(_context.ViewShowCosting.Where(x => x.CostingID == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //[Route("{id}")]
        //public IActionResult Get(long id)
        //{
        //    try
        //    {
        //        return Ok(_context.ViewShowCosting.Where(x => x.CostingID == id).FirstOrDefault());
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}
        private long NewCostingID()
        {

            long CostingID = 0;
            var existing = _context.CostingMaster.OrderBy(x => x.CostingID).LastOrDefault();
            CostingID = (existing == null ? 0 : existing.CostingID) + 1;

            return CostingID;
        }

        [HttpGet]
        [Route("GetNewCostingID")]
        public IActionResult GetNewCostingID()
        {
            try
            {

                long CostingID = NewCostingID();
                return Ok(CostingID);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        private long NewCostingRMID()
        {

            long CostingRMID = 0;
            var existing = _context.CostingRM.OrderBy(x => x.CostingRMID).LastOrDefault();
            CostingRMID = (existing == null ? 0 : existing.CostingRMID) + 1;

            return CostingRMID;
        }

        [HttpGet]
        [Route("GetNewCostingRMID")]
        public IActionResult GetNewCostingRMID()
        {
            try
            {
                long CostingRMID = NewCostingRMID();
                return Ok(CostingRMID);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewCostingElID")]
        public IActionResult GetNewCostingElID()
        {
            try
            {
                long CostingElID = 0;
                var existing = _context.CostingEl.OrderBy(x => x.CostingElID).LastOrDefault();
                CostingElID = (existing == null ? 0 : existing.CostingElID) + 1;
                return Ok(CostingElID);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetCostingRM/{id}")]
        public IQueryable<ViewCostingRM> GetCostingRM(long id)
        {
            return _context.ViewCostingRM.Where(x => x.CostingID == id)
                                    .OrderBy(x => x.SerialNo).AsQueryable();
        }

        [HttpGet]
        [Route("GetViewCostingSizeRM/{costingid}")]
        public IQueryable<ViewCostingSizeRM> GetViewCostingSizeRM(long costingid)
        {
            return _context.ViewCostingSizeRM.Where(x => x.CostingID == costingid)
                                    .OrderBy(x => x.SerialNo).AsQueryable();
        }

        [HttpGet]
        [Route("GetViewCostingSizeRM/{costingid}/{sizeid}")]
        public IQueryable<ViewCostingSizeRM> GetViewCostingSizeRM(long costingid, int sizeid)
        {
            return _context.ViewCostingSizeRM.Where(x => x.CostingID == costingid && x.SizeId == sizeid)
                                    .OrderBy(x => x.SerialNo).AsQueryable();
        }

        [HttpGet]
        [Route("GetCostingEL/{id}")]
        public IQueryable<ViewCostingEL> GetCostingEL(long id)
        {
            return _context.ViewCostingEL.Where(x => x.CostingID == id)
                                    .OrderBy(x => x.SerialNo).AsQueryable();
        }

        [HttpPost]
        public IActionResult Post([FromBody] CostingMaster value)
        {
            try
            {
                var CostingSizeRMId = _context.CostingSizeRM.Max(x => x.CostingSizeRMId);
                CostingSizeRMId++;
                foreach (var record in value.CostingSizeRM)
                {
                    record.CostingSizeRMId = CostingSizeRMId;
                    CostingSizeRMId++;
                }
                _context.CostingMaster.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        public IActionResult Put([FromBody] CostingMaster value)
        {
            try
            {
                var existingCosting = _context.CostingMaster
                        .Where(x => x.CostingID == value.CostingID)
                        .Include(x => x.CostingRM)
                        .Include(x => x.CostingEl)
                        //.Include(x => x.CostingCurrencyDetails)
                        .Include(x => x.CostingSizeRM)
                        .SingleOrDefault();

                if (existingCosting != null)
                {
                    // Update parent
                    value.CreationDate = existingCosting.CreationDate;
                    _context.Entry(existingCosting).CurrentValues.SetValues(value);

                    // Delete children
                    foreach (var ExistingCostingRM in existingCosting.CostingRM.ToList())
                    {
                        _context.CostingRM.Remove(ExistingCostingRM);
                    }

                    foreach (var ExistingCostingEL in existingCosting.CostingEl.ToList())
                    {
                        _context.CostingEl.Remove(ExistingCostingEL);
                    }

                    //foreach (var ExistingCostingCurrency in existingCosting.CostingCurrencyDetails.ToList())
                    //{
                    //    _context.CostingCurrencyDetails.Remove(ExistingCostingCurrency);
                    //}

                    // Update and Insert children
                    foreach (var childRM in value.CostingRM)
                    {
                        // Insert child 1
                        CostingRM newChild = new CostingRM();
                        newChild.CostingRMID = childRM.CostingRMID;
                        newChild.CostingID = childRM.CostingID;
                        newChild.RItemID = childRM.RItemID;
                        newChild.RMQty = childRM.RMQty;

                        newChild.Remark = childRM.Remark;
                        newChild.CWAS = childRM.CWAS;
                        newChild.CAfterWAS = childRM.CAfterWAS;
                        newChild.RMPrice = childRM.RMPrice;
                        newChild.RMCAmount = childRM.RMCAmount;
                        newChild.BOMWAS = childRM.BOMWAS;
                        newChild.BOMAfterWas = childRM.BOMAfterWas;
                        newChild.RMBAmount = childRM.RMBAmount;
                        newChild.RMPrice = childRM.RMPrice;
                        newChild.SerialNo = childRM.SerialNo;
                        newChild.IsComponent = childRM.IsComponent;
                        newChild.SupplierId = childRM.SupplierId;
                        //newChild.ProcessID = childRM.ProcessID;

                        existingCosting.CostingRM.Add(newChild);
                    }

                    foreach (var childEL in value.CostingEl)
                    {
                        // Insert child 2
                        CostingEl newChild = new CostingEl();
                        newChild.CostingElID = childEL.CostingElID;
                        newChild.CostingID = childEL.CostingID;
                        newChild.CostingElementID = childEL.CostingElementID;
                        newChild.Percent = childEL.Percent;
                        newChild.ElementAmount = childEL.ElementAmount;
                        newChild.SerialNo = childEL.SerialNo;
                        existingCosting.CostingEl.Add(newChild);
                    }

                    //foreach (var costingcurrency in value.CostingCurrencyDetails)
                    //{
                    //    existingCosting.CostingCurrencyDetails.Add(costingcurrency);
                    //}

                    #region CostingSizeRM
                    //update CostingSizeRM only few row match with item sizeid
                    //CostingSizeRMId recv from web, match with api then update rm values
                    foreach (var ExistingSizeRM in existingCosting.CostingSizeRM.ToList())
                    {
                        foreach (var sizerm in value.CostingSizeRM)
                        {
                            if (ExistingSizeRM.CostingSizeRMId == sizerm.CostingSizeRMId)
                            {
                                ExistingSizeRM.RMPrice = sizerm.RMPrice;
                                ExistingSizeRM.CWAS = sizerm.CWAS;
                                ExistingSizeRM.CAfterWAS = sizerm.CAfterWAS;
                                ExistingSizeRM.RMCAmount = sizerm.RMCAmount;
                                ExistingSizeRM.BOMWAS = sizerm.BOMWAS;
                                ExistingSizeRM.BOMAfterWas = sizerm.BOMAfterWas;
                                ExistingSizeRM.RMBAmount = sizerm.RMBAmount;
                            }
                        }
                    }
                    #endregion

                    _context.SaveChanges();
                }
                return Ok("Record Updated");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("CheckDuplicate")]
        public IActionResult CheckDuplicate(long value)
        {
            try
            {
                var existing = _context.CostingMaster.Where(x => x.FitemID == value).FirstOrDefault<CostingMaster>();
                if (existing != null)
                {
                    return Ok(1);
                }
                else
                {
                    return Ok(0);
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetCostingId/{fitemid}")]
        public IActionResult GetCostingId(long fitemid)
        {
            try
            {
                var id = _context.ViewShowCosting.Where(x => x.FitemID == fitemid).SingleOrDefault();
                if (id == null)
                {
                    return Ok(0);
                }
                else
                {
                    return Ok(id.CostingID);
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("ViewShowCostingSearch")]
        public IQueryable<ViewShowCosting> ViewShowCostingSearch(string search)
        {
            if (string.IsNullOrEmpty(search))
            {

                var obj = _context.ViewShowCosting.Where(x => x.FormType == 2)
                                       .OrderByDescending(x => x.CostingID).AsQueryable();
                return obj;
            }
            else
            {
                var obj = _context.ViewShowCosting
                                .Where(x => (x.FormType == 2) && (x.ProductCategoryName.Contains(search) || x.ProductSubCategoryName.Contains(search) || x.Code.Contains(search)))
                                .OrderByDescending(x => x.CostingID).AsQueryable();
                return obj;
            }
        }

        [HttpPost]
        [Route("CostingList")]
        public IActionResult CostingList([FromBody] CostingSearch _search)
        {
            try
            {
                IQueryable<ViewCostingList> query = _context.ViewCostingList/*Where(x => x.FormType == 2)*/;

                if (_search.BuyerID > 0)
                    query = query.Where(x => x.BuyerId == _search.BuyerID);
                if (_search.ProductCategoryID > 0)
                    query = query.Where(x => x.ProductCategoryID == _search.ProductCategoryID);
                if (_search.ProductSubCategoryID > 0)
                    query = query.Where(x => x.ProductSubCategoryID == _search.ProductSubCategoryID);
                if (!string.IsNullOrEmpty(_search.Code))
                    query = query.Where(x => x.Code.Contains(_search.Code));
                if (_search.ChkCreationDateInt == 1)
                    query = query.Where(x => x.CreationDate == (_search.CreationDate));

                if (_search.ChkUpdationDateFromInt == 1 && _search.ChkUpdationDateToInt == 1)
                    query = query.Where(x => x.UpdationDate >= (_search.UpdationDateFrom) && x.UpdationDate <= _search.UpdationDateTo);
                if (_search.ChkUpdationDateFromInt == 1 && _search.ChkUpdationDateToInt == 0)
                    query = query.Where(x => x.UpdationDate == (_search.UpdationDateFrom));

                query = query.OrderByDescending(x => x.CostingID);
                int pageSize = _search.length != null ? Convert.ToInt32(_search.length) : 0;
                int skip = _search.start != null ? Convert.ToInt32(_search.start) : 0;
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

        [HttpPost]
        [Route("CostingPendingReport")]
        public IActionResult CostingPendingReport([FromBody] CostingSearch _search)
        {
            try
            {
                IQueryable<ViewCostingPendingReport> query = _context.ViewCostingPendingReport;

                if (_search.BuyerID > 0)
                    query = query.Where(x => x.BuyerId == _search.BuyerID);
                if (_search.ProductCategoryID > 0)
                    query = query.Where(x => x.ProductCategoryID == _search.ProductCategoryID);
                if (_search.ProductSubCategoryID > 0)
                    query = query.Where(x => x.ProductSubCategoryID == _search.ProductSubCategoryID);
                if (!string.IsNullOrEmpty(_search.Code))
                    query = query.Where(x => x.Code.Contains(_search.Code));
                //if (CS.ChkCreationDateInt == 1)
                //    query = query.Where(x => x.CreationDate == (CS.CreationDate));

                query = query.OrderBy(x => x.ProductCategoryName)
                    .ThenBy(x => x.ProductSubCategoryName)
                    .ThenBy(x => x.Code);
                int pageSize = _search.length != null ? Convert.ToInt32(_search.length) : 0;
                int skip = _search.start != null ? Convert.ToInt32(_search.start) : 0;
                int recordsTotal = 0;

                recordsTotal = query.Count();
                var record = query.ToList().Skip(skip).Take(pageSize);
                var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("ViewShowCosting")]
        public IQueryable<ViewShowCosting> ViewShowCosting()
        {
            return _context.ViewShowCosting.Where(x => x.FormType == 2)
                                    .OrderByDescending(x => x.CostingID).AsQueryable();
        }

        [HttpGet]
        [Route("GetOrderBOM/{ordermasterid}")]
        public IActionResult GetOrderBOM(long ordermasterid)
        {
            try
            {
                var OrderBOM = _context.ViewOrderBOM.Where(x => x.OrderMasterID == ordermasterid)
                                        .OrderBy(x => x.Code).ToList();
                //if (OrderBOM == null)
                //{
                //    return Ok(0);
                //}
                //else
                //{
                return Ok(OrderBOM);
                //}
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetOrderBOMSum/{ordermasterid}")]
        public IActionResult GetOrderBOMSum(long ordermasterid)
        {
            try
            {
                var OrderBOM = _context.ViewOrderBOMSUM.Where(x => x.OrderMasterID == ordermasterid)
                                             .ToList();
                //if (OrderBOM == null)
                //{
                //    return Ok(0);
                //}
                //else
                //{
                return Ok(OrderBOM);
                //}
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpDelete]
        [Route("DeleteMaterial/{costingid}")]
        public IActionResult DeleteMaterial(long costingid)
        {
            try
            {
                var existingMaterial = _context.CostingMaster
                       .Where(x => x.CostingID == costingid)
                       .Include(x => x.CostingRM)
                       .Include(x => x.CostingEl)
                       .Include(x => x.CostingRMComponent)
                       .Include(x => x.CostingSizeRM)
                       .SingleOrDefault();
                if (existingMaterial != null)
                {
                    _context.CostingMaster.Remove(existingMaterial);
                    _context.SaveChanges();
                    return Ok("Record Deleted");
                }
                else
                {
                    return Ok("Not Found");
                }
                //var existingMaterial = _context.CostingMaster.Where(x => x.CostingID == costingid).FirstOrDefault();
                //var existingMaterialRM = _context.CostingRM.Where(x => x.CostingID == costingid).FirstOrDefault();
                //var existingMaterialEL = _context.CostingMaster.Where(x => x.CostingID == costingid && x.FormType == 1).FirstOrDefault();
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetItemBOMDetails/{id}")]
        public IQueryable<ViewItemBOM> GetItemBOMDetails(long id)
        {
            var viewitembom = _context.ViewItemBOM.Where(x => x.CostingID == id)
                                    .OrderBy(x => x.ProductCategoryName).ThenBy(x => x.SubCategoryName).ThenBy(x => x.Full_Name)
                                    .AsQueryable();
            return viewitembom;
        }

        [HttpDelete]
        [Route("DeleteTempPOChild")]
        public IActionResult DeleteTempPOChild()
        {
            try
            {
                var existingtpochild = _context.TempPOChild.AsQueryable();
                if (existingtpochild != null)
                {
                    foreach (var tpochild in existingtpochild)
                    {
                        _context.TempPOChild.Remove(tpochild);
                    }
                    //_context.TempPOChild.Remove(existingtpochild);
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

        [HttpPost]
        [Route("SaveTempPOChild")]
        public IActionResult SaveTempPOChild([FromBody] List<TempPOChild> value)
        {
            try
            {
                foreach (var tpochild in value)
                {
                    _context.TempPOChild.Add(tpochild);
                }
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetTempPOChild")]
        public IQueryable<TempPOChild> GetTempPOChild()
        {
            return _context.TempPOChild.AsQueryable();
        }

        //CostingCurrencyDetails
        [HttpGet]
        [Route("GetNewCostingCurrencyId")]
        public IActionResult GetNewCostingCurrencyId()
        {
            try
            {
                long CostingCurrId = 0;
                var existingCostingCurr = _context.CostingCurrencyDetails.OrderBy(x => x.CostingCurrencyId).LastOrDefault();
                CostingCurrId = (existingCostingCurr == null ? 0 : existingCostingCurr.CostingCurrencyId) + 1;
                return Ok(CostingCurrId);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetCostCurrDetails")]
        public IQueryable<ViewCostingCurrencyDetails> GetCostCurrDetails()
        {
            return _context.ViewCostingCurrencyDetails.OrderBy(x => x.RowID).AsQueryable();
        }

        [HttpGet]
        [Route("GetCostCurrEdit/{id}")]
        public IActionResult GetCostCurrEdit(long id)
        {
            var costcurredit = _context.ViewCostingCurrencyEdit.Where(x => x.CostingId == id)
                                    .OrderBy(x => x.CostingId)
                                    .ThenBy(x => x.SerialNo)
                                    .ToList();
            return Ok(costcurredit);
        }

        //[Route("GetCostForPrint/{id}")]
        //public IQueryable<ViewCostingRM> GetCostForPrint(long id)
        //{
        //    return _context.ViewCostingRM.Where(x => x.CostingID == id).AsQueryable();
        //}

        [HttpGet]
        [Route("GetCostForPrint/{id}")]
        public IQueryable<ViewCostingRMPrint> GetCostForPrint(long id)
        {
            return _context.ViewCostingRMPrint.Where(x => x.CostingID == id)
                                .OrderBy(x => x.DisplayOrder).AsQueryable();
        }

        [HttpGet]
        [Route("GetCostingPrint/{id}")]
        public IActionResult GetCostingPrint(long id)
        {
            List<ViewCostingRMPrint> _lstViewCostingRMPrint = new List<ViewCostingRMPrint>();
            _lstViewCostingRMPrint = _context.ViewCostingRMPrint.Where(x => x.CostingID == id)
                                .OrderBy(x => x.DisplayOrder).ToList();

            List<ViewCostingSizeRM> _lstViewCostingSizeRM = new List<ViewCostingSizeRM>();
            _lstViewCostingSizeRM = _context.ViewCostingSizeRM.Where(x => x.CostingID == id)
                                    .OrderBy(x => x.SerialNo).ToList();

            List<ViewCostingEL> _lstViewCostingEL = new List<ViewCostingEL>();
            _lstViewCostingEL = _context.ViewCostingEL.Where(x => x.CostingID == id)
                                    .OrderBy(x => x.SerialNo).ToList();

            List<ViewCostingCurrencyEdit> _lstViewCostingCurrencyEdit = new List<ViewCostingCurrencyEdit>();
            _lstViewCostingCurrencyEdit = _context.ViewCostingCurrencyEdit.Where(x => x.CostingId == id)
                                    .OrderBy(x => x.CostingId).ThenBy(x => x.SerialNo).ToList();

            var jsonData = new { ViewCostingRMPrint = _lstViewCostingRMPrint, ViewCostingSizeRM = _lstViewCostingSizeRM, ViewCostingEL = _lstViewCostingEL, ViewCostingCurrencyEdit = _lstViewCostingCurrencyEdit };

            return Ok(jsonData);
        }

        [HttpGet]
        [Route("GetViewCostingPendingReport")]
        public IActionResult GetViewCostingPendingReport(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.ViewCostingPendingReport.OrderByDescending(x => x.FitemId));
                else
                    return Ok(_context.ViewCostingPendingReport
                        .Where(x => x.ProductCategoryName.Contains(search) || x.ProductSubCategoryName.Contains(search) || x.Code.Contains(search))
                        .OrderByDescending(x => x.FitemId));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetCostingPending/{id}")]
        public IActionResult GetCostingPending(long id)
        {
            try
            {
                return Ok(_context.ViewCostingPendingReport.Where(x => x.FitemId == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetSizeForCasting/{fitemid}")]
        public IActionResult GetSizeForCasting(long fitemid)
        {
            try
            {
                var SizeId = _context.CostingMaster.Where(x => x.FitemID == fitemid).Select(x => x.SizeId).ToList();
                object List;
                List = _context.ViewProductSize
                                    .Where(x => x.FitemId == fitemid && SizeId.Contains(x.SizeId))
                                    .OrderBy(c => c.SizeId)
                                    .Select(x => new { Id = x.SizeId, Value = x.SizeName }).ToList();
                return Ok(List);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetSizeForCopy/{fitemid}")]
        public IActionResult GetSizeListForCopy(long fitemid)
        {
            try
            {
                var SizeId = _context.CostingMaster.Where(x => x.FitemID == fitemid).Select(x => x.SizeId).ToList();
                object List;
                List = _context.ViewProductSize
                                    .Where(x => x.FitemId == fitemid && !SizeId.Contains(x.SizeId))
                                    .OrderBy(x => x.SizeId)
                                    .Select(x => new { Id = x.SizeId, Value = x.SizeName }).ToList();
                return Ok(List);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetSizeForAnlysis/{fitemid}")]
        public IActionResult GetSizeForAnlysis(long fitemid)
        {
            try
            {
                //var SizeId = _context.CostingMaster.Where(x => x.FitemID == fitemid && x.FormType == 2).Select(x => x.SizeId).ToList();
                //object List;
                //List = _context.ViewProductSize
                //                    .Where(x => x.FitemId == fitemid && !SizeId.Contains(x.SizeId))
                //                    .OrderBy(c => c.SizeId)
                //                    .Select(x => new { Id = x.Size1Id, Value = x.SizeName }).ToList();
                //return Ok(List);

                //var SizeId = _context.CostingMaster.Where(x => x.FitemID == fitemid && x.FormType == 2).Select(x => x.SizeId).ToList();
                object List;
                List = _context.ViewProductSize
                                    .Where(x => x.FitemId == fitemid)
                                    .OrderBy(c => c.SizeId)
                                    .Select(x => new { Id = x.SizeId, Value = x.SizeName }).ToList();
                return Ok(List);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("GetCostingId/{FitemId}/{sizeid}/{colorid}")]
        public IActionResult GetCostingId(long FitemId, int sizeid, int colorid)
        {
            try
            {
                long costingid = 0;
                var obj = _context.CostingMaster.Where(x => x.FitemID == FitemId && x.SizeId == sizeid && x.CLID == colorid).FirstOrDefault();
                costingid = (obj == null ? 0 : obj.CostingID);
                return Ok(costingid);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetCostingRMIsCompFilter/{id}/{ritemid}")]
        public IQueryable<ViewCostingRM> GetCostingRMIsCompFilter(long id, long ritemid)
        {
            if (ritemid > 0)
            {
                return _context.ViewCostingRM.Where(x => x.CostingID == id && x.IsComponent == 1 && x.RItemID == ritemid)
                                       .OrderBy(x => x.SerialNo).AsQueryable();
            }
            else
            {
                return _context.ViewCostingRM.Where(x => x.CostingID == id && x.IsComponent == 1)
                                       .OrderBy(x => x.SerialNo).AsQueryable();
            }
        }

        [HttpGet]
        [Route("GetCompGroupList")]
        public IActionResult GetCompGroupList()
        {
            try
            {
                var list = _context.ComponentGroupDetails.OrderBy(x => x.CompGroupName)
                    .Select(x => new { id = x.CompGroupId, value = x.CompGroupName }).ToList();
                return Ok(list);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetCompGroupList/{id}")]
        public IActionResult GetCompGroupList(int id)
        {
            try
            {
                var list = _context.ComponentGroupDetails.Where(x => x.CompGroupId == id)
                    .OrderBy(x => x.CompGroupName)
                    .Select(x => new { id = x.CompGroupId, value = x.CompGroupName }).ToList();
                return Ok(list);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetComponentList")]
        public IActionResult GetComponentList()
        {
            try
            {
                var list = _context.ComponentDetails.OrderBy(x => x.CompName)
                    .Select(x => new { id = x.CompId, value = x.CompName }).ToList();
                return Ok(list);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetComponentList/{id}")]
        public IActionResult GetComponentList(int id)
        {
            try
            {
                var list = _context.ComponentDetails.Where(x => x.CompGroupId == id)
                    .OrderBy(x => x.CompName)
                    .Select(x => new { id = x.CompId, value = x.CompName }).ToList();
                return Ok(list);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewCostingRMComponentID")]
        public IActionResult GetNewCostingRMComponentID()
        {
            try
            {
                long CostingRMComponentID = 0;
                var existing = _context.CostingRMComponent.OrderBy(x => x.CostingRMComponentID).LastOrDefault();
                CostingRMComponentID = (existing == null ? 0 : existing.CostingRMComponentID) + 1;
                return Ok(CostingRMComponentID);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetCostingRMComponent/{CostingId}/{RitemId}")]
        public IActionResult GetCostingRMComponent(long CostingId, long RitemId)
        {
            try
            {
                var obj2 = _context.ViewCostingRMComponent
                                 .Where(x => x.CostingID == CostingId && x.RitemId == RitemId)
                                 .OrderBy(x => x.SerialNo)
                                 .ToList();
                return Ok(obj2);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //[HttpPost]
        //[Route("SaveComponent")]
        //public IActionResult SaveComponent([FromBody]List<CostingRMComponent> value)
        //{
        //    try
        //    {
        //        double totalarea_sqinch = 0;
        //        double totalarea_sqft = 0;

        //        var existingCostingRMComp = _context.CostingRMComponent
        //                .Where(x => x.CostingID == value[0].CostingID && x.RitemId == value[0].RitemId)
        //                .ToList();

        //        if (existingCostingRMComp.Count > 0)
        //        {
        //            // Delete children 
        //            foreach (var ExistingCostingRMComponent in existingCostingRMComp)
        //            {
        //                _context.CostingRMComponent.Remove(ExistingCostingRMComponent);
        //            }
        //            _context.SaveChanges();
        //        }

        //        foreach (var childRMComponent in value)
        //        {
        //            // Insert child 2
        //            CostingRMComponent newChild = new CostingRMComponent();
        //            newChild.CostingRMComponentID = childRMComponent.CostingRMComponentID;
        //            newChild.CostingID = childRMComponent.CostingID;
        //            newChild.RitemId = childRMComponent.RitemId;
        //            newChild.CompID = childRMComponent.CompID;
        //            newChild.Length = childRMComponent.Length;
        //            newChild.Breadth = childRMComponent.Breadth;
        //            newChild.Height = childRMComponent.Height;
        //            newChild.CompQty = childRMComponent.CompQty;
        //            newChild.Area = childRMComponent.Area;
        //            newChild.SerialNo = childRMComponent.SerialNo;

        //            totalarea_sqinch += childRMComponent.Area;

        //            _context.CostingRMComponent.Add(newChild);
        //        } 

        //        totalarea_sqft = totalarea_sqinch / 144;
        //        var existingCostingRM = _context.CostingRM
        //             .Where(x => x.CostingID == value[0].CostingID && x.RItemID == value[0].RitemId)
        //             .SingleOrDefault();

        //        existingCostingRM.RMQty = Math.Round(totalarea_sqft, 3); 

        //        _context.SaveChanges();
        //        return Ok("Record Saved");
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        [HttpPost]
        [Route("SaveComponent")]
        public IActionResult SaveComponent([FromBody] CostingMaster value)
        {
            try
            {
                var ritemid = value.CostingRMComponent.FirstOrDefault().RitemId;
                var existingCosting = _context.CostingMaster
                        .Where(x => x.CostingID == value.CostingID)
                        .Include(x => x.CostingRMComponent)
                        .SingleOrDefault();

                if (existingCosting != null)
                {
                    // Update parent
                    //_context.Entry(existingCosting).CurrentValues.SetValues(value);
                    //existingCostingRM.RMQty = value.RMQty;

                    // Delete children 
                    foreach (var ExistingCostingRMComponent in existingCosting.CostingRMComponent.ToList())
                    {
                        if (ExistingCostingRMComponent.RitemId == ritemid)
                        {
                            _context.CostingRMComponent.Remove(ExistingCostingRMComponent);
                        }
                    }

                    long rid = 0;
                    // Update and Insert children
                    foreach (var childRMComponent in value.CostingRMComponent)
                    {
                        // Insert child 2
                        CostingRMComponent newChild = new CostingRMComponent();
                        newChild.CostingRMComponentID = childRMComponent.CostingRMComponentID;
                        newChild.CostingID = childRMComponent.CostingID;
                        newChild.RitemId = childRMComponent.RitemId;
                        newChild.CompID = childRMComponent.CompID;
                        newChild.CompGroupId = childRMComponent.CompGroupId;
                        newChild.Length = childRMComponent.Length;
                        newChild.Breadth = childRMComponent.Breadth;
                        newChild.Height = childRMComponent.Height;
                        newChild.CompQty = childRMComponent.CompQty;
                        newChild.Area = childRMComponent.Area;
                        newChild.SerialNo = childRMComponent.SerialNo;
                        newChild.Remark = childRMComponent.Remark;
                        newChild.Photo = childRMComponent.Photo;
                        rid = childRMComponent.RitemId;
                        existingCosting.CostingRMComponent.Add(newChild);
                    }

                    var existingCostingRM = _context.CostingRM
                     .Where(x => x.CostingID == value.CostingID && x.RItemID == rid)
                     .SingleOrDefault();

                    //existingCostingRM.RMQty = Math.Round(totalarea_sqft, 3);
                    existingCostingRM.RMQty = value.RMTotal;

                    _context.SaveChanges();
                }
                return Ok("Record Saved");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }


        [HttpPost]
        [Route("PostNewMaterial")]
        public IActionResult PostNewMaterial([FromBody] CostingMaster value)
        {
            try
            {
                long CostingSizeRMId = 0;
                var existing = _context.CostingSizeRM.OrderBy(x => x.CostingSizeRMId).LastOrDefault();
                CostingSizeRMId = (existing == null ? 0 : existing.CostingSizeRMId) + 1;
                //var CostingSizeRMId = _context.CostingSizeRM.Max(x => x.CostingSizeRMId);
                //CostingSizeRMId++;
                foreach (var record in value.CostingSizeRM)
                {
                    record.CostingSizeRMId = CostingSizeRMId;
                    CostingSizeRMId++;
                }

                _context.CostingMaster.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }


        [HttpPut]
        [Route("PutNewMaterial")]
        public IActionResult PutNewMaterial([FromBody] CostingMaster value)
        {
            try
            {
                var existingCosting = _context.CostingMaster
                        .Where(x => x.CostingID == value.CostingID)
                        .Include(x => x.CostingRMComponent)
                        .Include(x => x.CostingRM)
                        .Include(x => x.CostingSizeRM)
                        .SingleOrDefault();

                if (existingCosting != null)
                {
                    //value.CreationDate = existingCosting.CreationDate;
                    //_context.Entry(existingCosting).CurrentValues.SetValues(value);
                    //existingCosting.FormType = 1;
                    existingCosting.UpdationDate = value.UpdationDate;
                    _context.CostingMaster.Update(existingCosting);

                    // CostingRMComponent
                    foreach (var existing in existingCosting.CostingRMComponent.ToList())
                    {
                        _context.CostingRMComponent.Remove(existing);
                    }

                    foreach (var child in value.CostingRMComponent)
                    {
                        existingCosting.CostingRMComponent.Add(child);
                    }

                    // CostingRM
                    foreach (var existing in existingCosting.CostingRM.ToList())
                    {
                        _context.CostingRM.Remove(existing);
                    }

                    foreach (var child in value.CostingRM)
                    {
                        existingCosting.CostingRM.Add(child);
                    }

                    // CostingSizeRM

                    foreach (var existing in existingCosting.CostingSizeRM.ToList())
                    {
                        _context.CostingSizeRM.Remove(existing);
                    }
                    Int64 CostingSizeRMId = 0; ;
                    CostingSizeRM _oCostingSizeRM = new CostingSizeRM();
                    _oCostingSizeRM = _context.CostingSizeRM.OrderByDescending(x => x.CostingSizeRMId).LastOrDefault();
                    if (_oCostingSizeRM != null)
                    {
                        CostingSizeRMId = _oCostingSizeRM.CostingSizeRMId + 1;
                    }
                    else
                    {
                        CostingSizeRMId = 1;
                    }
                    foreach (var child in value.CostingSizeRM)
                    {
                        child.CostingSizeRMId = CostingSizeRMId;
                        CostingSizeRMId++;
                        existingCosting.CostingSizeRM.Add(child);
                    }

                    _context.SaveChanges();
                }
                return Ok("Record Updated");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetCostingRMComponent/{CostingId}")]
        public IActionResult GetCostingRMComponent(long CostingId)
        {
            try
            {
                var obj2 = _context.ViewCostingRMComponent
                                 .Where(x => x.CostingID == CostingId)
                                 .OrderBy(x => x.SerialNo)
                                 .ToList();
                return Ok(obj2);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        [Route("PutCompPhoto")]
        public IActionResult PutCompPhoto([FromBody] CostingRMComponent value)
        {
            try
            {
                var existingCosting = _context.CostingRMComponent
                        .Where(x => x.CostingRMComponentID == value.CostingRMComponentID)
                        .SingleOrDefault();

                if (existingCosting != null)
                {
                    existingCosting.Photo = value.Photo;
                    _context.SaveChanges();
                }
                return Ok("Record Updated");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        [Route("PutMatReviewedStatus")]
        public IActionResult PutMatReviewedStatus([FromBody] CostingMaster value)
        {
            try
            {

                var existing = _context.CostingMaster.Find(value.CostingID);
                if (existing != null)
                {
                    existing.MatReviewedStatus = value.MatReviewedStatus;
                    existing.MatReviewedDate = value.MatReviewedDate;
                    existing.MatReviewedUserId = value.MatReviewedUserId;

                    _context.CostingMaster.Update(existing);

                    MaterialReviewLog materialReviewLog = new MaterialReviewLog();
                    long MatRewLogId = 0;
                    var existingmatrewlog = _context.MaterialReviewLog.OrderBy(x => x.MatRewlogId).LastOrDefault();
                    MatRewLogId = (existingmatrewlog == null ? 0 : existingmatrewlog.MatRewlogId) + 1;
                    materialReviewLog.MatRewlogId = MatRewLogId;
                    materialReviewLog.CostingId = value.CostingID;
                    materialReviewLog.UserId = value.MatReviewedUserId;
                    materialReviewLog.ReviewStatus = value.MatReviewedStatus;
                    materialReviewLog.EntryDate = value.MatReviewedDate;
                    _context.MaterialReviewLog.Add(materialReviewLog);
                    _context.SaveChanges();
                    return Ok("Record Updated");
                }
                return Ok("Not Found");

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("ViewShowMaterialSearch")]
        public IActionResult ViewShowMaterialSearch([FromBody] CostingSearch _search)
        {
            try
            {
                IQueryable<ViewCostingList> query = _context.ViewCostingList;
                if (_search.ReviewID > 0)
                {
                    if (_search.ReviewID == 2)
                        query = query.Where(x => x.MatReviewedStatus == 0);
                    else if (_search.ReviewID == 3)
                        query = query.Where(x => x.MatReviewedStatus > 0);
                }

                if (_search.BuyerID > 0)
                    query = query.Where(x => x.BuyerId == _search.BuyerID);

                if (!string.IsNullOrEmpty(_search.Code))
                    query = query.Where(x => x.Code.Contains(_search.Code));
                if (_search.ChkCreationDateInt == 1)
                    query = query.Where(x => x.CreationDate == (_search.CreationDate));

                if (_search.ChkUpdationDateFromInt == 1 && _search.ChkUpdationDateToInt == 1)
                    query = query.Where(x => x.UpdationDate >= (_search.UpdationDateFrom) && x.UpdationDate <= _search.UpdationDateTo);
                if (_search.ChkUpdationDateFromInt == 1 && _search.ChkUpdationDateToInt == 0)
                    query = query.Where(x => x.UpdationDate == (_search.UpdationDateFrom));

                query = query.OrderByDescending(x => x.CostingID);
                int pageSize = _search.length != null ? Convert.ToInt32(_search.length) : 0;
                int skip = _search.start != null ? Convert.ToInt32(_search.start) : 0;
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
        //[HttpPost]
        //[Route("ViewShowMaterialSearch")]
        //public IActionResult ViewShowMaterialSearch([FromBody]CostingSearch CS)
        //{
        //    try
        //    {
        //        IQueryable<ViewShowCosting> query = _context.ViewShowCosting.Where(x => x.FormType == 1);

        //        if (CS.BuyerID > 0)
        //            query = query.Where(x => x.BuyerId == CS.BuyerID);

        //        if (!string.IsNullOrEmpty(CS.Code))
        //            query = query.Where(x => x.Code.Contains(CS.Code));
        //        if (CS.ChkCreationDateInt == 1)
        //            query = query.Where(x => x.CreationDate == (CS.CreationDate));

        //        if (CS.ChkUpdationDateFromInt == 1 && CS.ChkUpdationDateToInt == 1)
        //            query = query.Where(x => x.UpdationDate >= (CS.UpdationDateFrom) && x.UpdationDate <= CS.UpdationDateTo);
        //        if (CS.ChkUpdationDateFromInt == 1 && CS.ChkUpdationDateToInt == 0)
        //            query = query.Where(x => x.UpdationDate == (CS.UpdationDateFrom));

        //        query = query.OrderByDescending(x => x.CostingID);
        //        var record = query.ToList();
        //        return Ok(record);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        // }

        [HttpPost]
        [Route("OrderItemInBOM")]
        public IActionResult OrderItemInBOM([FromBody] CostingSearch CS)
        {
            try
            {
                IQueryable<ViewOrderBOM> query = _context.ViewOrderBOM.Where(x => x.OrderMasterID == CS.OrderMasterId && x.RItemID == CS.RitemId);

                var record = query.ToList();
                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //[Route("PutRMinProduct")]
        //public IActionResult PutRMinProduct([FromBody]CostingSearch value)
        //{
        //    try
        //    {
        //        var supplier = _context.RItemSupp.Where(x => x.RItem_Id == value.UpdateRItemID).FirstOrDefault();
        //        long suppid = 0;
        //        if (supplier != null)
        //        {
        //            suppid = supplier.SupplierId;
        //        }

        //        var existingCostingRM = _context.CostingRM.Where(x => x.CostingID == value.CostingID && x.RItemID == value.RitemId).FirstOrDefault();
        //        if (existingCostingRM != null)
        //        {
        //            existingCostingRM.RItemID = value.UpdateRItemID;
        //            existingCostingRM.SupplierId = suppid;
        //            _context.CostingRM.Update(existingCostingRM);

        //            var existingCostingRMComponent = _context.CostingRMComponent.Where(x => x.CostingID == value.CostingID && x.RitemId == value.RitemId).FirstOrDefault();
        //            existingCostingRMComponent.RitemId = value.UpdateRItemID;
        //            existingCostingRMComponent.SupplierId = suppid;
        //            _context.CostingRMComponent.Update(existingCostingRMComponent);
        //        }
        //        _context.SaveChanges();
        //        var result = "Record Update";
        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        [HttpPut]
        [Route("PutRMinProduct")]
        public IActionResult PutRMinProduct([FromBody] List<CostingSearch> value)
        {
            try
            {
                var existing = _context.TempCostigIDsForUpdateCosting.ToList();
                _context.TempCostigIDsForUpdateCosting.RemoveRange(existing);
                _context.SaveChanges();
                long temptableid = 1;

                foreach (var onerecord in value)
                {
                    //Insert costing ids
                    TempCostigIDsForUpdateCosting _tempobj = new TempCostigIDsForUpdateCosting();
                    temptableid++;
                    _tempobj.TempTableID = temptableid;
                    _tempobj.CostingID = onerecord.CostingID;
                    _context.TempCostigIDsForUpdateCosting.Add(_tempobj);
                    // 

                    var supplier = _context.RItemSupp.Where(x => x.RItem_Id == onerecord.UpdateRItemID).FirstOrDefault();
                    long suppid = 0;
                    if (supplier != null)
                    {
                        suppid = supplier.SupplierId;
                    }

                    var existingCostingRM = _context.CostingRM.Where(x => x.CostingID == onerecord.CostingID && x.RItemID == onerecord.RitemId).FirstOrDefault();
                    if (existingCostingRM != null)
                    {
                        var objrm = _context.RitemMaster.Where(x => x.RitemId == onerecord.UpdateRItemID).FirstOrDefault();
                        existingCostingRM.RItemID = onerecord.UpdateRItemID;
                        existingCostingRM.SupplierId = suppid;

                        existingCostingRM.RMPrice = objrm.CostPrice;
                        existingCostingRM.RMCAmount = existingCostingRM.CAfterWAS * objrm.CostPrice;
                        existingCostingRM.RMBAmount = existingCostingRM.BOMAfterWas * objrm.CostPrice;
                        _context.CostingRM.Update(existingCostingRM);

                        var existingCostingRMComponent = _context.CostingRMComponent.Where(x => x.CostingID == onerecord.CostingID && x.RitemId == onerecord.RitemId).FirstOrDefault();
                        existingCostingRMComponent.RitemId = onerecord.UpdateRItemID;
                        existingCostingRMComponent.SupplierId = suppid;
                        _context.CostingRMComponent.Update(existingCostingRMComponent);
                    }
                }
                _context.SaveChanges();
                _context.Database.ExecuteSqlRaw("EXEC SP_UpdateCostingAfterRMPriceChanges ");
                var result = "Record Update";
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        [Route("PutRMinProductSizeWise")]
        public IActionResult PutRMinProductSizeWise([FromBody] List<CostingSearch> value)
        {
            try
            {
                var existing = _context.TempCostigIDsForUpdateCosting.ToList();
                _context.TempCostigIDsForUpdateCosting.RemoveRange(existing);
                _context.SaveChanges();
                //long temptableid = _context.TempCostigIDsForUpdateCosting.Max(x => x.TempTableID);
                long temptableid = 1;

                var supplier = _context.RItemSupp.Where(x => x.RItem_Id == value.FirstOrDefault().UpdateRItemID).FirstOrDefault();
                long suppid = 0;
                if (supplier != null)
                {
                    suppid = supplier.SupplierId;
                }

                var objrm = _context.RitemMaster.Where(x => x.RitemId == value.FirstOrDefault().UpdateRItemID).FirstOrDefault();

                foreach (var onerecord in value)
                {
                    //Insert costing ids
                    TempCostigIDsForUpdateCosting _tempobj = new TempCostigIDsForUpdateCosting();
                    temptableid++;
                    _tempobj.TempTableID = temptableid;
                    _tempobj.CostingID = onerecord.CostingID;
                    _context.TempCostigIDsForUpdateCosting.Add(_tempobj);

                    var existingCostingSizeRM = _context.CostingSizeRM.Where(x => x.CostingID == onerecord.CostingID && x.SizeId == onerecord.SizeId && x.RItemID == onerecord.RitemId).FirstOrDefault();
                    if (existingCostingSizeRM != null)
                    {
                        existingCostingSizeRM.RItemID = onerecord.UpdateRItemID;
                        existingCostingSizeRM.SupplierId = suppid;
                        existingCostingSizeRM.RMPrice = objrm.CostPrice;
                        existingCostingSizeRM.RMCAmount = existingCostingSizeRM.CAfterWAS * objrm.CostPrice;
                        existingCostingSizeRM.RMBAmount = existingCostingSizeRM.BOMAfterWas * objrm.CostPrice;
                        _context.CostingSizeRM.Update(existingCostingSizeRM);
                    }
                }
                _context.SaveChanges();
                _context.Database.ExecuteSqlRaw("EXEC SP_UpdateCostingAfterRMPriceChanges ");
                var result = "Record Update";
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        [Route("PutCostingWithCurrentRMPrice")]
        public IActionResult PutCostingWithCurrentRMPrice([FromBody] CostingMaster value)
        {
            try
            {
                long costingid = 0;
                var obj = _context.CostingMaster.Where(x => x.FitemID == value.FitemID && x.SizeId == value.SizeId).FirstOrDefault();
                costingid = (obj == null ? 0 : obj.CostingID);

                if (costingid > 0)
                {
                    var existing = _context.TempCostigIDsForUpdateCosting.ToList();
                    _context.TempCostigIDsForUpdateCosting.RemoveRange(existing);
                    _context.SaveChanges();

                    long temptableid = _context.TempCostigIDsForUpdateCosting.Max(x => x.TempTableID);
                    temptableid++;
                    TempCostigIDsForUpdateCosting _tempobj = new TempCostigIDsForUpdateCosting();
                    _tempobj.TempTableID = temptableid;
                    _tempobj.CostingID = costingid;
                    _context.TempCostigIDsForUpdateCosting.Add(_tempobj);
                    _context.SaveChanges();

                    _context.Database.ExecuteSqlRaw("EXEC SP_UpdateCostingRMPrice ");
                    _context.Database.ExecuteSqlRaw("EXEC SP_UpdateCostingAfterRMPriceChanges ");
                    return Ok("Record Updated");
                }
                else
                {
                    return Ok("Costing Not Found");
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        #region RMCombo

        [HttpGet]
        [Route("GetRMComboID")]
        public IActionResult GetRMComboID()
        {
            try
            {
                long RMComboID = 0;
                var lastRecord = _context.RMComboMaster.OrderBy(x => x.RMComboID).LastOrDefault();
                RMComboID = (lastRecord == null ? 0 : lastRecord.RMComboID) + 1;
                return Ok(RMComboID);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewRMComboChildID")]
        public IActionResult GetNewRMComboChildID()
        {
            try
            {
                long RMComboChildID = 0;
                var lastRecord = _context.RMComboChild.OrderBy(x => x.RMComboChildID).LastOrDefault();
                RMComboChildID = (lastRecord == null ? 0 : lastRecord.RMComboChildID) + 1;
                return Ok(RMComboChildID);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("PostRMCombo")]
        public IActionResult PostRMCombo([FromBody] RMComboMaster value)
        {
            try
            {
                _context.RMComboMaster.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        [Route("PutRMCombo")]
        public IActionResult PutRMCombo([FromBody] RMComboMaster value)
        {
            try
            {
                var existingData = _context.RMComboMaster
                        .Where(x => x.RMComboID == value.RMComboID)
                        .Include(x => x.RMComboChild)
                        .SingleOrDefault();

                if (existingData != null)
                {
                    // Update parent
                    _context.Entry(existingData).CurrentValues.SetValues(value);

                    // Delete children
                    foreach (var ExistingRMComboChild in existingData.RMComboChild.ToList())
                    {
                        _context.RMComboChild.Remove(ExistingRMComboChild);
                    }

                    // Update and Insert children
                    foreach (var childRMC in value.RMComboChild)
                    {
                        // Insert child 1
                        RMComboChild newChild = new RMComboChild();
                        newChild.RMComboChildID = childRMC.RMComboChildID;
                        newChild.RMComboID = childRMC.RMComboID;
                        newChild.RitemId = childRMC.RitemId;
                        newChild.CompID = childRMC.CompID;
                        newChild.CompQty = childRMC.CompQty;
                        newChild.SerialNo = childRMC.SerialNo;
                        newChild.CompGroupId = childRMC.CompGroupId;
                        newChild.Remark = childRMC.Remark;
                        newChild.Photo = childRMC.Photo;
                        newChild.RMQty = childRMC.RMQty;
                        newChild.SupplierId = childRMC.SupplierId;
                        newChild.ProcessID = childRMC.ProcessID;

                        existingData.RMComboChild.Add(newChild);
                    }
                    _context.SaveChanges();

                }
                return Ok("Record Updated");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetProductList")]
        public IActionResult GetProductList(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.ProductDetails.OrderByDescending(x => x.FitemId));
                else
                    return Ok(_context.ProductDetails.Where(x => x.Name.Contains(search)).OrderByDescending(x => x.FitemId));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetComboList")]
        public IActionResult GetComboList()
        {
            try
            {
                object rmlist;
                rmlist = _context.RMComboMaster
                                    .OrderBy(c => c.ComboName)
                                    .Select(x => new { Id = x.RMComboID, Value = x.ComboName }).ToList();
                return Ok(rmlist);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetRMComboId/{ComboID}")]
        public IActionResult GetRMComboId(long ComboID)
        {
            try
            {
                long comboid = 0;
                var obj = _context.RMComboMaster.Where(x => x.RMComboID == ComboID).FirstOrDefault();
                comboid = (obj == null ? 0 : obj.RMComboID);
                return Ok(comboid);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetRMCombo/{comboid}")]
        public IActionResult GetRMCombo(long comboid)
        {
            try
            {
                var obj2 = _context.ViewRMCombo
                                 .Where(x => x.RMComboID == comboid)
                                 .OrderBy(x => x.SerialNo)
                                 .ToList();
                return Ok(obj2);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        #endregion

        #region UseCombo
        [HttpGet]
        [Route("GetViewCostingProductForRMCombo/{BelongTo}")]
        public IActionResult GetViewCostingProductForRMCombo(long BelongTo)
        {
            try
            {
                var list = _context.ViewCostingProductForRMCombo.Where(x => x.BelongTo == BelongTo)
                    .OrderBy(x => x.Code).ToList();
                return Ok(list);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewCostingFitemID/{Fitemid}")]
        public IActionResult GetNewCostingFitemID(long Fitemid)
        {
            try
            {
                long CostingRMComponentID = 0;
                var existing = _context.CostingMaster.Where(x => x.FitemID == Fitemid)
                    .Select(x => new { Id = x.CostingID })
                    .LastOrDefault();
                CostingRMComponentID = (existing == null ? 0 : existing.Id);
                return Ok(CostingRMComponentID);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }


        [HttpPut]
        [Route("SaveUseCombo")]
        public IActionResult SaveUseCombo([FromBody] List<CostingMaster> value)
        {
            try
            {
                var combo = _context.ViewRMCombo.Where(x => x.RMComboID == value.FirstOrDefault().CLID).ToList();
                long CostingRMID = NewCostingRMID();
                long CostingRMComponentID = _context.CostingRMComponent.Max(x => x.CostingRMComponentID);
                foreach (CostingMaster onerow in value)
                {
                    foreach (ViewRMCombo comborow in combo)
                    {
                        CostingRMID++;
                        CostingRM _rm = new CostingRM();
                        _rm.CostingRMID = CostingRMID;
                        _rm.CostingID = onerow.CostingID;
                        _rm.RItemID = comborow.RitemId;
                        _rm.RMQty = comborow.RMQty;
                        _rm.CWAS = 0;
                        _rm.CAfterWAS = 0;
                        _rm.RMPrice = 0;
                        _rm.RMCAmount = 0;
                        _rm.RMCAmount = 0;
                        _rm.BOMWAS = 0;
                        _rm.BOMAfterWas = 0;
                        _rm.SerialNo = 0;
                        _rm.IsComponent = 0;
                        _rm.SupplierId = comborow.SupplierId;
                        _context.CostingRM.Add(_rm);

                        CostingRMComponentID++;
                        CostingRMComponent _rmComponent = new CostingRMComponent();
                        _rmComponent.CostingRMComponentID = CostingRMComponentID++;
                        _rmComponent.CostingID = onerow.CostingID;
                        _rmComponent.RitemId = comborow.RitemId;
                        _rmComponent.CompID = comborow.CompID;
                        _rmComponent.Length = 0;
                        _rmComponent.Breadth = 0;
                        _rmComponent.Height = 0;
                        _rmComponent.CompQty = comborow.CompQty;
                        _rmComponent.Area = 0;
                        _rmComponent.SerialNo = 0;
                        _rmComponent.CompGroupId = comborow.CompGroupId;
                        _rmComponent.Remark = comborow.Remark;
                        _rmComponent.Photo = comborow.Photo;
                        _rmComponent.RMQty = comborow.RMQty;
                        _rmComponent.SupplierId = comborow.SupplierId;
                        _rmComponent.ProcessID = comborow.ProcessID;
                        _context.CostingRMComponent.Add(_rmComponent);
                    }
                    _context.SaveChanges();
                }
                _context.SaveChanges();
                return Ok("Record Save");
            }

            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        #endregion
        [HttpPost]
        [Route("MultipleCostingCopy")]
        public IActionResult MultipleCostingCopy([FromBody] CopyCostingModel obj)
        {
            try
            {
                long CostingID = _context.CostingMaster.Max(x => x.CostingID);
                long CostingRMComponentID = _context.CostingRMComponent.Max(x => x.CostingRMComponentID);
                long CostingRMID = _context.CostingRM.Max(x => x.CostingRMID);

                long CostingElID = 0;
                var existing_CostingEl = _context.CostingEl.OrderBy(x => x.CostingElID).LastOrDefault();
                CostingElID = (existing_CostingEl == null ? 0 : existing_CostingEl.CostingElID) + 1;

                long CostingSizeRMId = 0;
                var existing_CostingSizeRM = _context.CostingSizeRM.OrderBy(x => x.CostingSizeRMId).LastOrDefault();
                CostingSizeRMId = (existing_CostingSizeRM == null ? 0 : existing_CostingSizeRM.CostingSizeRMId) + 1;

                //long CostingSizeRMId = _context.CostingSizeRM.Max(x => x.CostingSizeRMId);

                CostingMaster _oCostingMaster = _context.CostingMaster.Where(x => x.FitemID == obj.FitemId).FirstOrDefault();
                var id = _oCostingMaster.CostingID;
                foreach (var fitemid in obj.MultipleProductId)
                {
                    var ProductValues = _context.ProductDetails.Where(x => x.FitemId == fitemid).FirstOrDefault();
                    CostingMaster _oCopyCostingMaster = new CostingMaster();
                    CostingID++;
                    _oCopyCostingMaster.CostingID = CostingID;
                    _oCopyCostingMaster.FitemID = fitemid;
                    _oCopyCostingMaster.SizeId = ProductValues.SizeId;
                    _oCopyCostingMaster.CLID = ProductValues.Color;
                    _oCopyCostingMaster.RMTotal = _oCostingMaster.RMTotal;
                    _oCopyCostingMaster.ElementTotal = _oCostingMaster.ElementTotal;
                    _oCopyCostingMaster.Forwording = 0;
                    _oCopyCostingMaster.Freight = 0;
                    _oCopyCostingMaster.Packing = 0;
                    _oCopyCostingMaster.Labour = 0;
                    _oCopyCostingMaster.GrandTotal = _oCostingMaster.GrandTotal;
                    _oCopyCostingMaster.OHPer = _oCostingMaster.OHPer;
                    _oCopyCostingMaster.OHPerAmt = _oCostingMaster.OHPerAmt;
                    _oCopyCostingMaster.OHAmt = _oCostingMaster.OHAmt;
                    _oCopyCostingMaster.ProfitPer = _oCostingMaster.ProfitPer;
                    _oCopyCostingMaster.ProfitPerAmt = _oCostingMaster.ProfitPerAmt;
                    _oCopyCostingMaster.ProfitAmt = _oCostingMaster.ProfitAmt;
                    _oCopyCostingMaster.ComPer = _oCostingMaster.ComPer;
                    _oCopyCostingMaster.ComPerAmt = _oCostingMaster.ComPerAmt;
                    _oCopyCostingMaster.ComAmt = _oCostingMaster.ComAmt;
                    _oCopyCostingMaster.CostingPrice = _oCostingMaster.CostingPrice;
                    _oCopyCostingMaster.Freight = _oCostingMaster.Freight;
                    _oCopyCostingMaster.SEAFreight = 0;
                    _oCopyCostingMaster.AIRFreight = 0;
                    _oCopyCostingMaster.CostingAfterLabour = 0;
                    _oCopyCostingMaster.CostingAfterTaxes = 0;
                    _oCopyCostingMaster.ManDays = 0;
                    _oCopyCostingMaster.Sessionyear = API.Helper.Create_Session();
                    _oCopyCostingMaster.UserId = 1;
                    _oCopyCostingMaster.Remark = "-";

                    _oCopyCostingMaster.FormType = _oCostingMaster.FormType;
                    _oCopyCostingMaster.CreationDate = DateTime.Now.Date;
                    _oCopyCostingMaster.IdentifiedBy = 0;
                    _oCopyCostingMaster.BomRMTotal = 0;//CostingOBJ.BomRMTotal;
                    _oCopyCostingMaster.BomGrandTotal = 0;//CostingOBJ.BOMGrandTotal;
                    _oCopyCostingMaster.BOMOHPerAmt = 0;
                    _oCopyCostingMaster.BomOHAmt = 0;//CostingOBJ.BomOHAmt;
                    _oCopyCostingMaster.BOMProfitPerAmt = 0;
                    _oCopyCostingMaster.BomProfitAmt = 0;// CostingOBJ.BomProfitAmt;
                    _oCopyCostingMaster.BOMComPerAmt = 0;
                    _oCopyCostingMaster.BomComAmt = 0;// CostingOBJ.BomComAmt;
                    _oCopyCostingMaster.BomCostingPrice = 0;// CostingOBJ.BomCostingPrice;
                    _oCopyCostingMaster.BomAfterLabour = 0;
                    _oCopyCostingMaster.BomAfterTax = 0;
                    _oCopyCostingMaster.HighPer = 0;
                    _oCopyCostingMaster.MedPer = 0;
                    _oCopyCostingMaster.Lowper = 0;
                    _oCopyCostingMaster.Increaseper = 0;
                    _oCopyCostingMaster.FinishInHouse = "-";
                    _oCopyCostingMaster.Coments = "-";
                    _oCopyCostingMaster.UpdationDate = _oCostingMaster.UpdationDate;

                    _oCopyCostingMaster.MatReviewedStatus = 0;
                    _oCopyCostingMaster.MatReviewedDate = DateTime.Now.Date;
                    _oCopyCostingMaster.MatReviewedUserId = 0;

                    List<CostingRM> _oCostingRM = _context.CostingRM.Where(x => x.CostingID == id).ToList();
                    List<CostingRM> _oCopyCostingRM = new List<CostingRM>();
                    for (int i = 0; i < _oCostingRM.Count; i++)
                    {
                        CostingRMID++;
                        CostingRM _costingrm = new CostingRM();
                        _costingrm.CostingRMID = CostingRMID;
                        _costingrm.CostingID = CostingID;
                        _costingrm.RItemID = _oCostingRM[i].RItemID;
                        _costingrm.RMQty = _oCostingRM[i].RMQty;

                        _costingrm.Remark = _oCostingRM[i].Remark;
                        _costingrm.CWAS = _oCostingRM[i].CWAS;
                        _costingrm.CAfterWAS = _oCostingRM[i].CAfterWAS;
                        _costingrm.RMPrice = _oCostingRM[i].RMPrice;
                        _costingrm.RMCAmount = _oCostingRM[i].RMCAmount;
                        _costingrm.BOMWAS = _oCostingRM[i].BOMWAS;
                        _costingrm.BOMAfterWas = _oCostingRM[i].BOMAfterWas;
                        _costingrm.RMBAmount = _oCostingRM[i].RMBAmount;
                        _costingrm.SerialNo = i + 1;
                        _costingrm.IsComponent = _oCostingRM[i].IsComponent;
                        _costingrm.SupplierId = _oCostingRM[i].SupplierId;
                        lock (_oCopyCostingRM)
                        {
                            _oCopyCostingRM.Add(_costingrm);
                        }

                    }
                    _oCopyCostingMaster.CostingRM = _oCopyCostingRM;

                    List<CostingRMComponent> _oCostingComponet = _context.CostingRMComponent.Where(x => x.CostingID == id).ToList();
                    List<CostingRMComponent> _oCopyCostingComponet = new List<CostingRMComponent>();
                    for (int i = 0; i < _oCostingComponet.Count; i++)
                    {
                        CostingRMComponentID++;
                        CostingRMComponent _costingrmcomponent = new CostingRMComponent();
                        _costingrmcomponent.CostingRMComponentID = CostingRMComponentID;
                        _costingrmcomponent.CostingID = CostingID;
                        _costingrmcomponent.RitemId = _oCostingComponet[i].RitemId;
                        _costingrmcomponent.CompID = _oCostingComponet[i].CompID;
                        _costingrmcomponent.CompGroupId = _oCostingComponet[i].CompGroupId;
                        _costingrmcomponent.Length = _oCostingComponet[i].Length;
                        _costingrmcomponent.Breadth = _oCostingComponet[i].Breadth;
                        _costingrmcomponent.Height = _oCostingComponet[i].Height;
                        _costingrmcomponent.CompQty = _oCostingComponet[i].CompQty;
                        _costingrmcomponent.Area = _oCostingComponet[i].Area;
                        _costingrmcomponent.SerialNo = _oCostingComponet[i].SerialNo;
                        _costingrmcomponent.Remark = _oCostingComponet[i].Remark;
                        _costingrmcomponent.Photo = _oCostingComponet[i].Photo;
                        _costingrmcomponent.CompGroupId = _oCostingComponet[i].CompGroupId;
                        _costingrmcomponent.RMQty = _oCostingComponet[i].RMQty;

                        _costingrmcomponent.SupplierId = _oCostingComponet[i].SupplierId;

                        lock (_oCopyCostingComponet)
                        {
                            _oCopyCostingComponet.Add(_costingrmcomponent);
                        }

                    }
                    _oCopyCostingMaster.CostingRMComponent = _oCopyCostingComponet;


                    List<CostingEl> _oCostingEl = _context.CostingEl.Where(x => x.CostingID == id).ToList();
                    List<CostingEl> _oCopyCostingEl = new List<CostingEl>();
                    for (int i = 0; i < _oCostingEl.Count; i++)
                    {
                        CostingElID++;
                        CostingEl _costingel = new CostingEl();
                        _costingel.CostingElID = CostingElID;
                        _costingel.CostingID = CostingID;
                        _costingel.CostingElementID = _oCostingEl[i].CostingElementID;
                        _costingel.Percent = _oCostingEl[i].Percent;
                        _costingel.ElementAmount = _oCostingEl[i].ElementAmount;
                        _costingel.SerialNo = i + 1;
                        lock (_oCopyCostingEl)
                        {
                            _oCopyCostingEl.Add(_costingel);
                        }
                    }
                    _oCopyCostingMaster.CostingEl = _oCopyCostingEl;

                    List<CostingSizeRM> _ocostingSizeRM = _context.CostingSizeRM.Where(x => x.CostingID == id).OrderBy(x => x.CostingID).ToList();
                    List<CostingSizeRM> _oCopyCostingSizeRM = new List<CostingSizeRM>();
                    for (int i = 0; i < _ocostingSizeRM.Count; i++)
                    {
                        CostingSizeRMId++;

                        CostingSizeRM _oCostingSizeRM = new CostingSizeRM();
                        _oCostingSizeRM.CostingSizeRMId = CostingSizeRMId;
                        _oCostingSizeRM.CostingID = CostingID;
                        _oCostingSizeRM.FitemId = ProductValues.FitemId;
                        _oCostingSizeRM.SizeId = _ocostingSizeRM[i].SizeId;
                        _oCostingSizeRM.RItemID = _ocostingSizeRM[i].RItemID;
                        _oCostingSizeRM.RMQty = _ocostingSizeRM[i].RMQty;

                        _oCostingSizeRM.CompGroupId = _ocostingSizeRM[i].CompGroupId;
                        _oCostingSizeRM.CompID = _ocostingSizeRM[i].CompID;
                        _oCostingSizeRM.CompQty = _ocostingSizeRM[i].CompQty;

                        _oCostingSizeRM.Remark = _ocostingSizeRM[i].Remark;
                        _oCostingSizeRM.SupplierId = _ocostingSizeRM[i].SupplierId;
                        _oCostingSizeRM.SerialNo = i + 1;

                        _oCostingSizeRM.CWAS = 0;
                        _oCostingSizeRM.CAfterWAS = 0;
                        _oCostingSizeRM.RMPrice = 0;
                        _oCostingSizeRM.RMCAmount = 0;
                        _oCostingSizeRM.BOMWAS = 0;
                        _oCostingSizeRM.BOMAfterWas = 0;
                        _oCostingSizeRM.RMBAmount = 0;
                        _oCostingSizeRM.IsComponent = 0;

                        _oCostingSizeRM.ProcessID = _ocostingSizeRM[i].ProcessID;

                        lock (_oCopyCostingSizeRM)
                        {
                            _oCopyCostingSizeRM.Add(_oCostingSizeRM);
                        }


                    }

                    _oCopyCostingMaster.CostingSizeRM = _oCopyCostingSizeRM;

                    _context.CostingMaster.Add(_oCopyCostingMaster);
                    _context.SaveChanges();

                }

                return Ok("Record Copy Successfully");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpGet]
        [Route("MultipleOrderIndentRecord")]
        public IActionResult MultipleOrderIndentRecord(long[] ordermasterid)
        {
            try
            {
                var OrderRecord = from c in _context.ViewOrderBOMSUM.Where(x => ordermasterid.Contains(x.OrderMasterID))
                                  group c by new { c.Title, c.SubCategoryName, c.RMCode, c.Full_Name, c.CostUnitSName, c.ReserveStock, c.CurrentStock, c.CategoryName, c.RItemID } into g   //, c.BuyerID, c.BuyerName
                                  orderby g.Key.RMCode
                                  select new
                                  {

                                      SubCategoryName = g.Key.SubCategoryName,
                                      RMCode = g.Key.RMCode,
                                      Full_Name = g.Key.Full_Name,
                                      CostUnitSName = g.Key.CostUnitSName,
                                      Required = g.Sum(x => x.Required),
                                      ReserveStock = g.Sum(x => x.ReserveStock),
                                      //CurrentStock = g.Sum(x => x.CurrentStock),
                                      CurrentStock = g.Key.CurrentStock,
                                      Title = g.Key.Title,
                                      CategoryName = g.Key.CategoryName,
                                      RItemID = g.Key.RItemID,
                                  };

                return Ok(OrderRecord);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("SaveTempRequisitionRMDetails")]
        public IActionResult SaveTempRequisitionRMDetails([FromBody] List<TempRequisitionRMDetails> value)
        {
            try
            {
                _UserTokenInfo = TokenHelper.GetUserTokenInfo(HttpContext);
                APIPostResponse _oaPIPostResponse = new APIPostResponse();
                if (value.Count > 0)
                {
                    string session = API.Helper.Create_Sort_Session();
                    long lastRequisitionId = 0;
                    var FirstRecord = _context.Tbl_Requisition.OrderBy(x => x.RequisitionId).FirstOrDefault();
                    var FormSettings = _context.FormNumberSettingsDetails.Where(x => x.FormName == "REQ").FirstOrDefault();

                    if (FirstRecord == null)
                    {
                        lastRequisitionId = FormSettings.StartingNumber;
                    }
                    else
                    {
                        var LastRecord = _context.Tbl_Requisition.Where(x => x.SessionYear == session).OrderBy(x => x.RequisitionId).LastOrDefault();
                        lastRequisitionId = (LastRecord == null ? 0 : LastRecord.RequisitionId) + 1;
                    }

                    String DisplayString = FormSettings.Prefix + "/" + session + "/";
                    switch (FormSettings.NoOfDigits)
                    {
                        case 3:
                            DisplayString += string.Format("{0:000}", lastRequisitionId);
                            break;
                        case 4:
                            DisplayString += string.Format("{0:0000}", lastRequisitionId);
                            break;
                        case 5:
                            DisplayString += string.Format("{0:00000}", lastRequisitionId);
                            break;
                        default:
                            break;
                    }

                    Tbl_Requisition tbl_Requisition = new Tbl_Requisition();
                    tbl_Requisition.RequisitionDate = DateTime.Now;
                    tbl_Requisition.UserId = _UserTokenInfo.UserID;
                    tbl_Requisition.WorkPlanId = value.FirstOrDefault().PlanId;
                    tbl_Requisition.RequisitionId = lastRequisitionId;
                    tbl_Requisition.RequisitionNo = DisplayString;
                    tbl_Requisition.SessionYear = session;
                    _context.Tbl_Requisition.Add(tbl_Requisition);
                    List < TempRequisitionRMDetails > tempRequisitionRMDetails = _context.TempRequisitionRMDetails.OrderBy(x => x.SNo).ToList();
                    if (tempRequisitionRMDetails != null)
                    {
                        _context.TempRequisitionRMDetails.RemoveRange(tempRequisitionRMDetails);
                    }
                    foreach (var trrmdetails in value)
                    {
                        trrmdetails.RequisitionNo = DisplayString;
                        _context.TempRequisitionRMDetails.Add(trrmdetails);
                    }
                    _context.SaveChanges();
                    _oaPIPostResponse.Status = 200;
                    _oaPIPostResponse.DocId = 1;
                    _oaPIPostResponse.DocDate = DateTime.Now;
                    _oaPIPostResponse.Message = "Record Save";
                    _oaPIPostResponse.DocType = "Requisition";
                }


                return Ok(_oaPIPostResponse);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetRequisitionList")]
        public IActionResult GetRequisitionList()
        {
            try
            {
                var _oTempRequisitionRMDetails = _context.ViewRequisitionDetails.OrderBy(x => x.SNo)
                                             .ToList();
                return Ok(_oTempRequisitionRMDetails);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetComponentListWithGroup")]
        public IActionResult GetComponentListWithGroup()
        {
            try
            {
                var list = _context.ViewComponentDetails.OrderBy(x => x.Comp_Name)
                    .Select(x => new { id = x.Comp_Id, value = x.Comp_Name + " @ " + x.CompGroupName }).ToList();
                return Ok(list);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [Route("GetProductForCopyCosting")]
        public IActionResult GetProductForCopyCosting()
        {
            try
            {
                var FitemId = _context.CostingMaster.Select(x => x.FitemID).ToList();
                object List;
                List = _context.ProductDetails
                                     .Where(x => !FitemId.Contains(x.FitemId))
                                    .OrderBy(x => x.Code)
                                    .Select(x => new { Id = x.FitemId, Value = x.Code }).ToList();
                return Ok(List);

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [Route("GetCostingList/{CostingID}")]
        public IActionResult GetCostingList(long CostingID)
        {
            try
            {
                var costingList = _context.ViewCostingList.Where(x => x.CostingID == CostingID)
                                    .OrderByDescending(x => x.CostingID).FirstOrDefault();
                return Ok(costingList);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
