using System.Linq;
using Microsoft.AspNetCore.Mvc;
using ERP.DataAccess;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json.Linq;

namespace ERP.API
{
    //[Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ImportTaxController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public ImportTaxController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpPost]
        [Route("PostTaxExcel")]
        public IActionResult PostTaxExcel([FromBody] List<TaxExcelModel> _lstTaxExcelModel)
        {
            try
            {
                APIPostResponse aPIPostResponse = new APIPostResponse();
                StringBuilder ExcelWarningMsg = new StringBuilder();
                if (_lstTaxExcelModel == null || _lstTaxExcelModel.Count() <= 0)
                {
                    ExcelWarningMsg.AppendLine("No record in excel to upload. Please check file");
                    aPIPostResponse.Message = ExcelWarningMsg.ToString();
                    aPIPostResponse.Status = 400;
                    aPIPostResponse.DocType = "Tax";
                    aPIPostResponse.DocDate = DateTime.Now.Date;
                    return BadRequest(aPIPostResponse);
                }

                int TaxId = 0;
                var lastTax = _context.TaxDetails.OrderBy(x => x.TaxId).LastOrDefault();
                TaxId = (lastTax == null ? 0 : lastTax.TaxId) + 1;


                bool IsAllValid = true;
                int row = 0;
                TaxDetails _oTaxDetails = new TaxDetails();
                List<TaxDetails> _lstTaxDetails = new List<TaxDetails>();
                if (_lstTaxExcelModel != null)
                {
                    foreach (var tax in _lstTaxExcelModel)
                    {
                        row++;
                        _oTaxDetails = new TaxDetails();
                        _oTaxDetails.TaxId =TaxId;
                        var existingTax = _context.TaxDetails.Where(x => x.TaxName == tax.TaxName).FirstOrDefault<TaxDetails>();
                        if (existingTax == null)
                        {
                            _oTaxDetails.TaxName = tax.TaxName;
                        }
                        else
                        {
                            ExcelWarningMsg.AppendLine($"Row {row} Tax {tax.TaxName} already exist.");
                            IsAllValid = false;
                        }

                        _oTaxDetails.TaxPer = tax.TaxPer;
                        _oTaxDetails.TaxFullName = tax.TaxFullName;
                        _oTaxDetails.EntryDate = tax.EntryDate;
                        _oTaxDetails.SessionYear = tax.SessionYear;
                        _oTaxDetails.UserId = tax.UserId;
                        _lstTaxDetails.Add(_oTaxDetails);
                        TaxId++;
                    }
                    if (IsAllValid)
                    {
                        _context.TaxDetails.AddRange(_lstTaxDetails);
                        _context.SaveChanges();
                        aPIPostResponse.DocType = "Tax";
                        aPIPostResponse.DocId = _oTaxDetails.TaxId;
                        aPIPostResponse.Status = 200;
                        aPIPostResponse.DocDate = DateTime.Now.Date;
                        aPIPostResponse.Message = "File Import Successfully";
                        return Ok(aPIPostResponse);
                    }
                    else
                    {
                        aPIPostResponse.Status = 400;
                        aPIPostResponse.Message = ExcelWarningMsg.ToString();
                        return BadRequest(aPIPostResponse);
                    }
                }
                return BadRequest(aPIPostResponse);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }

    }
}
