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
    public class ImportRMCategoryController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public ImportRMCategoryController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpPost]
        [Route("PostCategoryExcel")]
        public IActionResult PostCategoryExcel([FromBody] List<CategoryExcelModel> _lstCategoryExcelModel)
        {
            try
            {
                APIPostResponse aPIPostResponse = new APIPostResponse();
                StringBuilder ExcelWarningMsg = new StringBuilder();
                if (_lstCategoryExcelModel == null || _lstCategoryExcelModel.Count() <= 0)
                {
                    ExcelWarningMsg.AppendLine("No record in excel to upload. Please check file");
                    aPIPostResponse.Message = ExcelWarningMsg.ToString();
                    aPIPostResponse.Status = 400;
                    aPIPostResponse.DocType = "RM Category";
                    aPIPostResponse.DocDate = DateTime.Now.Date;
                    return BadRequest(aPIPostResponse);
                }
                long CategoryId = 0;
                var lastCategory = _context.RMCategory.OrderBy(x => x.CategoryID).LastOrDefault();
                CategoryId = (lastCategory == null ? 0 : lastCategory.CategoryID) + 1;

               
                bool IsAllValid = true;
                int row = 0;
                RMCategory _oRMCategory = new RMCategory();
                List<RMCategory> _lstRMCategory = new List<RMCategory>();
                if (_lstCategoryExcelModel != null)
                {
                    foreach (var category in _lstCategoryExcelModel)
                    {
                        row++;
                        _oRMCategory = new RMCategory();
                        _oRMCategory.CategoryID = CategoryId;
                        var existingCategory = _context.RMCategory.Where(x => x.CategoryName == category.CategoryName).FirstOrDefault<RMCategory>();
                        if (existingCategory == null)
                        {
                            _oRMCategory.CategoryName = category.CategoryName;
                        }
                        else
                        {
                            ExcelWarningMsg.AppendLine($"Row {row} Category {category.CategoryName} already exist.");
                            IsAllValid = false;
                        }

                        _oRMCategory.ShortCode = category.ShortCode;
                        _oRMCategory.DisplayOrder = category.DisplayOrder;
                        _oRMCategory.RMGroupId = 1;
                        _lstRMCategory.Add(_oRMCategory);
                        CategoryId++;
                    }
                    if (IsAllValid)
                    {
                        _context.RMCategory.AddRange(_lstRMCategory);
                        _context.SaveChanges();
                        aPIPostResponse.DocType = "Category";
                        aPIPostResponse.DocId = _oRMCategory.CategoryID;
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
