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
    public class ImportHSNController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public ImportHSNController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpPost]
        [Route("PostHSNExcel")]
        public IActionResult PostHSNExcel([FromBody] List<HSNExcelModel> _lstHSNExcelModel)
        {
            try
            {
                APIPostResponse aPIPostResponse = new APIPostResponse();
                int HSNId = 0;
                var lastHSN = _context.HSNDetails.OrderBy(x => x.HSNId).LastOrDefault();
                HSNId = (lastHSN == null ? 0 : lastHSN.HSNId) + 1;

                StringBuilder ExcelWarningMsg = new StringBuilder();
                if (_lstHSNExcelModel == null || _lstHSNExcelModel.Count() <= 0)
                {
                    ExcelWarningMsg.AppendLine("No record in excel to upload. Please check file");
                    aPIPostResponse.Message = ExcelWarningMsg.ToString();
                    aPIPostResponse.Status = 400;
                    aPIPostResponse.DocType = "HSN";
                    aPIPostResponse.DocDate = DateTime.Now.Date;
                    return BadRequest(aPIPostResponse);
                }

                bool IsAllValid = true;
                int row = 0;
                HSNDetails _oHSNDetails = new HSNDetails();
                List<HSNDetails> _lstHSNDetails = new List<HSNDetails>();
                if (_lstHSNExcelModel != null)
                {
                    foreach (var hsn in _lstHSNExcelModel)
                    {
                        row++;
                        _oHSNDetails = new HSNDetails();
                        _oHSNDetails.HSNId = HSNId;
                        var existingHSN = _context.HSNDetails.Where(x => x.HSNCode == hsn.HSNCode).FirstOrDefault<HSNDetails>();
                        var tax = _context.TaxDetails.Where(x => x.TaxName == hsn.TaxName).FirstOrDefault<TaxDetails>();
                        if (existingHSN == null)
                        {
                            _oHSNDetails.HSNCode = hsn.HSNCode;
                        }
                        else
                        {
                            ExcelWarningMsg.AppendLine($"Row {row} HSN Code {hsn.HSNCode} already exist.");
                            IsAllValid = false;
                        }
                        if (tax != null)
                        {
                            _oHSNDetails.TaxId =tax.TaxId;
                        }
                        else
                        {
                            ExcelWarningMsg.AppendLine($"Row {row} Tax {hsn.TaxName} not exist.");
                            IsAllValid = false;
                        }
                        _oHSNDetails.Remark = hsn.Remark;
                        _lstHSNDetails.Add(_oHSNDetails);
                        HSNId++;
                    }
                    if (IsAllValid)
                    {
                        _context.HSNDetails.AddRange(_lstHSNDetails);
                        _context.SaveChanges();
                        aPIPostResponse.DocType = "HSN";
                        aPIPostResponse.DocId = _oHSNDetails.HSNId;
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
