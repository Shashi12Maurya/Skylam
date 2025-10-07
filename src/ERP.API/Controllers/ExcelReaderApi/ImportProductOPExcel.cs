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
    public class ImportProductOPExcelController : Controller
    {

        IMemoryCache _memoryCache;
        DBContext _context;
        public ImportProductOPExcelController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }
        [HttpPost]
        [Route("PostUploadProductOPExcel")]
        public IActionResult PostUploadProductOPExcel([FromBody] List<ProductOPExcelModel> _ProductOPExcelModel)
        {
            try
            {
                int row = 0;
                bool IsAllValid = true;
                long ProductOPExcelId = 0;
                StringBuilder ExcelWarningMsg = new StringBuilder();
                APIPostResponse _OAPIPostResponse = new APIPostResponse();
                if (_ProductOPExcelModel == null || _ProductOPExcelModel.Count() <= 0)
                {
                    ExcelWarningMsg.AppendLine("No record in excel to upload. Please check file");
                    _OAPIPostResponse.Message = ExcelWarningMsg.ToString();
                    _OAPIPostResponse.Status = 400;
                    _OAPIPostResponse.DocType = "ProductOPExcel";
                    _OAPIPostResponse.DocDate = DateTime.Now.Date;
                    return BadRequest(_OAPIPostResponse);
                }

                List<ProductOPExcel> _ProductOPExcel = new List<ProductOPExcel>();
                ProductOPExcelId = GetNewProductOPExcelId();
                if (_ProductOPExcel == null)
                {
                    return BadRequest(_OAPIPostResponse);
                }

                foreach (var _oProductOPExcel in _ProductOPExcelModel)
                {
                    row++;
                    ProductOPExcel _ochildProductOPExcel = new ProductOPExcel();
                    _ochildProductOPExcel.ProductOPExcelId = ProductOPExcelId;
                    _ochildProductOPExcel.ProductCode = _oProductOPExcel.ProductCode;
                    _ochildProductOPExcel.Barcode = _oProductOPExcel.Barcode;

                    _ProductOPExcel.Add(_ochildProductOPExcel);
                    ProductOPExcelId++;
                }
                if (IsAllValid)
                {
                    _context.ProductOPExcel.AddRange(_ProductOPExcel);
                    _context.SaveChanges();
                    _OAPIPostResponse.Message = "File Uploaded successfully!!";
                    _OAPIPostResponse.Status = 200;
                    _OAPIPostResponse.DocType = "ProductOPExcel";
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
        private long GetNewProductOPExcelId()
        {
            var lastProductOPExcel = _context.ProductOPExcel.OrderByDescending(x => x.ProductOPExcelId).FirstOrDefault();
            return (lastProductOPExcel?.ProductOPExcelId ?? 0) + 1;
        }
    }
}
