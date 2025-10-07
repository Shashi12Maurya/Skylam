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
    public class ImportMenuCategory : Controller
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        public ImportMenuCategory(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }
        //[HttpPost]
        //[Route("PostMenuCategoryExcel")]
        //public IActionResult PostMenuCategoryExcel([FromBody] List<MenuCategoryExcelModel> _MenuCategoryExcelModelList)
        //{
        //    int row = 0;
        //    StringBuilder ExcelWarningMsg = new StringBuilder(); // make it on each place ExcelWarningMsg ok
        //    APIPostResponse _OAPIPostResponse = new APIPostResponse();
        //    bool IsAllValid = true;
        //    try
        //    {
        //        if (_MenuCategoryExcelModelList == null || _MenuCategoryExcelModelList.Count() <= 0)
        //        {
        //            ExcelWarningMsg.Append("No record in excel to upload. Please check file");
        //            _OAPIPostResponse.Message = ExcelWarningMsg.ToString();
        //            _OAPIPostResponse.Status = 400;
        //            _OAPIPostResponse.DocType = "Menu";
        //            _OAPIPostResponse.DocDate = DateTime.Now.Date;
        //            return BadRequest(_OAPIPostResponse);
        //        }
        //        foreach (var onerow in _MenuCategoryExcelModelList)
        //        {
        //            row++;
        //            var MenuCategoryDetailsObj = _context.MenuCategoryDetails.FirstOrDefault(x => x.MenuCategoryName == onerow.MenuCategoryName);
        //            if (MenuCategoryDetailsObj != null)
        //            {
        //                ExcelWarningMsg.AppendLine($"Row {row}: Menu Category name {onerow.MenuCategoryName} already  exist.");
        //                IsAllValid = false;
        //            }
        //        }
        //        if (IsAllValid)
        //        {
        //            List<MenuCategoryDetails> _listMenuCategoryDetails = new List<MenuCategoryDetails>();
        //            int MenuCategoryId = GetNewMenuCategoryId();
        //            foreach (var onerow in _MenuCategoryExcelModelList)
        //            {
        //                MenuCategoryDetails _oMenuCategoryDetails = new MenuCategoryDetails
        //                {
        //                    MenuCategoryID = MenuCategoryId++,
        //                    MenuCategoryName = onerow.MenuCategoryName,
        //                    DisplayOrder = onerow.DisplayOrder,
        //                    BgColorCode = onerow.BgColorCode,
        //                    TextColorCode = onerow.TextColorCode,
        //                };
        //                _listMenuCategoryDetails.Add(_oMenuCategoryDetails);
        //            }
        //            _context.MenuCategoryDetails.AddRange(_listMenuCategoryDetails);
        //            _context.SaveChanges();
        //            _OAPIPostResponse.Message = $"File Uploaded successfully!!";
        //            _OAPIPostResponse.Status = 200;
        //            _OAPIPostResponse.DocType = "Menu";
        //            _OAPIPostResponse.DocDate = DateTime.Now.Date;
        //        }
        //        else
        //        {
        //            _OAPIPostResponse.Message = ExcelWarningMsg.ToString();
        //            _OAPIPostResponse.Status = 400;
        //            _OAPIPostResponse.DocType = "Menu";
        //            _OAPIPostResponse.DocDate = DateTime.Now.Date;
        //            return BadRequest(_OAPIPostResponse);
        //        }

        //        return Ok(_OAPIPostResponse);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        //private int GetNewMenuCategoryId()
        //{
        //    var lastMenuCategory = _context.MenuCategoryDetails.OrderByDescending(x => x.MenuCategoryID).FirstOrDefault();
        //    return (lastMenuCategory?.MenuCategoryID ?? 0) + 1;
        //}
    }
}
