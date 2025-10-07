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
    public class ImportRMSizeController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public ImportRMSizeController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpPost]
        [Route("PostSizeExcel")]
        public IActionResult PostSizeExcel([FromBody] List<SizeExcelModel> _lstSizeExcelModel)
        {
            try
            {
                APIPostResponse aPIPostResponse = new APIPostResponse();
                StringBuilder ExcelWarningMsg = new StringBuilder();

                if (_lstSizeExcelModel == null || _lstSizeExcelModel.Count() <= 0)
                {
                    ExcelWarningMsg.AppendLine("No record in excel to upload. Please check file");
                    aPIPostResponse.Message = ExcelWarningMsg.ToString();
                    aPIPostResponse.Status = 400;
                    aPIPostResponse.DocType = "RM Size";
                    aPIPostResponse.DocDate = DateTime.Now.Date;
                    return BadRequest(aPIPostResponse);
                }

                int SizeId = 0;
                var lastSize = _context.SizeDetails.OrderBy(x => x.SizeId).LastOrDefault();
                SizeId = (lastSize == null ? 0 : lastSize.SizeId) + 1;

                bool IsAllValid = true;
                int row = 0;
                SizeDetails _oSizeDetails = new SizeDetails();
                List<SizeDetails> _lstSizeDetails = new List<SizeDetails>();
                if (_lstSizeExcelModel != null)
                {
                    foreach (var size in _lstSizeExcelModel)
                    {
                        row++;
                        _oSizeDetails = new SizeDetails();
                        _oSizeDetails.SizeId = SizeId;
                        var existingSize= _context.SizeDetails.Where(x => x.SizeName == size.SizeName).FirstOrDefault<SizeDetails>();
                        if (existingSize == null)
                        {
                            _oSizeDetails.SizeName = size.SizeName;
                        }
                        else
                        {
                            ExcelWarningMsg.AppendLine($"Row {row} Size {size.SizeName} already exist.");
                            IsAllValid = false;
                        }

                        _oSizeDetails.SizeDesc = size.SizeDesc;

                        _oSizeDetails.SessionYear = size.SessionYear;
                        _oSizeDetails.EntryDate = size.EntryDate;
                        _oSizeDetails.UserId = size.UserId;
                        _lstSizeDetails.Add(_oSizeDetails);
                        SizeId++;
                    }
                    if (IsAllValid)
                    {
                        _context.SizeDetails.AddRange(_lstSizeDetails);
                        _context.SaveChanges();
                        aPIPostResponse.DocType = "Size";
                        aPIPostResponse.DocId = _oSizeDetails.SizeId;
                        aPIPostResponse.Status = 200;
                        aPIPostResponse.DocDate = _oSizeDetails.EntryDate;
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
