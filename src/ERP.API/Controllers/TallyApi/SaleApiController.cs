using System.Linq;
using Microsoft.AspNetCore.Mvc;
using ERP.DataAccess;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using ERP.Domain.Entities;
using System.Collections.Generic;
using Polly;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class SaleApiController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public SaleApiController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }




        [HttpGet]
        [Route("GetInvoiceListForTally")]
        public IActionResult GetInvoiceListForTally([FromBody] TallySearch search)
        {
            try
            {
                if (search == null)
                {
                    return Ok(new { StatusCode = 400, Message = "Please select a valid date format.", Data = (object)null });
                }

                if (search.FromDate == DateTime.MinValue || search.ToDate == DateTime.MinValue)
                {
                    return Ok(new { StatusCode = 400, Message = "Please select Date.", Data = (object)null });
                }

                var rawData = _context.Tally_ViewInvoiceMaster
                    .Where(x => x.DomesticInvoiceDate >= search.FromDate &&
                                x.DomesticInvoiceDate <= search.ToDate)
                    .ToList();

                var transactions = rawData
                    .GroupBy(m => new
                    {
                        m.DomesticInvoiceNo,
                        m.DomesticInvoiceDate,
                        m.DomesticInvoiceID,
                        m.BuyerName,
                        m.BuyerCode,
                        m.BuyerAddress,
                        m.BuyerState,
                        m.GSTState,
                        m.CountryName,
                        m.BuyerUPTTNo,
                        m.Pincode,
                        m.TotalAmount,
                        m.TotalCGST,
                        m.TotalIGST,
                        m.TotalSGST,
                        m.BranchName
                    })
                    .Select(g => new TransactionModel
                    {
                        DocumentType = "Sales - " + g.Key.BranchName,
                        DocumentNo = g.Key.DomesticInvoiceNo,
                        DocumentDate = g.Key.DomesticInvoiceDate.ToString("yyyy-MM-dd"),
                        Reference_Orginal_No = "",
                        Reference_Orginal_Date = "",
                        PartyName = g.Key.BuyerName,
                        PartyCode = g.Key.BuyerCode,
                        Addressline1 = g.Key.BuyerAddress,
                        Addressline2 = "",
                        Addressline3 = "",
                        Addressline4 = "",
                        Addressline5 = "",
                        Country = g.Key.CountryName ?? "",
                        State = g.Key.BuyerState ?? "",
                        PlaceofSupply = g.Key.BuyerState ?? "",
                        PinCode = g.Key.Pincode ?? "",
                        GSTIN = g.Key.BuyerUPTTNo ?? "",
                        Narration = "",
                        InvoiceAmt = g.Key.TotalAmount,
                        InventoryDetails = _context.Tally_ViewInvoiceChild
                            .Where(x => x.DomesticInvoiceID == g.Key.DomesticInvoiceID)
                            .Select(c => new InventoryDetail
                            {
                                ItemSalesAllocation = "GST Sales",
                                ItemName = c.Name,
                                ItemCode = c.Code,
                                ItemGroup = c.ProductSubCategoryName,
                                ItemUOM = c.Unit,
                                ItemHSN = c.HSNCode,
                                GSTRate = c.TaxPer.ToString() + "%",
                                GodownName = "Store",
                                BatchName = "",
                                Qty = c.Qty,
                                Rate = c.Rate,
                                Discount = c.LineDiscountAmount,
                                Amount = c.Amount
                            }).ToList(),
                        //    AccountingDetails = new List<AccountingDetail>
                        //        {
                        //    new AccountingDetail
                        //    {
                        //        LedgerName = "GST",
                        //        LedgerGroup = "Duties & Taxes",
                        //        Amount = (g.Key.TotalIGST) + (g.Key.TotalCGST) + (g.Key.TotalSGST)
                        //    }
                        //        }
                        //})
                        //    .ToList();


                        AccountingDetails = g.Key.TotalIGST > 0 ? new List<AccountingDetail>
                                 {
                                            new AccountingDetail
                                            {
                                             LedgerName = "IGST",
                                                LedgerGroup = "Duties & Taxes",
                                                Amount = g.Key.TotalIGST
                                                }
                                     }
                                : new List<AccountingDetail>
                                  {
                                     new AccountingDetail
                                       {
                                       LedgerName = "CGST",
                                           LedgerGroup = "Duties & Taxes",
                                          Amount = g.Key.TotalCGST
                                          },
                                          new AccountingDetail
                                       {
                                            LedgerName = "SGST",
                                            LedgerGroup = "Duties & Taxes",
                                            Amount = g.Key.TotalSGST
                                         }
                                           }
                    })
                                        .ToList();
                if (transactions == null || !transactions.Any())
                {
                    return Ok(new { StatusCode = 404, Message = "No records found for the selected date range.", Data = (object)null });
                }

                var request = new TransactionRequest
                {
                    Transactions = transactions.ToList()
                };


                return Ok(new { StatusCode = 200, Message = "Invoices retrieved successfully.", Data = request });
            }
            catch (Exception ex)
            {
                return Ok(new { StatusCode = 500, Message = "Error: " + ex.Message, Data = (object)null });
            }
        }


    }
}
