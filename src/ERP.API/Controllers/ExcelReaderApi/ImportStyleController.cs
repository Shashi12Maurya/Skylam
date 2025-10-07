using System;
using System.Linq;
using System.Text;
using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace ERP.API
{
    [Route("api/[controller]")]
    public class ImportStyleController : Controller
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        public ImportStyleController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }
        [HttpPost]
        [Route("PostStyleExcel")]
        public IActionResult PostStyleExcel([FromBody] List<StyleExcelModel> _StyleExcelModelList)
        {
            try
            {
                int row = 0;
                bool IsAllValid = true;
                int StyleId = 0;
                StringBuilder ExcelWarningMsg = new StringBuilder();
                APIPostResponse _OAPIPostResponse = new APIPostResponse();

                if (_StyleExcelModelList == null || _StyleExcelModelList.Count() <= 0)
                {
                    ExcelWarningMsg.AppendLine("No record in excel to upload. Please check file");
                    _OAPIPostResponse.Message = ExcelWarningMsg.ToString();
                    _OAPIPostResponse.Status = 400;
                    _OAPIPostResponse.DocType = "Style";
                    _OAPIPostResponse.DocDate = DateTime.Now.Date;
                    return BadRequest(_OAPIPostResponse);
                }

                List<StyleDetails> _StyleDetailsList = new List<StyleDetails>();
                StyleId = GetNewStyleId();
                if (_StyleExcelModelList == null)
                {
                    return BadRequest(_OAPIPostResponse);
                }

                foreach (var styledetails in _StyleExcelModelList)
                {
                    row++;
                    StyleDetails _oStyleDetails = new StyleDetails();
                    var StyleDetailsObject = _context.StyleDetails.FirstOrDefault(x => x.StyleName == styledetails.StyleName);
                    
                    if (StyleDetailsObject != null && StyleDetailsObject.StyleName != null)
                    {
                        ExcelWarningMsg.AppendLine($"Row {row}: Style  {styledetails.StyleName} already exist.");
                        IsAllValid = false;
                    }
                    else
                    {
                        _oStyleDetails.StyleName = styledetails.StyleName;
                    }
                    _oStyleDetails.StyleID = StyleId;
                    _oStyleDetails.Description = styledetails.Description;
                    _oStyleDetails.UserID = styledetails.UserID;
                    _oStyleDetails.EntryDate = styledetails.EntryDate;
                    _oStyleDetails.SessionYear = styledetails.SessionYear;

                    _StyleDetailsList.Add(_oStyleDetails);
                    StyleId++;
                }
                if (IsAllValid)
                {
                    _context.StyleDetails.AddRange(_StyleDetailsList);
                    _context.SaveChanges();
                    _OAPIPostResponse.Message = "File Import successfully!!";
                    _OAPIPostResponse.Status = 200;
                    _OAPIPostResponse.DocType = "Style";
                    _OAPIPostResponse.DocDate = DateTime.Now.Date;
                    return Ok(_OAPIPostResponse);
                }
                else
                {
                    _OAPIPostResponse.Message = ExcelWarningMsg.ToString();
                    _OAPIPostResponse.Status = 400;
                    return BadRequest(_OAPIPostResponse);
                }

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        private int GetNewStyleId()
        {
            var lastStyle = _context.StyleDetails.OrderByDescending(x => x.StyleID).FirstOrDefault();
            return (lastStyle?.StyleID ?? 0) + 1;
        }

    }
}
