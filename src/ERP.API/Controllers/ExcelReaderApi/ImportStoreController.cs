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
    public class ImportStoreController : Controller
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        public ImportStoreController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }
        [HttpPost]
        [Route("PostStoreExcelData")]
        public IActionResult PostUploadStoreExcel([FromBody] List<StoreExcelModel> _StoreExcelModelList)
        {
            int row = 0;
            StringBuilder ExcelWarningMsg = new StringBuilder(); // make it on each place ExcelWarningMsg ok
            APIPostResponse _OAPIPostResponse = new APIPostResponse();
            bool IsAllValid = true;
            try
            {
                if (_StoreExcelModelList == null || _StoreExcelModelList.Count() <= 0)
                {
                    ExcelWarningMsg.Append("No record in excel to upload. Please check file");
                    _OAPIPostResponse.Message = ExcelWarningMsg.ToString();
                    _OAPIPostResponse.Status = 400;
                    _OAPIPostResponse.DocType = "Store";
                    _OAPIPostResponse.DocDate = DateTime.Now.Date;
                    return BadRequest(_OAPIPostResponse);
                }
                foreach (var onerow in _StoreExcelModelList)
                {
                    row++;
                    var StoreDetailsObj = _context.StoreMasterDetails.FirstOrDefault(x => x.StoreName == onerow.StoreName);
                    if (StoreDetailsObj != null)
                    {
                        ExcelWarningMsg.AppendLine($"Row {row}: Store name {onerow.StoreName} already exist.");
                        IsAllValid = false;
                    }
                }

                if (IsAllValid)
                {
                    List<StoreMasterDetails> _liststoreMasterDetails = new List<StoreMasterDetails>();
                    int StoreId = GetNewStoreId();
                    foreach (var onerow in _StoreExcelModelList)
                    {
                        StoreMasterDetails _oStoreMasterDetails = new StoreMasterDetails
                        {
                            StoreId = StoreId++,
                            StoreName = onerow.StoreName,
                            EntryDate = onerow.EntryDate,
                            SessionYear = onerow.SessionYear,
                            UserId = onerow.UserId,
                            BranchId = onerow.BranchId
                        };
                        _liststoreMasterDetails.Add(_oStoreMasterDetails);
                    }
                    _context.StoreMasterDetails.AddRange(_liststoreMasterDetails);
                    _context.SaveChanges();
                    _OAPIPostResponse.Message = $"File Uploaded successfully!!";
                    _OAPIPostResponse.Status = 200;
                }
                else
                {
                    _OAPIPostResponse.Message = ExcelWarningMsg.ToString();
                    _OAPIPostResponse.Status = 400;
                    _OAPIPostResponse.DocType = "Store Master";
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

        private int GetNewStoreId()
        {
            var lastStore = _context.StoreMasterDetails.OrderByDescending(x => x.StoreId).FirstOrDefault();
            return (lastStore?.StoreId ?? 0) + 1;
        }
    }
}
