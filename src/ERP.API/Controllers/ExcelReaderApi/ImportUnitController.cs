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
    public class ImportUnitController : Controller
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        public ImportUnitController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }
        [HttpPost]
        [Route("PostUnitExcel")]
        public IActionResult PostUnitExcel([FromBody] List<UnitExcelModel> _UnitExcelModelList)
        {
            try
            {
                int row = 0;
                bool IsAllValid = true;
                int Uid = 0;
                StringBuilder ExcelWarningMsg = new StringBuilder();
                APIPostResponse _OAPIPostResponse = new APIPostResponse();

                if (_UnitExcelModelList == null || _UnitExcelModelList.Count() <= 0)
                {
                    ExcelWarningMsg.AppendLine("No record in excel to upload. Please check file");
                    _OAPIPostResponse.Message = ExcelWarningMsg.ToString();
                    _OAPIPostResponse.Status = 400;
                    _OAPIPostResponse.DocType = "Unit";
                    _OAPIPostResponse.DocDate = DateTime.Now.Date;
                    return BadRequest(_OAPIPostResponse);
                }

                List<UnitDetails> _UnitDetailsList = new List<UnitDetails>();
                Uid = GetNewUnitId();
                if (_UnitExcelModelList == null)
                {
                    return BadRequest(_OAPIPostResponse);
                }

                foreach (var unitdetails in _UnitExcelModelList)
                {
                    row++;
                    UnitDetails _oUnitDetails = new UnitDetails();
                    var UnitDetailsObject = _context.UnitDetails.FirstOrDefault(x => x.Uname == unitdetails.Uname || x.Usname == unitdetails.Usname);
                    if (UnitDetailsObject != null && UnitDetailsObject.Uname != null)
                    {
                        ExcelWarningMsg.AppendLine($"Row {row}: Unit Name {unitdetails.Uname} already exist.");
                        IsAllValid = false;
                    }
                    if (UnitDetailsObject != null && UnitDetailsObject.Usname != null)
                    {
                        ExcelWarningMsg.AppendLine($"Row {row}: Short code {unitdetails.Usname} already exist.");
                        IsAllValid = false;
                    }
                    _oUnitDetails.Uid = Uid;
                    _oUnitDetails.Uname = unitdetails.Uname;
                    _oUnitDetails.Usname = unitdetails.Usname;
                    _oUnitDetails.UserId = unitdetails.UserId;
                    _oUnitDetails.EntryDate = unitdetails.EntryDate;
                    _oUnitDetails.SessionYear = unitdetails.SessionYear;
                    _oUnitDetails.Udesc = unitdetails.Udesc;
                    _UnitDetailsList.Add(_oUnitDetails);
                    Uid++;
                }
                if (IsAllValid)
                {
                    _context.UnitDetails.AddRange(_UnitDetailsList);
                    _context.SaveChanges();
                    _OAPIPostResponse.Message = "File Uploaded successfully!!";
                    _OAPIPostResponse.Status = 200;
                    _OAPIPostResponse.DocType = "Unit";
                    _OAPIPostResponse.DocDate = DateTime.Now.Date;
                    //_OAPIPostResponse.DocId = _oUnitDetails.Uid;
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
        private int GetNewUnitId()
        {
            var lastUnit = _context.UnitDetails.OrderByDescending(x => x.Uid).FirstOrDefault();
            return (lastUnit?.Uid ?? 0) + 1;
        }

    }
}
