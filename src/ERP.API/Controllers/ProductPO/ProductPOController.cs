using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.Internal;
using System.Security.Cryptography.X509Certificates;
using LinqKit;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class ProductPOController : ControllerBase
    {
        DBContext _context;
        IMemoryCache _memoryCache;
        string sort_session = "";
        public ProductPOController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            sort_session = API.Helper.Create_Sort_Session();
            _context.Database.SetCommandTimeout(360);
        }

        [Route("GetNewProductPONO")]
        public IActionResult GetNewProductPONO()
        {
            try
            {
                string DisplayString = NewNo();
                return Ok(DisplayString);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        private string NewNo()
        {
            try
            {
                string sort_session = API.Helper.Create_Sort_Session();
                string session = API.Helper.Create_Session();
                int Serial = 0;
                var FirstRecord = _context.ProductPOMaster.OrderBy(x => x.ProductPOId).FirstOrDefault();
                var FormSettings = _context.FormNumberSettingsDetails.Where(x => x.FormName == "ProductPO").FirstOrDefault();
                if (FirstRecord == null)
                {
                    Serial = FormSettings.StartingNumber;
                }
                else
                {
                    var LastRecord = _context.ProductPOMaster.Where(x => x.SessionYear == session).OrderBy(x => x.ProductPOSNo).LastOrDefault();
                    Serial = (LastRecord == null ? 1000 : LastRecord.ProductPOSNo) + 1;
                }
                String DisplayString = "PO" + "/" + sort_session + "/";

                switch (FormSettings.NoOfDigits)
                {
                    case 3:
                        DisplayString += string.Format("{0:000}", Serial);
                        break;
                    case 4:
                        DisplayString += string.Format("{0:0000}", Serial);
                        break;
                    case 5:
                        DisplayString += string.Format("{0:00000}", Serial);
                        break;
                    default:
                        break;
                }
                return DisplayString;
            }
            catch (Exception ex)
            {
                return ("Error:" + ex);
            }
        }

        private int NewProductPOSerialNo()
        {
            string session = API.Helper.Create_Session();
            int SerialNo = 0;
            var FirstRecord = _context.ProductPOMaster.OrderBy(x => x.ProductPOId).FirstOrDefault();
            if (FirstRecord == null)
            {
                var FormSettings = _context.FormNumberSettingsDetails.Where(x => x.FormName == "ProductPO").FirstOrDefault();
                SerialNo = FormSettings.StartingNumber;
            }
            else
            {
                var LastRecord = _context.ProductPOMaster.Where(x => x.SessionYear == session).OrderBy(x => x.ProductPOSNo).LastOrDefault();
                SerialNo = (LastRecord == null ? 1000 : LastRecord.ProductPOSNo) + 1;
            }
            return SerialNo;
        }

        [HttpPost]
        public IActionResult Post([FromBody] ProductPOMaster value)
        {
            try
            {
                APIPostResponse aPIPostResponse = new APIPostResponse();
                ProductPOMaster _POMaster = new ProductPOMaster();
                long ProductPOId = 0;
                var lastProductPO = _context.ProductPOMaster.OrderBy(x => x.ProductPOId).LastOrDefault();
                ProductPOId = (lastProductPO == null ? 0 : lastProductPO.ProductPOId) + 1;

                long ProductPOChildId = 0;
                var lastProductPOChild = _context.ProductPOChild.OrderBy(x => x.ProductPOChildId).LastOrDefault();
                ProductPOChildId = (lastProductPOChild == null ? 0 : lastProductPOChild.ProductPOChildId) + 1;

                foreach (ProductPOChild child in value.ProductPOChild)
                {
                    child.ProductPOChildId = ProductPOChildId;
                    child.ProductPOId = ProductPOId;
                    ProductPOChildId++;
                }
                value.ProductPOSNo = NewProductPOSerialNo();
                value.ProductPOId = ProductPOId;
                _context.ProductPOMaster.Add(value);
                _context.SaveChanges();

                aPIPostResponse.DocType = "Product PO";
                aPIPostResponse.DocId = _POMaster.ProductPOId;
                aPIPostResponse.Status = 200;
                aPIPostResponse.DocDate = _POMaster.ProductPODate;
                aPIPostResponse.Message = "Record Save";
                return Ok(aPIPostResponse);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [Route("GetProductPONoList")]
        public IActionResult GetProductPONoList()
        {
            try
            {
                object productponolist;
                productponolist = _context.ProductPOMaster
                                    .OrderBy(c => c.ProductPONo)
                                    .Select(x => new { Id = x.ProductPOId, Value = x.ProductPONo }).ToList();
                return Ok(productponolist);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

         [HttpPost]
        [Route("ProductPOList")]
        public IActionResult ProductPOList([FromBody] ProductPOSearch _search)
        {
            try
            {
                IQueryable<ViewProductPO> query = _context.ViewProductPO;
                if (_search.ProductPOId > 0)
                    query = query.Where(x => x.ProductPOId == _search.ProductPOId);

                if (_search.BranchId > 0)
                    query = query.Where(x => x.BranchId == _search.BranchId);

                if (_search.SupplierId > 0)
                    query = query.Where(x => x.SupplierId == _search.SupplierId);

                if (_search.ChkDateFromInt == 1 && _search.ChkDateToInt == 1)
                    query = query.Where(x => x.ProductPODate >= (_search.DateFrom) && x.ProductPODate <= _search.DateTo);

                if (_search.ChkDateFromInt == 1 && _search.ChkDateToInt == 0)
                    query = query.Where(x => x.ProductPODate == (_search.DateFrom));

                query = query.OrderByDescending(x => x.ProductPOId).ThenBy(x => x.ProductPOSNo).ThenBy(x => x.ProductPODate);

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
        [HttpGet]
        [Route("GetProductPOForPrint/{id}")]
        public IQueryable<ViewProductPOPrint> GetPOForPrint(long id)
        {
            return _context.ViewProductPOPrint.Where(x => x.ProductPOId == id).AsQueryable();
        }

    }
}
