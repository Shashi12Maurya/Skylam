using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Api
{
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        private readonly ProductWebhookService _webhookService;

        public ProductController(IMemoryCache memoryCache, DBContext context, ProductWebhookService webhookService)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
            _webhookService = webhookService;
        }

        [HttpGet]
        public IQueryable<ProductDetails> Get()
        {
            return _context.ProductDetails.AsQueryable();
        }

        [HttpGet]
        [Route("GetProduct/{id}")]
        public IActionResult GetProduct(int id)
        {
            ProductDetails result = new ProductDetails();
            try
            {

                result = _context.ProductDetails.Where(x => x.FitemId == id).FirstOrDefault();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("ViewProduct/{fitemid}")]
        public IActionResult ViewProduct(long fitemid)
        { 
            try
            {
                //    var product = _context.ViewProductShow.Where(x => x.FitemId == fitemid)
                //                        .OrderByDescending(x => x.FitemId).FirstOrDefault();

                var product = _context.ViewProductForList.Where(x => x.FitemId == fitemid)
                                    .OrderByDescending(x => x.FitemId).FirstOrDefault();
                return Ok(product);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetViewProduct")]
        public IActionResult GetViewProduct(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                {
                    var Product = _context.ViewProductShow.OrderByDescending(x => x.FitemId);
                    return Ok(Product);
                }
                else
                {
                    var Product = _context.ViewProductShow
                                    .Where(x => x.ProductCategoryName.Contains(search) || x.ProductSubCategoryName.Contains(search) || x.Code.Contains(search) || x.Name.Contains(search))
                                    .OrderByDescending(x => x.FitemId);
                    return Ok(Product);
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetViewProductSearch")]
        public IActionResult GetViewProductSearch(string search, long id)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                {
                    var Product = _context.ViewProductShow.Where(x => x.ProductCategoryID == id).OrderByDescending(x => x.FitemId);
                    return Ok(Product);
                }
                else
                {
                    var Product = _context.ViewProductShow
                                    .Where(x => x.ProductCategoryID == id && (x.ProductCategoryName.Contains(search) || x.ProductSubCategoryName.Contains(search) || x.Code.Contains(search) || x.Name.Contains(search)))
                                    .OrderByDescending(x => x.FitemId);
                    return Ok(Product);
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetProSubCategoryFromBuyer/{buyerid}")]
        public IActionResult GetProSubCategoryFromBuyer(long buyerid)
        {
            try
            {
                var buyercode = _context.BuyerDetails
                                    .Where(x => x.BuyerId == buyerid)
                                    .Select(x => x.BuyerCode);

                var categories = _context.ProductCategoryDetails
                                    .Where(x => x.ProductShortCode == buyercode.Single())
                                    .OrderBy(c => c.ProductShortCode)
                                    .Select(x => x.ProductCategoryID).ToList();

                var subcategories = _context.ProductSubCategoryDetails
                    .Where(x => categories.Contains(x.ProductCategoryID))
                    .OrderBy(c => c.ProductShortCode)
                    .Select(x => new { Id = x.ProductSubCategoryID, Value = x.ProductShortCode }).ToList();

                return Ok(subcategories);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetFItemCodeList/{id}")]
        public IActionResult Get4DigitCode(long id)
        {
            try
            {
                object Fdigitcode = _context.ViewProductShow
                                        .Where(c => c.ProductSubCategoryID == id)
                                        .Select(c => new { Id = c.FitemId, value = c.Code })
                                        .ToList();
                return Ok(Fdigitcode);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //[HttpGet]
        //[Route("GetPartyFItemList/{Partyid}")]
        //public IActionResult GetPartyFItemList(long Partyid)
        //{
        //    try
        //    {
        //        object obj = _context.ViewProductShow
        //                                .Where(c => c.BuyerId == Partyid)
        //                                .Select(c => new { Id = c.FitemId, value = c.Code })
        //                                .OrderBy(c => c.value)
        //                                .ToList();
        //        return Ok(obj);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        /// <summary>
        /// API action GetProductList
        /// </summary>
        /// <param name="subcategoryid">when 0 then all product else only belog to</param>
        /// <returns></returns>
        /// 
        [HttpGet]
        [Route("GetProductList/{subcategoryid}")]
        public IActionResult GetProductList(int subcategoryid)
        {
            try
            {
                object ProductL;
                if (subcategoryid == 0)
                {
                    /// select All product
                    ProductL = _context.ProductDetails
                    .OrderBy(c => c.Code)
                    .Select(x => new { Id = x.FitemId, Value = x.Code }).ToList();
                }
                else
                {
                    /// select only belong to  product
                    ProductL = _context.ProductDetails
                    .Where(x => x.BelongTo == subcategoryid)
                    .OrderBy(c => c.Code)
                    .Select(x => new { Id = x.FitemId, Value = x.Code }).ToList();
                }
                return Ok(ProductL);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetFinishList")]
        public IActionResult GetFinishList()
        {
            try
            {
                object Finish;
                Finish = _context.FinishDetails
                                    .OrderBy(c => c.Fname)
                                    .Select(x => new { Id = x.Fid, Value = x.Fname }).ToList();
                return Ok(Finish);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetProductSizeList")]
        public IActionResult GetProductSizeList()
        {
            try
            {
                object ProductSize;
                ProductSize = _context.ProductSizeDetails
                                    .OrderBy(c => c.ProductSizeName)
                                    .Select(x => new { Id = x.ProductSizeId, Value = x.ProductSizeName }).ToList();
                return Ok(ProductSize);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetbackingList")]
        public IActionResult GetbackingList()
        {
            try
            {
                object Backing;
                Backing = _context.BackingDetails
                                    .OrderBy(c => c.BackingName)
                                    .Select(x => new { Id = x.BackingId, Value = x.BackingName }).ToList();
                return Ok(Backing);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetQualityList")]
        public IActionResult GetQualityList()
        {
            try
            {
                object Quality;
                Quality = _context.QualityDetails
                                    .OrderBy(c => c.QualityName)
                                    .Select(x => new { Id = x.QualityId, Value = x.QualityName }).ToList();
                return Ok(Quality);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetProductList")]
        public IActionResult GetProductList(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.ProductDetails.OrderByDescending(x => x.FitemId));
                else
                    return Ok(_context.ProductDetails.Where(x => x.Name.Contains(search)).OrderByDescending(x => x.FitemId));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewProductId")]
        public IActionResult GetNewProductId()
        {
            try
            {
                long ProductId = 0;
                var lastProduct = _context.ProductDetails.OrderBy(x => x.FitemId).LastOrDefault();
                ProductId = (lastProduct == null ? 0 : lastProduct.FitemId) + 1;
                return Ok(ProductId);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetProductImagePath/{fitemid}")]
        public IActionResult GetProductImagePath(long fitemid)
        {
            try
            {
                string imgpath = "";
                var fproduct = _context.ProductDetails.Find(fitemid);
                imgpath = fproduct.PhotoPath;
                return Ok(imgpath);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("CheckDuplicate")]
        public IActionResult CheckDuplicate(string value)
        {
            try
            {
                var existingProduct = _context.ProductDetails.Where(x => x.Name == value).FirstOrDefault<ProductDetails>();
                if (existingProduct != null)
                {
                    return Ok(1);
                }
                else
                {
                    return Ok(0);
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        //public IActionResult Post([FromBody] ProductDetails value)
        //{
        //    try
        //    {
        //        long Value = CheckDublicateProductCode(value.Code, value.FitemId, value.BuyerId);
        //        if (Value == 0)
        //        {
        //            _context.ProductDetails.Add(value);
        //            _context.SaveChanges();
        //            return Ok("Record Save");
        //        }
        //        else
        //            return Ok("Code already exists");
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        // Call the Webhook Service

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ProductDetails value)
        {
            try
            {
                long Value = CheckDublicateProductCode(value.Code, value.FitemId, value.BuyerId);
                if (Value == 0)
                {
                    _context.ProductDetails.Add(value);
                    _context.SaveChanges();

                    return Ok("Record Save");
                }
                else
                    return Ok("Code already exists");
            }
            catch (Exception)
            {
                return Ok("Fill the required field.");
            }

        }

        [HttpPut]
        public async Task<IActionResult> Put([FromBody] ProductDetails value)
        //public IActionResult Put([FromBody] ProductDetails value)
        {
            try
            {
                var existingproduct = _context.ProductDetails
                                     .Where(x => x.FitemId == value.FitemId)
                                     .SingleOrDefault();

                if (existingproduct != null)
                {
                    existingproduct.ShortName = value.ShortName;
                    existingproduct.MasterBelongTo = value.MasterBelongTo;
                    existingproduct.BelongTo = value.BelongTo;
                    existingproduct.Code = value.Code;
                    existingproduct.Name = value.Name;
                    existingproduct.ItOrCat = 1;
                    existingproduct.ItemWeight = value.ItemWeight;
                    existingproduct.Color = value.Color;
                    existingproduct.SizeId = value.SizeId;
                    existingproduct.PhotoPath = value.PhotoPath;
                    existingproduct.NumericItemCode = value.NumericItemCode;
                    existingproduct.CodeAlias = value.CodeAlias;
                    existingproduct.PartyCode = value.PartyCode;
                    existingproduct.Barcode = value.Barcode;
                    existingproduct.ProductTypeId = value.ProductTypeId;
                    existingproduct.SoleName = value.SoleName;
                    existingproduct.BuyerId = value.BuyerId;
                    existingproduct.Unit = value.Unit;
                    existingproduct.UnitId = value.UnitId;
                    existingproduct.HSNId = value.HSNId;
                    existingproduct.Minlevel = value.Minlevel;
                    existingproduct.MRP = value.MRP;
                    existingproduct.BrandId = value.BrandId;
                    existingproduct.ProductStatusId = value.ProductStatusId;
                    existingproduct.FinishId = value.FinishId;
                    existingproduct.ThicknessId = value.ThicknessId;
                    existingproduct.MaxLevel = value.MaxLevel;
                    existingproduct.ItemCode = value.ItemCode;
                    existingproduct.TissueOrBarrierId = value.TissueOrBarrierId;
                    existingproduct.RangeId = value.RangeId;
                    existingproduct.RCId = value.RCId;
                    existingproduct.ProductPremiumTypeId = value.ProductPremiumTypeId;
                    existingproduct.RitemId = value.RitemId;
                    _context.ProductDetails.Update(existingproduct);
                    _context.SaveChanges();
                }
                else
                {
                    _context.ProductDetails.Add(value);
                    _context.SaveChanges();
                }
                //var result = "Record Save";
                //return Ok(result);
                // Call the Webhook Service
                var result = await _webhookService.UpdateProductToAllFactoriesAsync(existingproduct);

                //return Ok(result ? "Record Saved and Transferred" : "Record Saved but Transfer Failed");
                return Ok(result ? "Record Updated but Transfer Failed" : "Record Updated and Transferred");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }


        [HttpPost]
        [Route("ChangeSubCat")]
        public IActionResult ChangeSubCat([FromBody] SearchModel value)
        {
            try
            {
                var obj = _context.ProductSubCategoryDetails.Where(x => x.ProductSubCategoryID == value.belongto).FirstOrDefault();

                var existingproduct = _context.ProductDetails.Where(x => value.fitemids.Contains(x.FitemId)).ToList();
                if (existingproduct != null)
                {
                    foreach (var onerecord in existingproduct)
                    {
                        onerecord.BelongTo = value.belongto;
                        onerecord.MasterBelongTo = obj.ProductCategoryID;
                        _context.ProductDetails.Update(onerecord);
                    }
                }
                _context.SaveChanges();
                var result = "Record update";
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpDelete]
        [Route("Delete/{id}/{userid}")]
        public IActionResult Delete(int id, int userid)
        {
            try
            {
                //var existingProduct = _context.ProductDetails.Where(x => x.FitemId == id).FirstOrDefault<ProductDetails>();
                var checkProductInSaleOrder = _context.SaleOrderChild.Any(x => x.FitemId == id);
                var checkProductInProductOpStock = _context.ViewProductOpStockDetails.Any(x => x.ProductId == id);
                var checkProductInDispatch = _context.DispatchChild.Any(x => x.ProductId == id);
                if (checkProductInSaleOrder || checkProductInProductOpStock || checkProductInDispatch)
                {
                    return BadRequest("This item can't be deleted because it is already used.");
                }
                else
                {
                    var existingProduct = _context.ProductDetails.Where(x => x.FitemId == id).SingleOrDefault();
                    if (existingProduct != null)
                    {
                        var logEntry = new DelLog_ProductDetails
                        {
                            ProductId = id,
                            Name = existingProduct.Name,
                            Code = existingProduct.Code,
                            ProductDeleteDateTime = DateTime.Now,
                            UserId = userid
                        };
                        _context.DelLog_ProductDetails.Add(logEntry);
                        _context.SaveChanges();

                        _context.ProductDetails.Remove(existingProduct);
                        _context.SaveChanges();
                        return Ok("Record Deleted");
                    }
                    else
                    {
                        return Ok("Not Found");
                    }
                }

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetProductCodeList/{subcatId}")]
        public IActionResult GetProductCodeList(long subcatId)
        {
            try
            {
                object CodeList;
                CodeList = _context.ProductDetails
                                    .Where(x => x.BelongTo == subcatId)
                                    .OrderBy(c => c.Code)
                                    .Select(x => new { Id = x.FitemId, Value = x.Code }).ToList();
                return Ok(CodeList);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNumericItemCode/{pcatid}/{pscatid}")]
        public IActionResult GetNumericItemCode(long pcatid, long pscatid)
        {
            try
            {
                //long numericitemcode = 0;
                //var lastnumericitemcode = _context.ProductDetails.Where(x => x.MasterBelongTo == pcatid && x.BelongTo == pscatid)
                //    .OrderBy(x => x.FitemId).LastOrDefault();
                //numericitemcode = (lastnumericitemcode == null ? 0 : lastnumericitemcode.NumericItemCode) + 1;
                //return Ok(numericitemcode);

                long numericitemcode = 0;
                var lastnumericitemcode = _context.ProductDetails.Where(x => x.MasterBelongTo == pcatid && x.BelongTo == pscatid)
                    .OrderBy(x => x.NumericItemCode).LastOrDefault();
                if (lastnumericitemcode == null)
                {
                    var numericcodefromProSubCat = _context.ProductSubCategoryDetails.Where(x => x.ProductSubCategoryID == pscatid)
                        .OrderBy(x => x.ProductSubCategoryID).SingleOrDefault();

                    numericitemcode = numericcodefromProSubCat.ProductStartWith + 1;
                }
                else
                {
                    numericitemcode = lastnumericitemcode.NumericItemCode + 1;
                }
                return Ok(numericitemcode);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("CheckBarcode")]
        public IActionResult CheckBarcode(string value)
        {
            try
            {
                var existingProduct = _context.ProductDetails.Where(x => x.Barcode == value).FirstOrDefault<ProductDetails>();
                if (existingProduct != null)
                {
                    return Ok(1);
                }
                else
                {
                    return Ok(0);
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        private long CheckDublicateProductCode(string Code, Int64 FitemId, Int64 BuyerId)
        {

            int value = 0;
            if (FitemId > 0) // edit mode
            {
                var existingProduct = _context.ProductDetails.Where(x => x.Code == Code && x.FitemId != FitemId).FirstOrDefault<ProductDetails>();
                if (existingProduct != null)
                    value = 1;
                else
                    value = 0;
            }
            else
            {
                var existingProduct = _context.ProductDetails.Where(x => x.Code == Code).FirstOrDefault<ProductDetails>();
                if (existingProduct != null)
                    value = 1;
                else
                    value = 0;
            }

            return value;
        }

        [HttpGet]
        [Route("CheckProductCode/{FitemId}/{BuyerId}")]
        public IActionResult CheckProductCode(string Code, Int64 FitemId, Int64 BuyerId)
        {
            try
            {
                long Value = CheckDublicateProductCode(Code, FitemId, BuyerId);
                return Ok(Value);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("SearchProductList")]
        public ActionResult SearchProductList([FromBody] SearchModel obj)
        {
            object searchproduct;
            if (obj.searchvalue == null)
            {
                searchproduct = _context.ProductDetails.OrderBy(x => x.Code).Select(x => new { FitemId = x.FitemId, Code = x.Code }).ToList();
            }
            else
            {
                searchproduct = _context.ProductDetails.Where(x => x.Code.Contains(obj.searchvalue)).Select(x => new { FitemId = x.FitemId, Code = x.Code }).ToList();
            }

            return Ok(searchproduct);
        }

        [HttpGet]
        [Route("GetNewId")]
        public IActionResult GetNewId()
        {
            try
            {
                long ProductFileId = 0;
                var lastProductFile = _context.ProductFile.OrderBy(x => x.ProductFileId).LastOrDefault();
                ProductFileId = (lastProductFile == null ? 0 : lastProductFile.ProductFileId) + 1;
                return Ok(ProductFileId);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewProductProcessPicturesId")]
        public IActionResult GetNewProductProcessPicturesId()
        {
            try
            {
                long id = 0;
                var last = _context.ProductProcessPictures.OrderBy(x => x.ProductProcessPicturesId).LastOrDefault();
                id = (last == null ? 0 : last.ProductProcessPicturesId) + 1;
                return Ok(id);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetProductFileRecord/{id}")]
        public IActionResult GetProductFileRecord(long id)
        {
            try
            {
                var productfile = _context.ViewProductFile
                                        .Where(x => x.FitemId == id)
                                        .OrderBy(x => x.ProductFileId);
                return Ok(productfile);

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetProductProcessDetails/{fitemid}/{processid}")]
        public IActionResult GetProductProcessDetails(long fitemid, int processid)
        {
            try
            {
                var record = _context.ViewProductProcessDetails
                                        .Where(x => x.FitemId == fitemid && x.ProcessID == processid).SingleOrDefault();
                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetProductProcessPicsRecord/{fitemid}/{processid}")]
        public IActionResult GetProductProcessPicsRecord(long fitemid, int processid)
        {
            try
            {
                var record = _context.ViewProductProcessPictures
                                        .Where(x => x.FitemId == fitemid && x.ProcessId == processid)
                                        .OrderBy(x => x.ProductProcessPicturesId);
                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetProductProcessPicsRecord/{productprocesspicturesid}")]
        public IActionResult GetProductProcessPicsRecord(long productprocesspicturesid)
        {
            try
            {
                var record = _context.ViewProductProcessPictures
                                        .Where(x => x.ProductProcessPicturesId == productprocesspicturesid)
                                        .SingleOrDefault();
                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("TypeList")]
        public IActionResult TypeList()
        {
            try
            {
                var typelist = _context.ProductType
                                       .OrderBy(x => x.ProductTypeName)
                                       .Select(x => new { Id = x.ProductTypeId, Value = x.ProductTypeName }).ToList();
                return Ok(typelist);

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewSampleRMId")]
        public IActionResult GetNewSampleRMId()
        {
            try
            {
                long SampleRMId = 0;
                var lastsamolerm = _context.SampleRM.OrderBy(x => x.SampleRMId).LastOrDefault();
                SampleRMId = (lastsamolerm == null ? 0 : lastsamolerm.SampleRMId) + 1;
                return Ok(SampleRMId);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("PostSampleRM")]
        public IActionResult PostSampleRM([FromBody] List<SampleRM> value)
        {
            try
            {
                for (int i = 0; i < value.Count; i++)
                {
                    _context.SampleRM.Add(value[i]);
                }
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        [Route("PutSampleRM")]
        public IActionResult PutSampleRM([FromBody] List<SampleRM> value)
        {
            try
            {
                var existingsamplerm = _context.SampleRM
                        .Where(x => x.FitemId == value[0].FitemId)
                        .ToList();

                if (existingsamplerm != null)
                {
                    // Update Parent
                    //_context.Entry(existingPackWeight).CurrentValues.SetValues(value);

                    // Delete children of Master
                    foreach (var ExistingChild in existingsamplerm)
                    {
                        _context.SampleRM.Remove(ExistingChild);
                    }

                    for (int i = 0; i < value.Count; i++)
                    {
                        _context.SampleRM.Add(value[i]);
                    }
                    _context.SaveChanges();
                    return Ok("Record Updated");
                }
                else { return Ok("Error"); }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetSampleRMRecord/{id}")]
        public IActionResult GetSampleRMRecord(long id)
        {
            try
            {
                var samplermlist = _context.ViewSampleRM
                                        .Where(x => x.FitemId == id)
                                        .OrderBy(x => x.SampleRMId);
                return Ok(samplermlist);

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetProductForPrint/{id}")]
        public IQueryable<ViewProductShow> GetProductForPrint(long id)
        {
            return _context.ViewProductShow.Where(x => x.FitemId == id).AsQueryable();
        }

        [HttpGet]
        [Route("GetProductDiePrint/{id}")]
        public IQueryable<ViewDieFitemDetails> GetProductDiePrint(long id)
        {
            return _context.ViewDieFitemDetails.Where(x => x.FitemId == id).AsQueryable();
        }

        [HttpGet]
        [Route("ProductWithoutPhoto")]
        public IActionResult ProductWithoutPhoto()
        {
            try
            {
                var productwithoutphoto = _context.ViewProductWithoutPhoto.ToList();
                return Ok(productwithoutphoto);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewProductMultipleColorId")]
        public IActionResult GetNewProductMultipleColorId()
        {
            try
            {
                long ProductMultipleColorId = 0;
                var lastProductmulticolor = _context.ProductMultipleColor.OrderBy(x => x.ProductMultipleColorId).LastOrDefault();
                ProductMultipleColorId = (lastProductmulticolor == null ? 0 : lastProductmulticolor.ProductMultipleColorId) + 1;
                return Ok(ProductMultipleColorId);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewProductMultipleSizeId")]
        public IActionResult GetNewProductMultipleSizeId()
        {
            try
            {
                long ProductMultipleSizeId = 0;
                var lastProductmultisize = _context.ProductMultipleSize.OrderBy(x => x.ProductMultipleSizeId).LastOrDefault();
                ProductMultipleSizeId = (lastProductmultisize == null ? 0 : lastProductmultisize.ProductMultipleSizeId) + 1;
                return Ok(ProductMultipleSizeId);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetProductMultiColorRecord/{fitemid}")]
        public IActionResult GetProductMultiColorRecord(long fitemid)
        {
            try
            {
                var pmulcolor = _context.ProductMultipleColor.Where(x => x.FitemId == fitemid);
                return Ok(pmulcolor);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetProductMultiSizeRecord/{fitemid}")]
        public IQueryable<ProductMultipleSize> GetProductMultiSizeRecord(long fitemid)
        {
            return _context.ProductMultipleSize.Where(x => x.FitemId == fitemid).AsQueryable();
        }

        [HttpGet]
        [Route("GetNewProductProcessId")]
        public IActionResult GetNewProductProcessId()
        {
            try
            {
                long ProductProcessId = 0;
                var lastProductprocess = _context.ProductProcess.OrderBy(x => x.ProductProcessID).LastOrDefault();
                ProductProcessId = (lastProductprocess == null ? 0 : lastProductprocess.ProductProcessID) + 1;
                return Ok(ProductProcessId);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewProductProcessSNo/{id}")]
        public IActionResult GetNewProductProcessSNo(long id)
        {
            try
            {
                int ProductProcessSNo = 0;
                var lastProductprocess = _context.ProductProcess.Where(x => x.FitemId == id)
                                    .OrderBy(x => x.SNo)
                                    .LastOrDefault();
                ProductProcessSNo = (lastProductprocess == null ? 0 : lastProductprocess.SNo) + 1;
                return Ok(ProductProcessSNo);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        [Route("SearchProcessList")]
        public ActionResult SearchProcessList([FromBody] SearchModel obj)
        {
            object searchprocess;
            if (obj.searchvalue == null)
            {
                searchprocess = _context.ProductionProcessDetails
                                        .OrderBy(x => x.ProcessName)
                                        .Select(x => new { ProcessID = x.ProcessID, ProcessName = x.ProcessName })
                                        .ToList();
            }
            else
            {
                searchprocess = _context.ProductionProcessDetails
                                        .Where(x => x.ProcessName.Contains(obj.searchvalue))
                                        .Select(x => new { ProcessID = x.ProcessID, ProcessName = x.ProcessName })
                                        .ToList();
            }
            return Ok(searchprocess);
        }

        [HttpGet]
        [Route("GetViewProductProcessList/{id}")]
        public IQueryable<ViewProductProcessDetails> GetViewProductProcessList(long id)
        {
            return _context.ViewProductProcessDetails.Where(x => x.FitemId == id).AsQueryable();
        }

        [HttpPut]
        [Route("PutProductProcess")]
        public IActionResult PutProductProcess([FromBody] List<ProductProcess> value)
        {
            try
            {
                var existingProductProcess = _context.ProductProcess
                                                 .Where(x => x.FitemId == value[0].FitemId)
                                                 .ToList();

                if (existingProductProcess != null)
                {
                    //Delete children
                    foreach (var existingpp in existingProductProcess)
                    {
                        foreach (var childModel in value)
                        {
                            if (existingpp.ProcessID == childModel.ProcessID && existingpp.FitemId == childModel.FitemId)
                            {
                                _context.ProductProcess.Remove(existingpp);
                            }
                        }
                    }

                    foreach (var pp in value)
                    {
                        _context.ProductProcess.Add(pp);
                        _context.SaveChanges();
                    }
                    //return Ok("Record Updated");
                    return Ok("Process Assigned");
                }
                else
                {
                    return Ok("Not Found");
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        [Route("RemoveProductProcess")]
        public IActionResult RemoveProductProcess([FromBody] List<ProductProcess> value)
        {
            try
            {
                if (value.Count > 0)
                {
                    for (int i = 0; i < value.Count; i++)
                    {
                        var existingProductProcess = _context.ProductProcess
                                                 .Where(x => x.FitemId == value[i].FitemId && x.ProcessID == value[i].ProcessID)
                                                 .SingleOrDefault();

                        if (existingProductProcess != null)
                        {
                            // Delete children
                            _context.ProductProcess.Remove(existingProductProcess);
                            _context.SaveChanges();
                        }
                        else
                        {
                            return Ok("Not Found");
                        }
                    }
                    return Ok("Removed Assigned Process");
                }
                else
                {
                    return Ok("Not Found");
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetSampleRMPrint/{id}")]
        public IQueryable<ViewSampleRM> GetSampleRMPrint(long id)
        {
            return _context.ViewSampleRM.Where(x => x.FitemId == id).AsQueryable();
        }

        [HttpPost]
        [Route("ProductList")]
        public IActionResult ProductList([FromBody] ProductSearch _search)
        {
            try
            {
                IQueryable<ViewProductForList> query = _context.ViewProductForList;
                //if (_search.ProductTypeId > 0)
                //    query = query.Where(x => x.ProductTypeId == _search.ProductTypeId);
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
                //if (!string.IsNullOrEmpty(_search.PartyCode))
                //    query = query.Where(x => x.PartyCode.Contains(_search.PartyCode));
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

        [HttpPost]
        [Route("ProductProcessList")]
        public IActionResult ProductProcessList([FromBody] ProductSearch PS)
        {
            try
            {
                IQueryable<ViewProductProcessDetails> query = _context.ViewProductProcessDetails;
                //if (PS.ProductTypeId > 0)
                //    query = query.Where(x => x.ProductTypeId == PS.ProductTypeId);
                //if (PS.FItemCategory_ID > 0)
                //    query = query.Where(x => x.ProductCategoryID == PS.FItemCategory_ID);
                //if (PS.FItemSubCategory_ID > 0)
                //    query = query.Where(x => x.ProductSubCategoryID == PS.FItemSubCategory_ID);
                if (!string.IsNullOrEmpty(PS.Code))
                    query = query.Where(x => x.Code.Contains(PS.Code));

                //if (PS.BuyerId > 0)
                //    query = query.Where(x => x.BuyerId == PS.BuyerId);
                //if (!string.IsNullOrEmpty(PS.PartyCode))
                //    query = query.Where(x => x.PartyCode.Contains(PS.PartyCode));

                //if (PS.ChkCreateDateFromInt == 1 && PS.ChkCreateDateToInt == 1)
                //    query = query.Where(x => x.CreatedDate >= (PS.CreateDateFrom) && x.CreatedDate <= PS.CreateDateTo);
                //if (PS.ChkCreateDateFromInt == 1 && PS.ChkCreateDateToInt == 0)
                //    query = query.Where(x => x.CreatedDate == (PS.CreateDateFrom));

                query = query.OrderBy(x => x.Code);
                var record = query.ToList();
                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("PostProductFile")]
        public IActionResult PostProductFile([FromBody] ProductFile value)
        {
            try
            {
                _context.ProductFile.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("PostProductProcessPictures")]
        public IActionResult PostProductProcessPictures([FromBody] List<ProductProcessPictures> value)
        {
            try
            {
                foreach (var item in value)
                {
                    _context.ProductProcessPictures.Add(item);
                }
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpDelete]
        [Route("DeleteDocument/{id}")]
        public IActionResult DeleteDocument(long id)
        {
            var existing = _context.ProductFile.Find(id);
            if (existing != null)
            {
                _context.ProductFile.Remove(existing);
                _context.SaveChanges();
                return Ok("1");
            }
            else
            {
                return Ok("0");
            }
        }

        [HttpDelete]
        [Route("DeleteProductProcessPictures/{productprocesspicturesid}")]
        public IActionResult DeleteProductProcessPictures(long productprocesspicturesid)
        {
            try
            {
                var existing = _context.ProductProcessPictures.Find(productprocesspicturesid);
                if (existing != null)
                {
                    _context.ProductProcessPictures.Remove(existing);
                    _context.SaveChanges();
                    return Ok("1");
                }
                else
                {
                    return Ok("0");
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("ProductFileName/{id}")]
        public IActionResult ProductFileName(long id)
        {
            try
            {
                var filename = _context.ProductFile.Where(x => x.ProductFileId == id).Select(x => x.FileLocation).FirstOrDefault(); ;
                return Ok(filename);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetProductDetails/{barcode}")]
        public IActionResult GetProductDetails(string barcode)
        {
            try
            {
                var product = _context.ViewProductShow.Where(x => x.Barcode == barcode)
                                    .OrderByDescending(x => x.FitemId).FirstOrDefault();
                return Ok(product);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }

        }

        //[HttpGet]
        //[Route("GetPartyFItemListWithPartyCode/{Partyid}")]
        //public IActionResult GetPartyFItemListWithPartyCode(long Partyid)
        //{
        //    try
        //    {
        //        object obj = _context.ViewProductShow
        //                                .Where(c => c.BuyerId == Partyid)
        //                                .Select(c => new { Id = c.FitemId, value = c.Code + " ## " + c.PartyCode })
        //                                .OrderBy(c => c.value)
        //                                .ToList();
        //        return Ok(obj);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        [HttpGet]
        [Route("SearchproductcodeList")]
        public ActionResult SearchproductcodeList(string search)
        {
            object searchproduct;
            if (search == null)
            {
                searchproduct = _context.ViewProductDetails
                                        .OrderBy(x => x.Code)
                                        .Select(x => new { FitemId = x.FitemId, Code = x.Code })
                                         .OrderBy(x => x.Code)
                                        .ToList();
            }
            else
            {
                searchproduct = _context.ViewProductDetails
                                        .Where(x => x.Code.Contains(search))
                                        .Select(x => new { FitemId = x.FitemId, Code = x.Code })
                                        .OrderBy(x => x.Code)
                                        .ToList();
            }
            return Ok(searchproduct);
        }

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
        [HttpGet]
        [Route("GetNewProductComponentId")]
        public IActionResult GetNewProductComponentId()
        {
            try
            {
                long ProductComponentid = 0;
                var lastProductComponent = _context.ProductComponent.OrderBy(x => x.ProductComponentId).LastOrDefault();
                ProductComponentid = (lastProductComponent == null ? 0 : lastProductComponent.ProductComponentId) + 1;
                return Ok(ProductComponentid);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewProductComponentSNo/{id}")]
        public IActionResult GetNewProductComponentSNo(long id)
        {
            try
            {
                int ProductComponentSNo = 0;
                var lastProductComponent = _context.ProductComponent.Where(x => x.FitemId == id)
                                    .OrderBy(x => x.SNo)
                                    .LastOrDefault();
                ProductComponentSNo = (lastProductComponent == null ? 0 : lastProductComponent.SNo) + 1;
                return Ok(ProductComponentSNo);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        [Route("PutProductComponent")]
        public IActionResult PutProductComponent([FromBody] List<ProductComponent> value)
        {
            try
            {
                var existingProductcomponent = _context.ProductComponent
                                                 .Where(x => x.FitemId == value[0].FitemId)
                                                 .ToList();

                if (existingProductcomponent != null)
                {
                    //Delete children
                    foreach (var existingpp in existingProductcomponent)
                    {
                        foreach (var childModel in value)
                        {
                            if (existingpp.Comp_Id == childModel.Comp_Id && existingpp.FitemId == childModel.FitemId)
                            {
                                _context.ProductComponent.Remove(existingpp);
                            }
                        }
                    }

                    foreach (var pp in value)
                    {
                        _context.ProductComponent.Add(pp);
                        _context.SaveChanges();
                    }
                    return Ok("Component Saved");
                }
                else
                {
                    return Ok("Not Found");
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetViewProductComponentList/{id}")]
        public IQueryable<ViewProductComponent> GetViewProductComponentList(long id)
        {
            return _context.ViewProductComponent.Where(x => x.FitemId == id).AsQueryable();
        }

        [HttpPut]
        [Route("RemoveProductComponent")]
        public IActionResult RemoveProductComponent([FromBody] List<ProductComponent> value)
        {
            try
            {
                if (value.Count > 0)
                {
                    for (int i = 0; i < value.Count; i++)
                    {
                        var existingProductComponent = _context.ProductComponent
                                                 .Where(x => x.FitemId == value[i].FitemId && x.Comp_Id == value[i].Comp_Id)
                                                 .SingleOrDefault();

                        if (existingProductComponent != null)
                        {
                            // Delete children
                            _context.ProductComponent.Remove(existingProductComponent);
                            _context.SaveChanges();
                        }
                        else
                        {
                            return Ok("Not Found");
                        }
                    }
                    return Ok("Removed Saved Component");
                }
                else
                {
                    return Ok("Not Found");
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        #region ProductQCPoint

        [HttpGet]
        [Route("CheckDuplicateProductQCPoint")]
        public IActionResult CheckDuplicateProductQCPoint(string value)
        {
            try
            {
                var existingData = _context.ProductQCPointMaster.Where(x => x.QCPoint == value).FirstOrDefault<ProductQCPointMaster>();
                if (existingData != null)
                {
                    return Ok(1);
                }
                else
                {
                    return Ok(0);
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewProductQCPointId")]
        public IActionResult GetNewProductQCPointId()
        {
            try
            {
                long QCPointID = 0;
                var lastProductQCPoint = _context.ProductQCPointMaster.OrderBy(x => x.QCPointID).LastOrDefault();
                QCPointID = (lastProductQCPoint == null ? 0 : lastProductQCPoint.QCPointID) + 1;
                return Ok(QCPointID);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("PostProductQCPoint")]
        public IActionResult PostProductQCPoint([FromBody] ProductQCPointMaster value)
        {
            try
            {
                _context.ProductQCPointMaster.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetProductQCPointList")]
        public IActionResult GetProductQCPointList(string search)
        {
            if (string.IsNullOrEmpty(search))
                return Ok(_context.ProductQCPointMaster.OrderByDescending(x => x.QCPointID));
            else
                return Ok(_context.ProductQCPointMaster
                    .Where(x => x.QCPoint.Contains(search))
                    .OrderByDescending(x => x.QCPointID));
        }

        [HttpGet]
        [Route("GetProductQCPoint/{id}")]
        public IActionResult GetProductQCPoint(int id)
        {
            try
            {
                return Ok(_context.ProductQCPointMaster.Where(x => x.QCPointID == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpDelete]
        [Route("DeleteProductQCPoint/{id}")]
        public IActionResult DeleteProductQCPoint(int id)
        {
            var existingData = _context.ProductQCPointMaster.Where(x => x.QCPointID == id).FirstOrDefault();

            if (existingData != null)
            {
                _context.ProductQCPointMaster.Remove(existingData);
                _context.SaveChanges();
            }
            else
            {
                return NotFound();
            }
            return Ok();
        }

        [HttpPut]
        [Route("PutProductQCPoint")]
        public IActionResult PutProductQCPoint([FromBody] ProductQCPointMaster value)
        {
            var existingData = _context.ProductQCPointMaster.Where(x => x.QCPointID == value.QCPointID).FirstOrDefault<ProductQCPointMaster>();
            if (existingData == null)
            {
                return NotFound();
            }
            existingData.QCPoint = value.QCPoint;
            existingData.QCRemark = value.QCRemark;
            _context.ProductQCPointMaster.Update(existingData);
            _context.SaveChanges();
            return new NoContentResult();
        }

        [HttpGet]
        [Route("ProductQCPointList")]
        public IActionResult ProductQCPointList()
        {
            try
            {
                object qcpoint;
                qcpoint = _context.ProductQCPointMaster
                                    .OrderBy(c => c.QCPoint)
                                    .Select(x => new { Id = x.QCPointID, Value = x.QCPoint }).ToList();

                return Ok(qcpoint);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        [Route("PutProductQC")]
        public IActionResult PutProductQC([FromBody] List<ProductQC> value)
        {
            try
            {
                var existingData = _context.ProductQC
                                                 .Where(x => x.FitemId == value[0].FitemId)
                                                 .ToList();

                if (existingData != null)
                {
                    //Delete children
                    foreach (var existingproductqc in existingData)
                    {
                        foreach (var childModel in value)
                        {
                            if (existingproductqc.QCPointID == childModel.QCPointID && existingproductqc.FitemId == childModel.FitemId)
                            {
                                _context.ProductQC.Remove(existingproductqc);
                            }
                        }
                    }

                    foreach (var qc in value)
                    {
                        _context.ProductQC.Add(qc);
                        _context.SaveChanges();
                    }

                    return Ok("Product QC Saved ");
                }
                else
                {
                    return Ok("Not Found");
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        [Route("RemoveProductQC")]
        public IActionResult RemoveProductQC([FromBody] List<ProductQC> value)
        {
            try
            {
                if (value.Count > 0)
                {
                    for (int i = 0; i < value.Count; i++)
                    {
                        var existingProductQC = _context.ProductQC
                                                 .Where(x => x.FitemId == value[i].FitemId && x.QCPointID == value[i].QCPointID)
                                                 .SingleOrDefault();

                        if (existingProductQC != null)
                        {
                            // Delete children
                            _context.ProductQC.Remove(existingProductQC);
                            _context.SaveChanges();
                        }
                        else
                        {
                            return Ok("Not Found");
                        }
                    }
                    return Ok("Removed Assigned QC");
                }
                else
                {
                    return Ok("Not Found");
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("SearchQCPointChekedList")]
        public ActionResult SearchQCPointChekedList()
        {
            object record;
            record = _context.ProductQCPointMaster.OrderBy(x => x.QCPoint).ToList();
            return Ok(record);
        }

        [HttpGet]
        [Route("GetExQCPointChekedList/{FitemId}")]
        public IQueryable<ViewProductQC> GetExQCPointChekedList(long FitemId)
        {
            var data = _context.ViewProductQC.Where(x => x.FitemId == FitemId).AsQueryable();
            return data;
        }

        [HttpGet]
        [Route("GetNewQCId")]
        public IActionResult GetNewQCId()
        {
            try
            {
                long QCID = 0;
                var lastQCPoint = _context.ProductQC.OrderBy(x => x.QCID).LastOrDefault();
                QCID = (lastQCPoint == null ? 0 : lastQCPoint.QCID) + 1;
                return Ok(QCID);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("ProductQCList")]
        public IActionResult ProductQCList([FromBody] ProductSearch _search)
        {
            try
            {
                IQueryable<ViewProductQC> query = _context.ViewProductQC;

                if (!string.IsNullOrEmpty(_search.Code))
                    query = query.Where(x => x.Code.Contains(_search.Code));


                if (_search.FItemId > 0)
                    query = query.Where(x => x.FitemId == _search.FItemId);

                if (_search.QCPointID > 0)
                    query = query.Where(x => x.QCPointID == _search.QCPointID);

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

        [HttpGet]
        [Route("GetProductQCPrint/{id}")]
        public IQueryable<ViewProductQC> GetProductQCPrint(long id)
        {
            return _context.ViewProductQC.Where(x => x.FitemId == id).AsQueryable();
        }

        #endregion

        [HttpPut]
        [Route("PutBarcodeFromPacking")]
        public IActionResult PutBarcodeFromPacking([FromBody] ProductMultipleSize value)
        {
            var existing = _context.ProductMultipleSize.Where(x => x.FitemId == value.FitemId && x.SizeId == value.SizeId).FirstOrDefault<ProductMultipleSize>();
            if (existing == null)
            {
                return Ok("Product Not Found");
            }
            existing.SizeBarcode = value.SizeBarcode;
            _context.ProductMultipleSize.Update(existing);
            _context.SaveChanges();
            return Ok("Update Sucessfully");
        }

        [HttpGet]
        [Route("GetProductListOfCategory/{masterbelongto}")]
        public IActionResult GetProductListOfCategory(int masterbelongto)
        {
            try
            {
                object ProductL = _context.ProductDetails.Where(x => x.MasterBelongTo == masterbelongto)
                    .OrderBy(c => c.Code)
                    .Select(x => new { Id = x.FitemId, Value = x.Code }).ToList();

                return Ok(ProductL);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }


        #region Sample

        [HttpGet]
        [Route("GetSampleCode")]
        public IActionResult GetSampleCode()
        {
            try
            {
                var typelist = _context.ProductDetails.Where(x => x.ProductTypeId == 1)
                                       .OrderBy(x => x.Code)
                                       .Select(x => new { Id = x.FitemId, Value = x.Code }).ToList();
                return Ok(typelist);

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("PostSampleConvertInProduct")]
        public IActionResult PostSampleConvertInProduct([FromBody] SampleConvertInProduct value)
        {
            try
            {
                var existing = _context.ProductDetails.Find(value.FitemId);
                if (existing != null)
                {
                    long Value = CheckDublicateProductCode(value.ProductCode, value.FitemId, existing.BuyerId);
                    if (Value == 0)
                    {

                        existing.ProductTypeId = 2;
                        existing.Code = value.ProductCode;
                        _context.ProductDetails.Update(existing);
                        _context.SaveChanges();

                        long ConvertSampleID = 0;
                        var lastSampleID = _context.SampleConvertInProduct.OrderBy(x => x.ConvertSampleId).LastOrDefault();
                        ConvertSampleID = (lastSampleID == null ? 0 : lastSampleID.ConvertSampleId) + 1;
                        value.ConvertSampleId = ConvertSampleID;
                        _context.SampleConvertInProduct.Add(value);
                        _context.SaveChanges();
                        return Ok("Record Save");
                    }
                    else
                        return Ok("Code already exists");
                }
                return Ok("Not Found");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("SampleConvertInProductList")]
        public IActionResult SampleConvertInProductList([FromBody] ProductSearch _search)
        {
            try
            {
                IQueryable<SampleConvertInProduct> query = _context.SampleConvertInProduct;

                if (!string.IsNullOrEmpty(_search.Code))
                    query = query.Where(x => x.ProductCode.Contains(_search.Code));
                if (!string.IsNullOrEmpty(_search.SampleCode))
                    query = query.Where(x => x.SampleCode.Contains(_search.SampleCode));
                if (_search.ChkCreateDateFromInt == 1 && _search.ChkCreateDateToInt == 1)
                    query = query.Where(x => x.ConvertDate >= (_search.CreateDateFrom) && x.ConvertDate <= _search.CreateDateTo);
                if (_search.ChkCreateDateFromInt == 1 && _search.ChkCreateDateToInt == 0)
                    query = query.Where(x => x.ConvertDate == (_search.CreateDateFrom));

                query = query.OrderBy(x => x.ConvertSampleId);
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

        #endregion

        [HttpGet]
        [Route("GetProductMultipleSizeList/{subcatId}")]
        public IActionResult GetProductMultipleSizeList(long subcatId)
        {
            try
            {
                object CodeList;
                CodeList = _context.ViewProductForCopyCosting
                                    .Where(x => x.BelongTo == subcatId)
                                    .Select(x => new { Id = x.ProductMultipleSizeId, Value = x.CodeWithSize }).ToList();
                return Ok(CodeList);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        [Route("PutProductWeightExcel")]
        public IActionResult PutProductWeightExcel([FromBody] List<ProductDetails> value)
        {
            try
            {
                foreach (ProductDetails onerecord in value)
                {
                    var _productdetails = _context.ProductDetails.Find(onerecord.FitemId);
                    if (_productdetails != null)
                    {
                        _productdetails.ItemWeight = onerecord.ItemWeight;

                        _context.ProductDetails.Update(_productdetails);
                    }
                }
                _context.SaveChanges();
                var result = "Record Save";
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        [Route("PutItemWeightFromPacking")]
        public IActionResult PutItemWeightFromPacking([FromBody] ProductDetails value)
        {
            var existing = _context.ProductDetails.Where(x => x.FitemId == value.FitemId).FirstOrDefault<ProductDetails>();
            if (existing == null)
            {
                return Ok("Product Not Found");
            }
            existing.ItemWeight = value.ItemWeight;
            _context.ProductDetails.Update(existing);
            _context.SaveChanges();
            return Ok("Update Sucessfully");
        }


        [Route("UpdateProductPhoto")]
        public IActionResult UpdateProductPhoto([FromBody] ProductDetails value)
        {
            try
            {
                APIPostResponse _OAPIPostResponse = new APIPostResponse();
                var existingproduct = _context.ProductDetails.Where(x => x.FitemId == value.FitemId).FirstOrDefault<ProductDetails>();
                if (existingproduct != null)
                {
                    existingproduct.PhotoPath = value.PhotoPath;
                    _context.ProductDetails.Update(existingproduct);
                    _context.SaveChanges();
                    _OAPIPostResponse.Message = "Photo Updated successfully!!";
                    _OAPIPostResponse.Status = 200;
                    _OAPIPostResponse.DocType = "Product";
                    _OAPIPostResponse.DocDate = DateTime.Now.Date;
                    //_OAPIPostResponse.DocId = _oCityDetails.CityId;
                    return Ok(_OAPIPostResponse);
                }
                else
                {
                    _OAPIPostResponse.Message = "Photo not Updated!!";
                    _OAPIPostResponse.Status = 500;
                    _OAPIPostResponse.DocType = "Product";
                    _OAPIPostResponse.DocDate = DateTime.Now.Date;
                    //_OAPIPostResponse.DocId = _oCityDetails.CityId;
                    return BadRequest(_OAPIPostResponse);
                }
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetPartCode/{compid}/{fitemid}")]
        public IActionResult GetPartCode(int compid, long fitemid)
        {
            try
            {
                ReturnValues returnValues = new ReturnValues();
                var productcode = _context.ProductDetails.Where(x => x.FitemId == fitemid).Select(x => x.Code).FirstOrDefault();
                var compshortcode = _context.ComponentDetails.Where(x => x.CompId == compid).Select(x => x.ShortCode).FirstOrDefault();
                string PartCode = productcode + compshortcode;
                long PartID = _context.TblPart.Where(x => x.CompId == compid && x.FitemId == fitemid).Select(x => x.PartID).FirstOrDefault();
                returnValues.Value = PartCode;
                returnValues.Id = PartID;
                return Ok(returnValues);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("PostPart")]
        public IActionResult PostPart([FromBody] TblPart value)
        {
            try
            {
                long PartID = 0;
                TblPart _oTblPart = new TblPart();
                _oTblPart = _context.TblPart.OrderBy(x => x.PartID).LastOrDefault();
                PartID = (_oTblPart == null ? 0 : _oTblPart.PartID) + 1;
                value.PartID = PartID;
                _context.TblPart.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetPartList/{fitemid}")]
        public IActionResult GetPartList(long fitemid)
        {
            try
            {
                return Ok(_context.ViewPart.Where(x => x.FitemId == fitemid).ToList());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //print
        //[HttpGet]
        //[Route("GetPartPrint/{id}")]
        //public IQueryable<ViewPart> GetPartPrint(long id)
        //{
        //    return _context.ViewPart.Where(x => x.FitemId == id).AsQueryable();
        //}
        [HttpGet]
        [Route("GetPartPrint/{id}")]
        public IQueryable<ViewPartPrint> GetPartPrint(long id)
        {
            return _context.ViewPartPrint.Where(x => x.FitemId == id).AsQueryable();
        }

        [HttpGet]
        [Route("UpdateQty/{id}/{partqty}")]
        public IActionResult UpdateQty(long id, int partqty)
        {
            try
            {
                var existingQty = _context.TblPart.Where(x => x.PartID == id).FirstOrDefault();
                existingQty.Qty = partqty;
                _context.TblPart.Update(existingQty);

                _context.SaveChanges();
                var result = "Record Update";
                return Ok(result);

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetProductCodeandNameList")]
        public IActionResult GetProductCodeandNameList()
        {
            try
            {
                object productcodeandnamelist;
                productcodeandnamelist = _context.ProductDetails
                                    .OrderBy(c => c.Name)
                                    .Select(x => new { Id = x.FitemId, Value = x.Name }).ToList();
                return Ok(productcodeandnamelist);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpDelete]
        [Route("DeletePart/{id}")]
        public IActionResult DeletePart(long id)
        {
            var existing = _context.TblPart.Find(id);
            if (existing != null)
            {
                _context.TblPart.Remove(existing);
                _context.SaveChanges();
            }
            else
            {
                return NotFound();
            }
            return Ok();
        }

        [HttpGet]
        [Route("GetComponentTypesList")]
        public IActionResult GetComponentTypesList()
        {
            try
            {
                var componenttypelist = _context.ComponentType.OrderBy(x => x.ComponentTypeID)
                    .Select(x => new { Id = x.ComponentTypeID, Value = x.ComponentTypeName })
                                    .ToList();
                return Ok(componenttypelist);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("UpdateWeight/{id}/{partweight}")]
        public IActionResult UpdateWeight(long id, float partweight)
        {
            try
            {
                var existingWeight = _context.TblPart.Where(x => x.PartID == id).FirstOrDefault();
                existingWeight.Weight = partweight;
                _context.TblPart.Update(existingWeight);

                _context.SaveChanges();
                var result = "Record Update";
                return Ok(result);

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("UpdateRecovery/{id}/{partrecovery}")]
        public IActionResult UpdateRecovery(long id, string partrecovery)
        {
            try
            {
                var existingRecovery = _context.TblPart.Where(x => x.PartID == id).FirstOrDefault();
                existingRecovery.Recovery = partrecovery;
                _context.TblPart.Update(existingRecovery);

                _context.SaveChanges();
                var result = "Record Update";
                return Ok(result);

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetPart/{id}")]
        public IActionResult GetPart(long id)
        {
            try
            {
                return Ok(_context.TblPart.Where(x => x.PartID == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        [Route("PutPart")]
        public IActionResult PutPart([FromBody] TblPart value)
        {
            var existing = _context.TblPart.Where(x => x.PartID == value.PartID).FirstOrDefault();
            if (existing == null)
            {
                return NotFound();
            }
            existing.PartID = value.PartID;
            existing.ComponentTypeID = value.ComponentTypeID;
            existing.CompId = value.CompId;
            existing.FitemId = value.FitemId;
            existing.DWGNo = value.DWGNo;
            existing.PartCode = value.PartCode;
            existing.MAT = value.MAT;
            existing.RitemId = value.RitemId;
            existing.Weight = value.Weight;
            existing.Recovery = value.Recovery;
            existing.SheetThikness = value.SheetThikness;
            existing.SurfaceTreatment = value.SurfaceTreatment;
            existing.Qty = value.Qty;
            existing.Remark = value.Remark;
            _context.TblPart.Update(existing);
            _context.SaveChanges();
            return Ok("Record Updated");
        }

        [HttpGet]
        [Route("GetProductStatusList")]
        public IActionResult GetProductStatusList()
        {
            try
            {
                object productstatus;
                productstatus = _context.ProductStatus
                                    .OrderBy(c => c.ProductStatusName)
                                    .Select(x => new { Id = x.ProductStatusId, Value = x.ProductStatusName }).ToList();
                return Ok(productstatus);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetFinishMetalList")]
        public IActionResult GetFinishMetalList()
        {
            try
            {
                object Finish;
                Finish = _context.FinishMetalDetails
                                    .OrderBy(c => c.Mfid)
                                    .Select(x => new { Id = x.Mfid, Value = x.Mfname }).ToList();
                return Ok(Finish);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetItemCodeList")]
        public IActionResult GetItemCodeList()
        {
            try
            {
                var itemcode = _context.ProductDetails
                                      .OrderBy(c => c.Code)
                                      .Select(x => new { Id = x.ItemCode, Value = x.ItemCode })
                                      .Distinct()
                                      .ToList();
                return Ok(itemcode);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException?.Message ?? ex.Message);
            }
        }

        [HttpGet]
        [Route("GetProductCodesByBrand/{brandid}")]
        public IActionResult GetProductCodesByBrand(long brandid)
        {
            try
            {
                var productCodes = _context.ViewProductVerifyDetails
                    .Where(c => c.BrandId == brandid && c.IsVerify == 1)
                    .Select(c => new { Id = c.FitemId, value = c.Code })
                    .ToList();

                return Ok(productCodes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while processing your request.", error = ex.Message });
            }
        }
        [HttpGet]
        [Route("GetProductCodesByThickness/{thicknessid}")]
        public IActionResult GetProductCodesByThickness(long thicknessid)
        {
            try
            {
                var productCodes = _context.ViewProductVerifyDetails
                    .Where(c => c.ThicknessId == thicknessid && c.IsVerify == 1)
                    .Select(c => new { Id = c.FitemId, value = c.Code })
                    .ToList();
                return Ok(productCodes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while processing your request.", error = ex.Message });
            }
        }

        [HttpGet]
        [Route("GetProductCodesByBrandAndThick/{brandid}/{thicknessid}")]
        public IActionResult GetProductCodesByBrandAndThick(long brandid, long thicknessid)
        {
            try
            {
                var query = _context.ViewProductVerifyDetails.Where(c => c.IsVerify == 1);

                if (brandid > 0)
                {
                    query = query.Where(c => c.BrandId == brandid);
                }

                if (thicknessid > 0)
                {
                    query = query.Where(c => c.ThicknessId == thicknessid);
                }

                var productCodes = query
                    .Select(c => new { Id = c.FitemId, value = c.Code })
                    .ToList();

                return Ok(productCodes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while processing your request.", error = ex.Message });
            }
        }

        [HttpGet]
        [Route("FillProduct/{orderid}")]
        public IActionResult FillProduct(long orderid)
        {
            try
            {
                var productid = _context.ViewSaleOrderDetails.Where(x => x.OrderMasterID == orderid).Select(x => x.FitemId).Distinct().ToList();
                var productcode = _context.ProductDetails.Where(x => productid.Contains(x.FitemId)).Select(x => new { Id = x.FitemId, Value = x.Code }).ToList();
                return Ok(productcode);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetProductCodesByItemCode/{itemcode}")]
        public IActionResult GetProductCodesByItemCode(string itemcode)
        {
            try
            {
                var productCodes = _context.ProductDetails
                    .Where(c => c.ItemCode == itemcode)
                    .Select(c => new { Id = c.FitemId, value = c.Code })
                    .ToList();

                return Ok(productCodes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while processing your request.", error = ex.Message });
            }
        }

        [HttpGet]
        [Route("GetRawMaterialList")]
        public IActionResult GetRawMaterialList()
        {
            try
            {
                object rmlist;
                rmlist = _context.RitemMaster
                                    .OrderBy(c => c.Name)
                                    .Select(x => new { Id = x.RitemId, Value = x.Code + " @ " + x.FullName }).ToList();

                return Ok(rmlist);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }


        [HttpGet]
        [Route("GetPerineumList")]
        public IActionResult GetPerineumList()
        {
            try
            {
                object productstatus;
                productstatus = _context.TblProductPremiumType
                                    .OrderBy(c => c.ProductPremiumType)
                                    .Select(x => new { Id = x.ProductPremiumTypeId, Value = x.ProductPremiumType }).ToList();
                return Ok(productstatus);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPost]
        [Route("ProductListForUser")]
        public IActionResult ProductListForUser([FromBody] ProductSearch _search)
        {
            try
            {
                IQueryable<ViewProductForList> query = _context.ViewProductForList;
                //if (_search.ProductTypeId > 0)
                //    query = query.Where(x => x.ProductTypeId == _search.ProductTypeId);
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
                //if (!string.IsNullOrEmpty(_search.PartyCode))
                //    query = query.Where(x => x.PartyCode.Contains(_search.PartyCode));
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

        [HttpGet]
        [Route("ProductVerifyList")]
        public IActionResult ProductVerifyList()
        {
            try
            {
                List<ViewProductVerifyDetails> _lstViewProductVerifyDetails = new List<ViewProductVerifyDetails>();
                _lstViewProductVerifyDetails = _context.ViewProductVerifyDetails.Where(x => x.IsVerify == 0)
                                        .OrderByDescending(x => x.FitemId).ToList();
                return Ok(_lstViewProductVerifyDetails);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost("ProductVerify")]
        public async Task<IActionResult> ProductVerify([FromBody] ProductVerify value)
        {
            try
            {
                long ProductVerifyId = 0;
                ProductVerify _otblProductVerifyId = new ProductVerify();
                _otblProductVerifyId = _context.ProductVerify.OrderBy(x => x.ProductVerifyId).LastOrDefault();
                ProductVerifyId = (_otblProductVerifyId == null ? 0 : _otblProductVerifyId.ProductVerifyId) + 1;
                value.ProductVerifyId = ProductVerifyId;
                _context.ProductVerify.Add(value);
                _context.SaveChanges();

                ProductDetails _oProductDetails = new ProductDetails();
                _oProductDetails = _context.ProductDetails.FirstOrDefault(x => x.FitemId == value.FitemId);
                // Call the Webhook Service
                var result = await _webhookService.SendProductToAllFactoriesAsync(_oProductDetails);

                //return Ok(result ? "Record Saved and Transferred" : "Record Saved but Transfer Failed");
                return Ok(result ? "Record Saved but Transfer Failed" : "Record Saved and Transferred");

                // return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNameList")]
        public IActionResult GetNameList()
        {
            try
            {
                var ProductL = _context.ProductDetails
                       .OrderBy(c => c.Code)
                       .Select(x => new { Id = x.FitemId, Value = x.Code }).ToList();
                return Ok(ProductL);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

    }
}