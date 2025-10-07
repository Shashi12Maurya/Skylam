using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.API.Controllers.Product
{
    [Route("api/[controller]")]
    public class DispatchForDepoController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public DispatchForDepoController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpGet]
        [Route("GetDispatchListForDepo/{depoid}/{factoryid}")]
        public async Task<IActionResult> GetDispatchListForDepoAsync(int depoid, int factoryid)
        {
            // Validate input parameters
            if (depoid <= 0 || factoryid <= 0)
            {
                return BadRequest("Invalid 'depoid' or 'factoryid' parameters.");
            }
            try
            {
                // Fetch the list of dispatches for the buyer with ID 400
                // and having a DispatchCompleteStatus of 2 (assumed to indicate pending or specific status).
                // The results are ordered by DispatchMasterId and include only the DispatchMasterId and DispatchNo fields.
                DateTime dateAfter = new DateTime(2025, 6, 1);
                var dispatchList = await _context.DispatchMaster
                    .Where(x => x.BuyerId == depoid && x.DispatchCompleteStatus == 2 && x.DispatchCompleteDate.Date > dateAfter)
                    .OrderBy(c => c.DispatchMasterId)
                    .Select(x => new { Id = x.DispatchMasterId, Value = x.DispatchNo })
                    .ToListAsync();

                // Check if any dispatches were found
                if (dispatchList == null || !dispatchList.Any())
                {
                    return NotFound("No dispatches found matching the criteria.");
                }

                // Return the filtered and sorted list as an HTTP 200 OK response
                return Ok(dispatchList);
            }
            catch (Exception ex)
            {
                // Log the exception details (implementation of logging is assumed)
                //_logger.LogError(ex, "An error occurred while fetching dispatch list.");

                // Return a generic error message to the client
                return StatusCode(500, "An internal server error occurred.");
            }
        }


        // GET api/values
        [HttpGet]
        [Route("GetDispatchForPrint/{id}")]
        public IActionResult GetDispatchForPrint(long id)
        {
            try
            {
                return Ok((_context.ViewDispatchProductListForPrint.Where(x => x.DispatchMasterId == id)).OrderBy(x => x.FinishDisplayLevel).ThenBy(x => x.NumericItemCode).ToList());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }


        [HttpGet]
        [Route("DispatchedProductList/{dispatchmasterid}")]
        public IActionResult DispatchedProductList(long dispatchmasterid)
        {
            try
            {
                return Ok((_context.ViewDispatchProductListForScanForm.Where(x => x.DispatchMasterId == dispatchmasterid)).ToList());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        //Product With QR
        [HttpGet]
        [Route("DispatchProductWithQR/{dispatchmasterid}")]
        public IActionResult DispatchProductWithQR(long dispatchmasterid)
        {
            try
            {
                return Ok((_context.ViewDispatchProductWithQR.Where(x => x.DispatchMasterId == dispatchmasterid)).ToList());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpDelete]
        [Route("DeleteDispatchedProduct/{dispatchmasterid}/{fitemid}/{quantity}/{userId}")]
        public IActionResult DeleteDispatchedProduct(long dispatchmasterid, long fitemid, int quantity,int userId, string gradecode)
        {
            try
            {
                var TotalQty = 0;
                var existingdispatchedproduct = _context.DispatchChild.Where(x => x.DispatchMasterId == dispatchmasterid && x.ProductId == fitemid && x.GradeCode == gradecode).ToList();
                if (existingdispatchedproduct != null)
                {
                    foreach (var onerecoed in existingdispatchedproduct)
                    {
                        if (onerecoed.QRCode != "-")
                        {
                            var ExistingOpStock = _context.ProductOpStockDetails.Where(x => x.QRCode == onerecoed.QRCode).OrderBy(x => x.ProductOpStockId).FirstOrDefault();
                            // Capture old status
                            int oldStatus = ExistingOpStock.QRDispatchStatus;
                            ExistingOpStock.QRDispatchStatus = 0;
                            _context.ProductOpStockDetails.Update(ExistingOpStock);

                            // Log the change
                            var log = new QRDispatchStatusLog
                            {
                                SourceFrom = "DeleteDispatchedProduct", // e.g., "FactoryStockUpdate"
                                QRCode = ExistingOpStock.QRCode,
                                OldQRDispatchStatus = oldStatus,
                                NewQRDispatchStatus = 0,
                                UserId = userId, // Set this from context or session
                                EntryDateTime = DateTime.Now
                            };

                            _context.QRDispatchStatusLog.Add(log);

                            _context.SaveChanges();
                        }
                    }
                    _context.DispatchChild.RemoveRange(existingdispatchedproduct);
                    _context.SaveChanges();

                    var existingrecord = _context.DispatchMaster.FirstOrDefault(x => x.DispatchMasterId == dispatchmasterid);
                    TotalQty = existingrecord.TotalQty;
                    existingrecord.TotalQty = (TotalQty - quantity);
                    _context.DispatchMaster.Update(existingrecord);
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
        [Route("GetProductList")]
        public IActionResult GetProductList()
        {
            try
            {
                object productcode = _context.ProductDetails.Where(x => x.BelongTo == 2)
                    .OrderBy(c => c.Code)
                    .Select(x => new { Id = x.FitemId, Value = x.Code }).ToList();
                return Ok(productcode);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("DispatchedProductListWithQR/{dispatchmasterid}")]
        public IActionResult DispatchedProductListWithQR(long dispatchmasterid)
        {
            try
            {
                return Ok((_context.ViewDispatchForReceiveOrder.Where(x => x.DispatchMasterId == dispatchmasterid && x.CancelStatus == 0)).OrderBy(x => x.FinishDisplayLevel).ThenBy(x => x.NumericItemCode).ToList());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
