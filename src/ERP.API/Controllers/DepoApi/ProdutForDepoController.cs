using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Linq;

namespace ERP.API.Controllers.Product
{
    [Route("api/[controller]")]
    public class ProdutForDepoController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public ProdutForDepoController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpGet]
        [Route("GetQRCodeDetails")]
        public IActionResult GetQRCodeDetails(string QRCode)
        {
            try
            {
                //ViewProductOpStockDetails
                return Ok(_context.ProductOpStockDetails.Where(x => x.QRCode == QRCode).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetProductListForDepo")]
        public IActionResult GetProductListForDepo()
        {
            try
            {
                object productcode = _context.ProductDetails
                    .OrderBy(c => c.Code)
                    .Select(x => new { Id = x.FitemId, Value = x.Code }).ToList();
                return Ok(productcode);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }


        [HttpPost]
        [Route("ProductList")]
        public IActionResult ProductList([FromBody] ProductSearch _search)
        {
            try
            {
                IQueryable<ViewProductForList> query = _context.ViewProductForList;
                if (_search.FItemCategory_ID > 0)
                    query = query.Where(x => x.ProductCategoryID == _search.FItemCategory_ID);
                if (_search.FItemSubCategory_ID > 0)
                    query = query.Where(x => x.ProductSubCategoryID == _search.FItemSubCategory_ID);
                if (!string.IsNullOrEmpty(_search.Code))
                    query = query.Where(x => x.Code.Contains(_search.Code) || x.Name.Contains(_search.Code));

                if (_search.BuyerId > 0)
                    query = query.Where(x => x.BuyerId == _search.BuyerId);
                if (_search.FItemId > 0)
                    query = query.Where(x => x.FitemId == _search.FItemId);
                if (_search.BrandId > 0)
                    query = query.Where(x => x.BrandId == _search.BrandId);

                if (_search.ThicknessId > 0)
                    query = query.Where(x => x.ThicknessId == _search.ThicknessId);

                if (_search.ProductStatusId > 0)
                    query = query.Where(x => x.ProductStatusId == _search.ProductStatusId);

                if (_search.FinishId > 0)
                    query = query.Where(x => x.FinishId == _search.FinishId);

                if (_search.ChkCreateDateFromInt == 1 && _search.ChkCreateDateToInt == 1)
                    query = query.Where(x => x.CreatedDate.Date >= (_search.CreateDateFrom) && x.CreatedDate.Date <= _search.CreateDateTo);
                if (_search.ChkCreateDateFromInt == 1 && _search.ChkCreateDateToInt == 0)
                    query = query.Where(x => x.CreatedDate.Date == (_search.CreateDateFrom));

                if (!string.IsNullOrEmpty(_search.MasterCode) && _search.MasterCode != "-- Select --")
                    query = query.Where(x => x.ItemCode == _search.MasterCode);

                if (_search.ColorId > 0)
                    query = query.Where(x => x.Color == _search.ColorId);

                if (!string.IsNullOrEmpty(_search.ShortName))
                    query = query.Where(x => x.ShortName.Contains(_search.ShortName));

                if (_search.ProductPremiumTypeId > 0)
                    query = query.Where(x => x.ProductPremiumTypeId == _search.ProductPremiumTypeId);
                if (_search.RItem_ID > 0)
                    query = query.Where(x => x.RitemId == _search.RItem_ID);

                query = query.OrderBy(x => x.Code);
                int pageSize = _search.length != null ? Convert.ToInt32(_search.length) : 0;
                int skip = _search.start != null ? Convert.ToInt32(_search.start) : 0;
                int recordsTotal = 0;

                recordsTotal = query.Count();
                var record = query.Skip(skip).Take(pageSize).ToList();
                var jsonData = new { recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = record };
                return Ok(jsonData);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
