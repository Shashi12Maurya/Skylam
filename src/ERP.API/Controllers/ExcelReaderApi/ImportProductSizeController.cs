using Microsoft.Extensions.Caching.Memory;
using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
namespace ERP.API
{
    [Route("api/[controller]")]
    public class ImportProductSizeController : Controller
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        public ImportProductSizeController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }
        [HttpPost]
        [Route("PostSizeExcel")]
        public IActionResult PostSizeExcel([FromBody] List<ProductSizeExcelModel> _SizeExcelModelList)
        {
            try
            {
                int row = 0;
                bool IsAllValid = true;
                int SizeId = 0;
                StringBuilder ExcelWarningMsg = new StringBuilder();
                APIPostResponse _OAPIPostResponse = new APIPostResponse();

                if (_SizeExcelModelList == null || _SizeExcelModelList.Count() <= 0)
                {
                    ExcelWarningMsg.AppendLine("No record in excel to upload. Please check file");
                    _OAPIPostResponse.Message = ExcelWarningMsg.ToString();
                    _OAPIPostResponse.Status = 400;
                    _OAPIPostResponse.DocType = "Product Size";
                    _OAPIPostResponse.DocDate = DateTime.Now.Date;
                    return BadRequest(_OAPIPostResponse);
                }

                List<ProductSizeDetails> _SizeDetailsList = new List<ProductSizeDetails>();
                SizeId = GetNexSizeId();
                if (_SizeExcelModelList == null)
                {
                    return BadRequest(_OAPIPostResponse);
                }
                foreach (var sizedetails in _SizeExcelModelList)
                {
                    row++;
                    ProductSizeDetails _oSizeDetails = new ProductSizeDetails();
                    var SizeDetailsObject = _context.ProductSizeDetails.FirstOrDefault(x => x.ProductSizeName == sizedetails.SizeName);
                    if (SizeDetailsObject != null && sizedetails.SizeName != null)
                    {
                        ExcelWarningMsg.AppendLine($"Row {row}: Size Name {sizedetails.SizeName} already exist.");
                        IsAllValid = false;
                    }

                    _oSizeDetails.ProductSizeId = SizeId;
                    _oSizeDetails.ProductSizeName = sizedetails.SizeName;
                    _oSizeDetails.ProductSizeDesc = sizedetails.SizeDesc;
                    _oSizeDetails.UserId = sizedetails.UserId;
                    _oSizeDetails.EntryDate = sizedetails.EntryDate;
                    _oSizeDetails.SessionYear = sizedetails.SessionYear;
                    _SizeDetailsList.Add(_oSizeDetails);
                    SizeId++;
                }
                if (IsAllValid)
                {
                    _context.ProductSizeDetails.AddRange(_SizeDetailsList);
                    _context.SaveChanges();
                    _OAPIPostResponse.Message = "File Uploaded successfully!!";
                    _OAPIPostResponse.Status = 200;
                    _OAPIPostResponse.DocType = "Product Size";
                    _OAPIPostResponse.DocDate = DateTime.Now.Date;
                    //_OAPIPostResponse.DocId = _oSizeDetails.SizeId;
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
        private int GetNexSizeId()
        {
            var lastSize = _context.ProductSizeDetails.OrderByDescending(x => x.ProductSizeId).FirstOrDefault();
            return (lastSize?.ProductSizeId ?? 0) + 1;
        }
    }
}
