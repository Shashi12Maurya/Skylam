using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class SPLHPRDPlanController : ControllerBase
    {
        DBContext _context;
        IMemoryCache _memoryCache;
        UserTokenInfo _UserTokenInfo;
        private readonly IConfiguration _configuration;
        public SPLHPRDPlanController(IMemoryCache memoryCache, DBContext context, IConfiguration configuration)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
            _configuration = configuration;
        }

     
        [Route("GetSPLHPRDPlan/{id}")]
        public IActionResult GetSPLHPRDPlan(long id)
        {
            List<ViewSPLH_PRDPlanDetailsList> result = new List<ViewSPLH_PRDPlanDetailsList>();
            try
            {
                result = _context.ViewSPLH_PRDPlanDetailsList.Where(x => x.PRDPlanMasterID == id).ToList();
            }
            catch (Exception ex)
            {
                //return Ok(ex.InnerException);
            }
            return Ok(result);
        }
        [HttpPost]
        [Route("GetNewPlanNo")]
        public IActionResult GetNewPlanNo([FromBody] SPLH_PRDPlanMaster _oSPLH_PRDPlanMaster)
        {
            SPLH_PRDPlanMaster _SPLH_PRDPlanMaster = new SPLH_PRDPlanMaster();
            _SPLH_PRDPlanMaster = NewPlanNo(_oSPLH_PRDPlanMaster);
            return Ok(_SPLH_PRDPlanMaster);
        }

        public SPLH_PRDPlanMaster NewPlanNo(SPLH_PRDPlanMaster _oSPLH_PRDPlanMaster)
        {
            SPLH_PRDPlanMaster _lastSPLH_PRDPlanMaster = new SPLH_PRDPlanMaster();
            SPLH_PRDPlanMaster _ReturnSPLH_PRDPlanMaster = new SPLH_PRDPlanMaster();
            try
            {
                string session = API.Helper.Create_Sort_Session_FromDate(Convert.ToDateTime(_oSPLH_PRDPlanMaster.PlanDate));
                //_lastSaleOrderMaster = _context.SaleOrderMaster.Where(x => x.SessionYear == session).OrderBy(x => x.OrderDate).LastOrDefault();
                //DateTime LastDateOfOrder_AgainstSession = (_lastSaleOrderMaster == null ? DateTime.Now.Date : _lastSaleOrderMaster.OrderDate);

                int SerialNo = 0;
                SPLH_PRDPlanMaster lastOrderSerial = _context.SPLH_PRDPlanMaster.Where(x => x.SessionYear == session).OrderBy(x => x.SNo).LastOrDefault();
                SerialNo = (lastOrderSerial == null ? 0 : lastOrderSerial.SNo) + 1;

                String PlanNo = "SPLH/" + session + "/";

                switch (3)
                {
                    case 3:
                        PlanNo += string.Format("{0:000}", SerialNo);
                        break;
                    default:
                }
                _ReturnSPLH_PRDPlanMaster.PlanNo = PlanNo;
                _ReturnSPLH_PRDPlanMaster.SNo = SerialNo;
                _ReturnSPLH_PRDPlanMaster.SessionYear = session;
            }
            catch (Exception ex)
            {

            }
            return _ReturnSPLH_PRDPlanMaster;
        }
        [HttpPost]
        public IActionResult Post([FromBody] SPLH_PRDPlanMaster value)
        {
            try
            {
                SPLH_PRDPlanMaster _OSPLH_PRDPlanMaster = NewPlanNo(value);
                value.SNo = _OSPLH_PRDPlanMaster.SNo;
                value.SessionYear = _OSPLH_PRDPlanMaster.SessionYear;
                value.PlanNo = _OSPLH_PRDPlanMaster.PlanNo;
                value.ApprovedBy = value.UserID;
                value.ApproveStatus = 0;
                value.ApproveDate = DateTime.Now;
                _context.SPLH_PRDPlanMaster.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
                //return Ok(new { StatusCode = "200", message = "Record Save", orderid = value.ScrapProcessMasterID });
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("NewPlanMasterID")]
        public IActionResult NewPlanMasterID()
        {
            try
            {
                long orderid = 0;
                var lastOrder = _context.SPLH_PRDPlanMaster.OrderBy(x => x.PRDPlanMasterID).LastOrDefault();
                orderid = (lastOrder == null ? 0 : lastOrder.PRDPlanMasterID) + 1;
                return Ok(orderid);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("NewPlanChildID")]
        public IActionResult NewPlanChildID()
        {
            try
            {
                long OrderChildID = 0;
                var lastOrderChild = _context.SPLH_PRDPlanChild.OrderBy(x => x.PRDPlanChildID).LastOrDefault();
                OrderChildID = (lastOrderChild == null ? 0 : lastOrderChild.PRDPlanChildID) + 1;
                return Ok(OrderChildID);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("SPLHPRDPlanList")]
        public IActionResult SPLHPRDPlanList([FromBody] ScrapProcessSearch _search)
        {
            try
            {
                IQueryable<ViewSPLH_PRDPlanDetailsList> query = _context.ViewSPLH_PRDPlanDetailsList;

                if (_search.PressMasterId > 0)
                    query = query.Where(x => x.PressMasterId == _search.PressMasterId);
                if (_search.FItemId > 0)
                    query = query.Where(x => x.FItemId == _search.FItemId);
                if (!string.IsNullOrEmpty(_search.PlanNo))
                    query = query.Where(x => x.PlanNo.Contains(_search.PlanNo));
                if (_search.ChkPlanDateFromInt == 1 && _search.ChkPlanDateToInt == 1)
                    query = query.Where(x => x.PlanDate >= (_search.PlandateFrom) && x.PlanDate <= _search.PlanDateTo);
                if (_search.ChkPlanDateFromInt == 1 && _search.ChkPlanDateToInt == 0)
                    query = query.Where(x => x.PlanDate == (_search.PlandateFrom));

                query = query.OrderByDescending(x => x.PRDPlanMasterID);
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

        [HttpDelete]
        [Route("Delete/{id}")]
        public IActionResult Delete(long id)
        {
            try
            {
                var existingMaster = _context.SPLH_PRDPlanMaster.Where(x => x.PRDPlanMasterID == id).Include(x => x.SPLH_PRDPlanChild).FirstOrDefault();
                if (existingMaster != null)
                {
                    _context.SPLH_PRDPlanMaster.RemoveRange(existingMaster);
                    _context.SaveChanges();
                    return Ok("Record Deleted");
                }
                else
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPut]
        public IActionResult Put([FromBody] SPLH_PRDPlanMaster value)
        {
            try
            {
                var existingJobcard = _context.SPLH_PRDPlanMaster
                        .Where(x => x.PRDPlanMasterID == value.PRDPlanMasterID)
                        .Include(x => x.SPLH_PRDPlanChild)
                        .SingleOrDefault();

                if (existingJobcard != null)
                {
                    // Update parent
                    _context.Entry(existingJobcard).CurrentValues.SetValues(value);

                    // Delete children
                    foreach (var ExistingJobWorkChild in existingJobcard.SPLH_PRDPlanChild.ToList())
                    {

                        _context.SPLH_PRDPlanChild.Remove(ExistingJobWorkChild);
                    }
                    SPLH_PRDPlanChild newChild;
                    // Update and Insert children
                    foreach (var childjobcard in value.SPLH_PRDPlanChild)
                    {
                        // Insert child 1
                        newChild = new SPLH_PRDPlanChild();
                        newChild.PRDPlanChildID = childjobcard.PRDPlanChildID;
                        newChild.RItem_ID = childjobcard.RItem_ID;
                        newChild.FItemId = childjobcard.FItemId;
                        newChild.NoofQR = childjobcard.NoofQR;
                        newChild.PRDPlanMasterID = childjobcard.PRDPlanMasterID;
                        newChild.NoofRole = childjobcard.NoofRole;
                        newChild.SNo = childjobcard.SNo;
                        existingJobcard.SPLH_PRDPlanChild.Add(newChild);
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
        [Route("GetSPLHPRDPlanPrint/{id}")]
        public IQueryable<ViewSPLH_PRDPlanDetailsList> GetSPLHPRDPlanPrint(long id)
        {
            return _context.ViewSPLH_PRDPlanDetailsList.Where(x => x.PRDPlanMasterID == id).AsQueryable();
        }

        private long GenerateBatchSNo(string prefix)
        {
            var lastBatch = _context.ProductOpStockDetails.Where(x => x.BatchPrefix == prefix).OrderBy(X => X.BatchSNo).LastOrDefault();
            long BatchSNo = (lastBatch == null ? 0 : lastBatch.BatchSNo) + 1;
            return BatchSNo;
        }

        private long GetNewProductOPStockId()
        {
            var lastOPStock = _context.ProductOpStockDetails.OrderByDescending(x => x.ProductOpStockId).FirstOrDefault();
            return (lastOPStock?.ProductOpStockId ?? 0) + 1;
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

        [HttpGet]
        [Route("UpdatePrdStatus/{prdPlanId}/{userid}")]
        public IActionResult UpdatePrdStatus(long prdPlanId, int userid)
        {
            try
            {
                var factoryId = _configuration.GetValue<string>("AppSettings:FactoryId");
                var prdplan = _context.SPLH_PRDPlanMaster.FirstOrDefault(x => x.PRDPlanMasterID == prdPlanId);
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

               // List<ProductionPlanChild> _lstProductionPlanChild = _context.ProductionPlanChild.Where(x => x.ProductionPlanId == productionid).ToList();
                List<ViewSPLH_PRDPlanDetailsList> _lstViewSPLH_PRDPlanDetailsList = _context.ViewSPLH_PRDPlanDetailsList.Where(x => x.PRDPlanMasterID == prdPlanId).OrderBy(x => x.SNo).ToList();
                List<ProductOpStockDetails> _lstProductOpStockDetails = new List<ProductOpStockDetails>();
                int SNo = 1;
                if (_lstViewSPLH_PRDPlanDetailsList.Count > 0)
                {
                    foreach (var prdplandetails in _lstViewSPLH_PRDPlanDetailsList)
                    {
                        var qrprefix = _context.ViewProductForList.Where(x => x.FitemId == prdplandetails.FItemId).FirstOrDefault().QRPrefix;
                        int qty = prdplandetails.NoofQR;
                        for (int i = 0; i < qty; i++)
                        {
                            string qrCode;
                            do
                            {
                                qrCode = factoryId.ToString() + qrprefix + GenerateUniqueQRCode() + batchNo;
                            }
                            while (generatedQRCodes.Contains(qrCode));

                            generatedQRCodes.Add(qrCode);

                            ProductOpStockDetails _oProductOpStockDetails = new ProductOpStockDetails
                            {
                                ProductOpStockId = productOpStockId++,
                                ProductId = prdplandetails.FItemId,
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
                                LoadId = prdplandetails.PlanNo.ToString(),
                                Delite = 0,//Convert.ToInt32(prdplandetails.DayLiteId),
                                SNo = SNo++,
                                Reason = "NA",
                                QRDispatchStatus = 0,
                                VerifiedBy = 0,
                                VerifiedDate = DateTime.Now,
                                ErrorCodeId = 0,
                                BatchSNo = BatchSNo,
                                BatchPrefix = prefix,
                                PRDId = prdPlanId,//prdplandetails.PRDId,
                                SourceOfQR = 3,
                                OrderMasterId = 0,// prdplandetails.OrderId,
                                ProductionPlanChildId = prdplandetails.PRDPlanChildID
                            };

                            _lstProductOpStockDetails.Add(_oProductOpStockDetails);
                        }
                    }
                    _context.ProductOpStockDetails.AddRange(_lstProductOpStockDetails);
                }

                prdplan.ApproveStatus = 1;
                prdplan.ApprovedBy = userid;
                prdplan.ApproveDate = DateTime.Now;
                _context.SPLH_PRDPlanMaster.Update(prdplan);
                _context.SaveChanges();

                return Ok("Production Plan Verified Successfully!");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }
    }
}