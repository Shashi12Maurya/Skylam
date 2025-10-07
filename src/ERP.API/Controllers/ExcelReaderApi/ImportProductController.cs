using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;

namespace ERP.API
{
    //[Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ImportProductController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public ImportProductController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpPost]
        [Route("PostProductExcel")]
        public IActionResult PostProductExcel([FromBody] List<ProductExcelModel> _lstProductExcelModel)
        {
            APIPostResponse aPIPostResponse = new APIPostResponse();
            List<ExcelWarningClass> _lstExcelWarningClass = new List<ExcelWarningClass>();
            ExcelWarningClass _oExcelWarningClass = new ExcelWarningClass();

            try
            {            
               
                long ProductId = 0;
                var lastProduct = _context.ProductDetails.OrderBy(x => x.FitemId).LastOrDefault();
                ProductId = (lastProduct == null ? 0 : lastProduct.FitemId) + 1;

                if (_lstProductExcelModel == null || _lstProductExcelModel.Count() <= 0)
                {
                    _oExcelWarningClass = new ExcelWarningClass
                    {
                        Message = "No record in excel to upload. Please check file"
                    };
                    _lstExcelWarningClass.Add(_oExcelWarningClass);

                    aPIPostResponse.Message = "Empty Excel";
                    aPIPostResponse.Status = 400;
                    aPIPostResponse.DocType = "Product ";
                    aPIPostResponse.DocDate = DateTime.Now.Date;
                    aPIPostResponse._lstExcelWarningClass = _lstExcelWarningClass;

                    return BadRequest(aPIPostResponse);
                }

                bool IsAllValid = true;
                int row = 0;

                ProductDetails _oProductDetails = new ProductDetails();
                List<ProductDetails> _lstProductDetails = new List<ProductDetails>();
                if (_lstProductExcelModel != null)
                {
                    foreach (var product in _lstProductExcelModel)
                    {
                        row++;
                        _oProductDetails = new ProductDetails();
                        _oProductDetails.FitemId = ProductId;
                        var existingProductCode = _context.ProductDetails.Where(x => x.Code == product.ProductCode).FirstOrDefault<ProductDetails>();
                       // var buyer = _context.BuyerDetails.Where(x => x.BuyerName == product.BuyerName).FirstOrDefault<BuyerDetails>();
                        var productcat = _context.ProductCategoryDetails.Where(x => x.ProductCategoryName == product.ProductCategoryName).FirstOrDefault<ProductCategoryDetails>();
                        var productsubcat = _context.ProductSubCategoryDetails.Where(x => x.ProductSubCategoryName == product.ProductSubCategoryName && x.ProductCategoryID== productcat.ProductCategoryID).FirstOrDefault<ProductSubCategoryDetails>();
                        var finish = _context.FinishMetalDetails.Where(x => x.Mfname == product.Finish).FirstOrDefault<FinishMetalDetails>();
                        var color = _context.ColorDetails.Where(x => x.Clname == product.ColorName).FirstOrDefault<ColorDetails>();
                        var unit = _context.UnitDetails.Where(x => x.Uname == product.UName).FirstOrDefault<UnitDetails>();
                        var productsize = _context.ProductSizeDetails.Where(x => x.ProductSizeName == product.Size).FirstOrDefault<ProductSizeDetails>();
                        var brand = _context.BrandDetails.Where(x => x.BrandName == product.Brand).FirstOrDefault<BrandDetails>();
                        var rawmaterial = _context.RitemMaster.Where(x => x.Name == product.RawMaterial).FirstOrDefault<RitemMaster>();
                        var thickness = _context.ThicknessDetails.Where(x => x.Thname == product.Thickness).FirstOrDefault<ThicknessDetails>();
                        var productstatus = _context.ProductStatus.Where(x => x.ProductStatusName == product.ProductStatus).FirstOrDefault<ProductStatus>();

                        if (existingProductCode == null)
                        {
                            _oProductDetails.Code = product.ProductCode;
                        }
                        else
                        {
                            _oExcelWarningClass = new ExcelWarningClass
                            {
                                Message = $"Row {row} Product Code {product.ProductCode} already exist."
                            };
                            _lstExcelWarningClass.Add(_oExcelWarningClass);

                            IsAllValid = false;
                        }

                        if (brand != null)
                        {
                            _oProductDetails.BrandId  = brand.BrandId;
                        }
                        else
                        {
                            _oExcelWarningClass = new ExcelWarningClass
                            {
                                Message = $"Row {row} brand {product.Brand} not exist."
                            };
                            _lstExcelWarningClass.Add(_oExcelWarningClass);

                            IsAllValid = false;
                        }

                        if (productcat != null)
                        {
                            _oProductDetails.MasterBelongTo = productcat.ProductCategoryID;
                        }
                        else
                        {
                            _oExcelWarningClass = new ExcelWarningClass
                            {
                                Message = $"Row {row} Product Category {product.ProductCategoryName} not exist."
                            };
                            _lstExcelWarningClass.Add(_oExcelWarningClass);

                            IsAllValid = false;
                        }

                        if (productsubcat != null)
                        {
                            _oProductDetails.BelongTo = productsubcat.ProductSubCategoryID;
                        }
                        else
                        {
                            _oExcelWarningClass = new ExcelWarningClass
                            {
                                Message = $"Row {row} Product SubCategory {product.ProductSubCategoryName} not exist."
                            };
                            _lstExcelWarningClass.Add(_oExcelWarningClass);

                            IsAllValid = false;
                        }

                        if (finish != null)
                        {
                            _oProductDetails.FinishId = finish.Mfid;
                        }
                        else
                        {
                            _oExcelWarningClass = new ExcelWarningClass
                            {
                                Message = $"Row {row} finish {product.Finish} not exist."
                            };
                            _lstExcelWarningClass.Add(_oExcelWarningClass);

                            IsAllValid = false;
                        }

                        if (color != null)
                        {
                            _oProductDetails.Color = color.Clid;
                        }
                        else
                        {
                            _oExcelWarningClass = new ExcelWarningClass
                            {
                                Message = $"Row {row} Color {product.ColorName} not exist."
                            };
                            _lstExcelWarningClass.Add(_oExcelWarningClass);
                            
                            IsAllValid = false;
                        }

                        if (unit != null)
                        {
                            _oProductDetails.Unit = product.UName;
                            _oProductDetails.UnitId = unit.Uid;
                        }
                        else
                        {
                            _oExcelWarningClass = new ExcelWarningClass
                            {
                                Message = $"Row {row} Unit {product.UName} not exist."
                            };
                            _lstExcelWarningClass.Add(_oExcelWarningClass);

                            IsAllValid = false;
                        }

                        if (productsize != null)
                        {
                            _oProductDetails.Size = product.Size;
                            _oProductDetails.SizeId = productsize.ProductSizeId;
                        }
                        else
                        {
                            _oExcelWarningClass = new ExcelWarningClass
                            {
                                Message = $"Row {row} Size {product.Size} not exist."
                            };
                            _lstExcelWarningClass.Add(_oExcelWarningClass);

                            IsAllValid = false;
                        }
                        if (rawmaterial != null)
                        {
                            _oProductDetails.RitemId = rawmaterial.RitemId;
                        }
                        else
                        {
                            _oExcelWarningClass = new ExcelWarningClass
                            {
                                Message = $"Row {row} Raw Material {product.RawMaterial} not exist."
                            };
                            _lstExcelWarningClass.Add(_oExcelWarningClass);

                            IsAllValid = false;
                        }
                        if (thickness != null)
                        {
                            _oProductDetails.ThicknessId = thickness.Thid;
                        }
                        else
                        {
                            _oExcelWarningClass = new ExcelWarningClass
                            {
                                Message = $"Row {row} thickness {product.Thickness} not exist."
                            };
                            _lstExcelWarningClass.Add(_oExcelWarningClass);

                            IsAllValid = false;
                        }
                        if (productstatus != null)
                        {
                            _oProductDetails.ProductStatusId = productstatus.ProductStatusId;
                        }
                        else
                        {
                            _oExcelWarningClass = new ExcelWarningClass
                            {
                                Message = $"Row {row} product status {product.ProductStatus} not exist."
                            };
                            _lstExcelWarningClass.Add(_oExcelWarningClass);

                            IsAllValid = false;
                        }
                        _oProductDetails.BuyerId = 0;
                        _oProductDetails.ProductTypeId = 1;
                        _oProductDetails.OrderNo = "-";// product.OrderNo;
                        _oProductDetails.CreatedDate = product.CreatedDate;

                        _oProductDetails.PartyCode = "-";// product.PartyCode;
                        _oProductDetails.Barcode = product.BarCode;
                        _oProductDetails.Name = product.Name;
                        _oProductDetails.Price = product.Price;
                        _oProductDetails.ItemWeight = product.ItemWeight;
                        _oProductDetails.Description = product.Description;
                        _oProductDetails.PhotoPath = "-";// product.PhotoPath;
                        _oProductDetails.UserId = product.UserId;
                        _oProductDetails.SessionYear = product.SessionYear;
                        _oProductDetails.IsSizeRun = 0;
                        _oProductDetails.ItOrCat = 1;
                        _oProductDetails.Quantity = "-";
                        _oProductDetails.PartyDate = DateTime.Now.Date;
                        _oProductDetails.Customer = "-";
                        _oProductDetails.CreatedBy = "-";
                        _oProductDetails.Finish = product.Finish;
                        _oProductDetails.Designer = "-";
                        _oProductDetails.GroupName = "-";
                        //_oProductDetails.Size = product.Size;
                        _oProductDetails.Trimming = "-";  
                        _oProductDetails.Backing = "-";
                        _oProductDetails.LiningColour = "-";  
                        _oProductDetails.Labels = "-";
                        _oProductDetails.Wash = "-";
                        _oProductDetails.NumericItemCode = 0;
                        _oProductDetails.Suffix = "-";
                        _oProductDetails.CodeAlias = "-";
                        _oProductDetails.Logo = "-";
                        _oProductDetails.ShortName = "-";
                        _oProductDetails.StartWith = 0;
                        _oProductDetails.SubCode = "-";
                        _oProductDetails.ItemCode = "-";
                        _oProductDetails.UpdatedDate = product.CreatedDate;
                        _oProductDetails.Supplier = "-";
                        _oProductDetails.SupplierContact = "-";
                        _oProductDetails.CustomerContact = "-";
                        _oProductDetails.ReqDelivery = product.CreatedDate;
                        _oProductDetails.DeliveryDate = product.CreatedDate;
                        _oProductDetails.Office = "-";
                        _oProductDetails.DesignDesc = "-";
                        _oProductDetails.ColorDesc = "-";
                        _oProductDetails.Sketch = "-";
                        _oProductDetails.Note = "-";
                        _oProductDetails.OtherAttachment = "-";
                        _oProductDetails.FinishStatus = 0;
                        _oProductDetails.ProductionTime = 0.0;
                        _oProductDetails.Length = "-";
                        _oProductDetails .Height = "-";
                        _oProductDetails.ManDays = 0.0;
                        _oProductDetails.ActualDispatchDate = DateTime.Now.Date;
                        _oProductDetails.MessageStatus = "-";
                        _oProductDetails.Treatment = 0;
                        _oProductDetails.TreatmentName = "-";
                        _oProductDetails.ItemInvoiceName = "-";
                        _oProductDetails.ItemInvoiceCode = "-";
                        _oProductDetails.ByRefrence = "-";
                        _oProductDetails.SizeGroupId = 0;
                        _oProductDetails.IsActive = 1;
                        _oProductDetails.Online_Transfer = 0;
                        _oProductDetails.Paper1 = "-"; 
                        _oProductDetails.Paper2 = "-"; 
                        _oProductDetails.Color2 = "-"; 
                        _oProductDetails.Print = "-"; 
                        _oProductDetails.Thickness = product.Thickness; 
                        _oProductDetails.Fabric1 = "-"; 
                        _oProductDetails.Fabric2 = "-";
                        _oProductDetails.PRDWidth = "-";
                        _oProductDetails.Connstruction = "-";
                        _oProductDetails.GenderId = 0;
                        _oProductDetails.Heel = "-";
                        _oProductDetails.GSM = "-";
                        _oProductDetails.Width = "-";
                        _oProductDetails.Minlevel = product.MinLevel;
                        _oProductDetails.MaxLevel = product.MaxLevel;
                        _oProductDetails.MRP = product.MRP;
                        _lstProductDetails.Add(_oProductDetails);
                        ProductId++;
                    }
                    if (IsAllValid)
                    {
                        _context.ProductDetails.AddRange(_lstProductDetails);
                        _context.SaveChanges();
                        aPIPostResponse.DocType = "Product";
                        aPIPostResponse.DocId = _oProductDetails.FitemId;
                        aPIPostResponse.Status = 200;
                        aPIPostResponse.DocDate = DateTime.Now.Date;
                        aPIPostResponse.Message = "File Import Successfully";
                        aPIPostResponse._lstExcelWarningClass = _lstExcelWarningClass;
                        return Ok(aPIPostResponse);
                    }
                    else
                    {
                        aPIPostResponse.Status = 400;
                        aPIPostResponse.Message = "Validation Fail";
                        aPIPostResponse._lstExcelWarningClass = _lstExcelWarningClass;
                        return BadRequest(aPIPostResponse);
                    }
                }
                return BadRequest(aPIPostResponse);
            }
            catch (Exception ex)
            {
                _oExcelWarningClass = new ExcelWarningClass
                {
                    Message = ex.InnerException.ToString()
                };
                _lstExcelWarningClass.Add(_oExcelWarningClass);

                aPIPostResponse.Status = 400;
                aPIPostResponse.Message = "Validation Fail";
                aPIPostResponse._lstExcelWarningClass = _lstExcelWarningClass;
                return BadRequest(aPIPostResponse);
                //return BadRequest(ex.InnerException);
            }
        }
    }
}
