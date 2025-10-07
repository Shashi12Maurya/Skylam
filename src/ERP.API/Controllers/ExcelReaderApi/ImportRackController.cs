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
    public class ImportRackController : Controller
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        public ImportRackController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }
        [HttpPost]
        [Route("PostRackExcelData")]
        public IActionResult PostRackExcelData([FromBody] List<RackExcelModel> _RackExcelModellList)
        {
            int row = 0;
            StringBuilder ExcelWarningMsg = new StringBuilder(); // make it on each place ExcelWarningMsg ok
            APIPostResponse _OAPIPostResponse = new APIPostResponse();
            bool IsAllValid = true;
            try
            {
                if (_RackExcelModellList == null || _RackExcelModellList.Count() <= 0)
                {
                    ExcelWarningMsg.Append("No record in excel to upload. Please check file");
                    _OAPIPostResponse.Message = ExcelWarningMsg.ToString();
                    _OAPIPostResponse.Status = 400;
                    _OAPIPostResponse.DocType = "Rack Master";
                    _OAPIPostResponse.DocDate = DateTime.Now.Date;
                    return BadRequest(_OAPIPostResponse);
                }
                foreach (var onerow in _RackExcelModellList)
                {
                    row++;
                    var RackDetailsObj = _context.RackMaster.FirstOrDefault(x => x.RackNo == onerow.RackNo);
                    var StoreDetailsObj = _context.StoreMasterDetails.FirstOrDefault(x => x.StoreName == onerow.StoreName);
                    if (RackDetailsObj != null)
                    {
                        ExcelWarningMsg.AppendLine($"Row {row}: Rack name {onerow.RackNo} already  exist.");
                        IsAllValid = false;
                    }
                    if (StoreDetailsObj == null)
                    {
                        ExcelWarningMsg.AppendLine($"Row {row}: Store name {onerow.StoreName} does not  exist.");
                        IsAllValid = false;
                    }
                }

                if (IsAllValid)
                {
                    List<RackMaster> _listRackMaster = new List<RackMaster>();
                    long RackId = GetNewRackId();
                    foreach (var onerow in _RackExcelModellList)
                    {
                        var StoreDetailsObj = _context.StoreMasterDetails.FirstOrDefault(x => x.StoreName == onerow.StoreName);
                        RackMaster _oRackMaster = new RackMaster
                        {
                            RackId = RackId++,
                            RackNo = onerow.RackNo,
                            EntryDate = onerow.EntryDate,
                            SessionYear = onerow.SessionYear,
                            UserId = onerow.UserId,
                            Remark = onerow.Remark,
                            StoreId = StoreDetailsObj.StoreId,
                            RackSNo = onerow.RackSNo,
                            LineNo = onerow.LineNo,
                            LineCode=onerow.LineCode,
                            LineSNo=onerow.LineSNo
                        };
                        _listRackMaster.Add(_oRackMaster);
                    }
                    _context.RackMaster.AddRange(_listRackMaster);
                    _context.SaveChanges();
                    _OAPIPostResponse.Message = $"File Uploaded successfully!!";
                    _OAPIPostResponse.Status = 200;
                }
                else
                {
                    _OAPIPostResponse.Message = ExcelWarningMsg.ToString();
                    _OAPIPostResponse.Status = 400;
                    _OAPIPostResponse.DocType = "Rack Master";
                    _OAPIPostResponse.DocDate = DateTime.Now.Date;
                    return BadRequest(_OAPIPostResponse);
                }

                return Ok(_OAPIPostResponse);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        private long GetNewRackId()
        {
            var lastRack = _context.RackMaster.OrderByDescending(x => x.RackId).FirstOrDefault();
            return (lastRack?.RackId ?? 0) + 1;
        }
    }
}
