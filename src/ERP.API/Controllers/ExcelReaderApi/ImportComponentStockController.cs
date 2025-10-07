using ERP.DataAccess;
using ERP.Domain.Entities;
using ERP.Domain.Entities.ExcelReaderModels;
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
    public class ImportComponentStockController : Controller
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        public ImportComponentStockController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpPost]
        [Route("PostComponentStockExcel")]
        public IActionResult PostComponentStockExcel([FromBody] List<ComponentStockExcelModel> _ComponentStockExcelModelList)
        {
            try
            {
                int row = 0;
                int dublicate = 0;
                int ComponentStockID = 0;
                StringBuilder ExcelWarningMsg = new StringBuilder();
                APIPostResponse _OAPIPostResponse = new APIPostResponse();
                if (_ComponentStockExcelModelList == null || _ComponentStockExcelModelList.Count() <= 0)
                {
                    ExcelWarningMsg.AppendLine("No record in excel to upload. Please check file");
                    _OAPIPostResponse.Message = ExcelWarningMsg.ToString();
                    _OAPIPostResponse.Status = 400;
                    _OAPIPostResponse.DocType = "ComponentStock";
                    _OAPIPostResponse.DocDate = DateTime.Now.Date;
                    return BadRequest(_OAPIPostResponse);
                }

                List<ProductComponentStock> _ProductComponentStockList = new List<ProductComponentStock>();
                ComponentStockID = GetNewComponentStockId();
                foreach (var ProductComponentStock in _ComponentStockExcelModelList)
                {
                    row++;
                    long CompId = 0;
                    ProductComponentStock _oProductComponentStock = new ProductComponentStock();
                    // _oProductComponentStock.ComponentStockID = ComponentStockID;
                    var component = _context.ComponentDetails.Where(x => x.CompName == ProductComponentStock.CompName).FirstOrDefault();
                    if (component == null)
                    {
                        ExcelWarningMsg.AppendLine($"Row {row} Comp_Name {ProductComponentStock.CompName} not exist.");
                        dublicate = 1;
                    }
                    else
                    {
                        CompId = component.CompId;
                    }
                    var ProductComponentStockObject = _context.ProductComponentStock.Where(x => x.ComponentID == CompId && x.StoreId == ProductComponentStock.StoreId && x.FitemId== ProductComponentStock.FitemId).FirstOrDefault();
                    if (ProductComponentStockObject != null)
                    {
                        ExcelWarningMsg.AppendLine($"Row {row}: Comp_Name {ProductComponentStock.CompName} already exist.");
                        dublicate = 1;
                    }
                    else
                    {
                        _oProductComponentStock.ComponentStockID = ComponentStockID;
                        _oProductComponentStock.ComponentID = (int)CompId;
                        _oProductComponentStock.Stock = ProductComponentStock.Stock;
                        _oProductComponentStock.StoreId = ProductComponentStock.StoreId;
                        _oProductComponentStock.FitemId = ProductComponentStock.FitemId;
                        _oProductComponentStock.UserId = ProductComponentStock.UserId;
                        _oProductComponentStock.EntryDate = ProductComponentStock.EntryDate;
                        _oProductComponentStock.SessionYear = ProductComponentStock.SessionYear;

                        _ProductComponentStockList.Add(_oProductComponentStock);
                        ComponentStockID++;
                    }
                 
                }

                if (dublicate == 0)
                {
                    _context.ProductComponentStock.AddRange(_ProductComponentStockList);
                    _context.SaveChanges();
                    _OAPIPostResponse.Message = "File Uploaded successfully!!";
                    _OAPIPostResponse.Status = 200;
                    _OAPIPostResponse.DocType = "ComponentStock";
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
        private int GetNewComponentStockId()
        {
            var lastComponentStock = _context.ProductComponentStock.OrderByDescending(x => x.ComponentStockID).FirstOrDefault();
            return (lastComponentStock?.ComponentStockID ?? 0) + 1;
        }
    }
}
