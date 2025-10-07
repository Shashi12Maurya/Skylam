using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ERP.API
{
    [Route("api/[controller]")]
    public class ImportColorController : Controller
    {

        IMemoryCache _memoryCache;
        DBContext _context;
        public ImportColorController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }
        [HttpPost]
        [Route("PostColorExcel")]
        public IActionResult PostColorExcel([FromBody] List<ColorExcelModel> _ColorExcelModelList)
        {
            try
            {
                int row = 0;
                bool IsAllValid = true;
                int ClId = 0;
                StringBuilder ExcelWarningMsg = new StringBuilder();
                APIPostResponse _OAPIPostResponse = new APIPostResponse();
                if (_ColorExcelModelList == null || _ColorExcelModelList.Count() <= 0)
                {
                    ExcelWarningMsg.AppendLine("No record in excel to upload. Please check file");
                    _OAPIPostResponse.Message = ExcelWarningMsg.ToString();
                    _OAPIPostResponse.Status = 400;
                    _OAPIPostResponse.DocType = "Color";
                    _OAPIPostResponse.DocDate = DateTime.Now.Date;
                    return BadRequest(_OAPIPostResponse);
                }

                List<ColorDetails> _ColorDetailsList = new List<ColorDetails>();
                ClId = GetNewColorId();
                if (_ColorDetailsList == null)
                {
                    return BadRequest(_OAPIPostResponse);
                }

                foreach (var colordetails in _ColorExcelModelList)
                {
                    row++;
                    ColorDetails _oColorDetails = new ColorDetails();
                    var colordetailsObject = _context.ColorDetails.FirstOrDefault(x => x.Clname == colordetails.Clname);
                    if (colordetailsObject != null && colordetailsObject.Clname != null)
                    {
                        ExcelWarningMsg.AppendLine($"Row {row}: Color Name {colordetails.Clname} already exist.");
                        IsAllValid = false;
                    }

                    _oColorDetails.Clid = ClId;
                    _oColorDetails.Clname = colordetails.Clname;
                    _oColorDetails.Description = colordetails.Description;
                    _oColorDetails.UserId = colordetails.UserId;
                    _oColorDetails.EntryDate = colordetails.EntryDate;
                    _oColorDetails.SessionYear = colordetails.SessionYear;



                    _ColorDetailsList.Add(_oColorDetails);
                    ClId++;
                }
                if (IsAllValid)
                {
                    _context.ColorDetails.AddRange(_ColorDetailsList);
                    _context.SaveChanges();
                    _OAPIPostResponse.Message = "File Uploaded successfully!!";
                    _OAPIPostResponse.Status = 200;
                    _OAPIPostResponse.DocType = "Color";
                    _OAPIPostResponse.DocDate = DateTime.Now.Date;
                    //_OAPIPostResponse.DocId = _oColorDetails.Clid;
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
        private int GetNewColorId()
        {
            var lastColor = _context.ColorDetails.OrderByDescending(x => x.Clid).FirstOrDefault();
            return (lastColor?.Clid ?? 0) + 1;
        }
    }
}
