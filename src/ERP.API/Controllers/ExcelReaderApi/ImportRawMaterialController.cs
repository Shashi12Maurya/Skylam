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
    public class ImportRawMaterialController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;

        public ImportRawMaterialController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpPost]
        [Route("PostRawMaterialExcel")]
        public IActionResult PostRawMaterialExcel([FromBody] List<RawMaterialExcelModel> _lstRawMaterialExcelModel)
        {
            try
            {
                APIPostResponse aPIPostResponse = new APIPostResponse();
                StringBuilder ExcelWarningMsg = new StringBuilder();

                if (_lstRawMaterialExcelModel == null || _lstRawMaterialExcelModel.Count() <= 0)
                {
                    ExcelWarningMsg.AppendLine("No record in excel to upload. Please check file");
                    aPIPostResponse.Message = ExcelWarningMsg.ToString();
                    aPIPostResponse.Status = 400;
                    aPIPostResponse.DocType = "Raw Material";
                    aPIPostResponse.DocDate = DateTime.Now.Date;
                    return BadRequest(aPIPostResponse);
                }
                long RMId = 0;
                var lastRM = _context.RitemMaster.OrderBy(x => x.RitemId).LastOrDefault();
                RMId = (lastRM == null ? 0 : lastRM.RitemId) + 1;
                long maxRMSNo = (lastRM == null ? 0 : lastRM.RmCode) + 1;

                long RItemSupp_ID = 0;
                var lastRItemSupp = _context.RItemSupp.OrderBy(x => x.RItemSuppID).LastOrDefault();
                RItemSupp_ID = (lastRItemSupp == null ? 0 : lastRItemSupp.RItemSuppID) + 1;
              
                bool IsAllValid = true;
                int row = 0;
                RitemMaster _oRitemMaster = new RitemMaster();
                RItemSupp _oRItemSupp = new RItemSupp();
                List<RitemMaster> _lstRitemMaster = new List<RitemMaster>();
                List<RItemSupp> _lstRItemSupp = new List<RItemSupp>();

                List<ExcelWarningClass> _lstExcelWarningClass = new List<ExcelWarningClass>();
                ExcelWarningClass _oExcelWarningClass = new ExcelWarningClass();

                if (_lstRawMaterialExcelModel != null)
                {
                    foreach (var _RawMaterial in _lstRawMaterialExcelModel)
                    {
                        row++;
                        _oRitemMaster = new RitemMaster();
                        
                        string[] ritemsupp= _RawMaterial.RItemSupp.Split(',');
                        if (ritemsupp != null)
                        {
                            foreach (string _ritemsupp in ritemsupp)
                            {
                                _oRItemSupp = new RItemSupp();
                                _oRItemSupp.RItemSuppID = RItemSupp_ID;
                                _oRItemSupp.RItem_Id = RMId;
                                var supp = _context.SupplierDetails.Where(x => x.SupplierName == _ritemsupp).FirstOrDefault<SupplierDetails>();
                                if (supp != null)
                                {
                                    _oRItemSupp.SupplierId =supp.SupplierId;
                                }
                                else
                                {
                                    _oExcelWarningClass = new ExcelWarningClass
                                    {
                                        Message = $"Row {row} Supplier  {_ritemsupp} not exist."
                                    };
                                    _lstExcelWarningClass.Add(_oExcelWarningClass);

                                    ExcelWarningMsg.AppendLine($"Row {row} Supplier  {_ritemsupp} not exist.");
                                    IsAllValid = false;
                                }
                                _oRItemSupp.Price = 0;
                                _oRItemSupp.MinDays = 0;
                                _oRItemSupp.SupplierRMCode = "-";
                                _lstRItemSupp.Add(_oRItemSupp);
                                RItemSupp_ID++;
                            }
                        }
                        _oRitemMaster.RitemId = RMId;
                        var existingRItem = _context.RitemMaster.Where(x => x.Name == _RawMaterial.Name).FirstOrDefault<RitemMaster>();
                        var rmcat = _context.RMCategory.Where(x => x.CategoryName == _RawMaterial.CategoryName).FirstOrDefault<RMCategory>();
                       // var rmsubcat = _context.RMSubCategory.Where(x => x.SubCategoryName == _RawMaterial.SubCategoryName ).FirstOrDefault<RMSubCategory>();
                        var color = _context.ColorDetails.Where(x => x.Clname == _RawMaterial.ColorName).FirstOrDefault<ColorDetails>();
                        var size = _context.SizeDetails.Where(x => x.SizeName == _RawMaterial.SizeName).FirstOrDefault<SizeDetails>();
                        var hsn = _context.HSNDetails.Where(x => x.HSNCode == _RawMaterial.HSNCode).FirstOrDefault<HSNDetails>();
                        var suppunit = _context.UnitDetails.Where(x => x.Uname == _RawMaterial.SuppUnit || x.Usname == _RawMaterial.SuppUnit).FirstOrDefault<UnitDetails>();
                        var factoryunit = _context.UnitDetails.Where(x => x.Uname == _RawMaterial.FactoryUnit || x.Usname == _RawMaterial.FactoryUnit).FirstOrDefault<UnitDetails>();
                        var gsmdetails = _context.GSMDetails.Where(x => x.GSMName == _RawMaterial.GSM).FirstOrDefault<GSMDetails>();
                        if (existingRItem == null)
                        {
                            _oRitemMaster.Name = _RawMaterial.Name;
                        }
                        else
                        {
                            _oExcelWarningClass = new ExcelWarningClass
                            {
                                Message = $"Row {row} RM {_RawMaterial.Name} already exist."
                            };
                            _lstExcelWarningClass.Add(_oExcelWarningClass);

                            ExcelWarningMsg.AppendLine($"Row {row} RM Name  {_RawMaterial.Name} already exist.");
                            IsAllValid = false;
                        }

                        if (rmcat != null)
                        {
                           _oRitemMaster.MasterBelongTo= Convert.ToInt32(rmcat.CategoryID);
                        }
                        else
                        {
                            _oExcelWarningClass = new ExcelWarningClass
                            {
                                Message = $"Row {row} Category  {_RawMaterial.CategoryName} not exist."
                            };
                            _lstExcelWarningClass.Add(_oExcelWarningClass);

                            ExcelWarningMsg.AppendLine($"Row {row} Category  {_RawMaterial.CategoryName} not exist.");
                            IsAllValid = false;
                        }

                        var SubDetailsObject = _context.RMSubCategory.FirstOrDefault(x => x.SubCategoryName == _RawMaterial.SubCategoryName);
                        if (SubDetailsObject == null)
                        {

                            _oExcelWarningClass = new ExcelWarningClass
                            {
                                Message = $"Row {row}: SubCategory {_RawMaterial.SubCategoryName} does not exist."
                            };
                            _lstExcelWarningClass.Add(_oExcelWarningClass);

                            ExcelWarningMsg.AppendLine($"Row {row}: SubCategory {_RawMaterial.SubCategoryName} does not exist.");
                            IsAllValid = false;
                        }
                        else if (rmcat != null && SubDetailsObject.CategoryID != rmcat.CategoryID)
                        {
                            _oExcelWarningClass = new ExcelWarningClass
                            {
                                Message = $"Row {row}: SubCategory {_RawMaterial.SubCategoryName} does not belong to Category {_RawMaterial.CategoryName}."
                            };
                            _lstExcelWarningClass.Add(_oExcelWarningClass);

                            ExcelWarningMsg.AppendLine($"Row {row}: SubCategory {_RawMaterial.SubCategoryName} does not belong to Category {_RawMaterial.CategoryName}.");
                            IsAllValid = false;
                        }
                        else
                        {
                            _oRitemMaster.BelongTo = Convert.ToInt32(SubDetailsObject.SubCategoryID);
                        }

                        if (color != null)
                        {
                            _oRitemMaster.CLID = color.Clid;
                        }
                        else
                        {
                            _oExcelWarningClass = new ExcelWarningClass
                            {
                                Message = $"Row {row} Color  {_RawMaterial.ColorName} not exist."
                            };
                            _lstExcelWarningClass.Add(_oExcelWarningClass);

                            ExcelWarningMsg.AppendLine($"Row {row} Color  {_RawMaterial.ColorName} not exist.");
                            IsAllValid = false;
                        }

                        if (size != null)
                        {
                            _oRitemMaster.SizeID = size.SizeId;
                        }
                        else
                        {
                            _oExcelWarningClass = new ExcelWarningClass
                            {
                                Message = $"Row {row} Size  {_RawMaterial.SizeName} not exist."
                            };
                            _lstExcelWarningClass.Add(_oExcelWarningClass);

                            ExcelWarningMsg.AppendLine($"Row {row} Size  {_RawMaterial.SizeName} not exist.");
                            IsAllValid = false;
                        }

                        if (hsn != null)
                        {
                            _oRitemMaster.HSNId = hsn.HSNId;
                        }
                        else
                        {
                            _oExcelWarningClass = new ExcelWarningClass
                            {
                                Message = $"Row {row} HSN Code  {_RawMaterial.HSNCode} not exist."
                            };
                            _lstExcelWarningClass.Add(_oExcelWarningClass);

                            ExcelWarningMsg.AppendLine($"Row {row} HSN Code  {_RawMaterial.HSNCode} not exist.");
                            IsAllValid = false;
                        }             

                        if (suppunit != null)
                        {
                            _oRitemMaster.Punit = suppunit.Uid;
                        }
                        else
                        {
                            _oExcelWarningClass = new ExcelWarningClass
                            {
                                Message = $"Row {row} Supplier Unit  {_RawMaterial.SuppUnit} not exist."
                            };
                            _lstExcelWarningClass.Add(_oExcelWarningClass);

                            ExcelWarningMsg.AppendLine($"Row {row} Supplier Unit  {_RawMaterial.SuppUnit} not exist.");
                            IsAllValid = false;
                        }

                        if (factoryunit != null)
                        {
                            _oRitemMaster.CostUnit = factoryunit.Uid;
                        }
                        else
                        {
                            _oExcelWarningClass = new ExcelWarningClass
                            {
                                Message = $"Row {row} Factory Unit  {_RawMaterial.FactoryUnit} not exist."
                            };
                            _lstExcelWarningClass.Add(_oExcelWarningClass);

                            ExcelWarningMsg.AppendLine($"Row {row} Cost Unit  {_RawMaterial.SuppUnit} not exist.");
                            IsAllValid = false;
                        }
                        if (gsmdetails != null)
                        {
                            _oRitemMaster.GSM = gsmdetails.GSMId;
                        }
                        else
                        {
                            _oExcelWarningClass = new ExcelWarningClass
                            {
                                Message = $"Row {row} GSM {_RawMaterial.GSM} not exist."
                            };
                            _lstExcelWarningClass.Add(_oExcelWarningClass);

                            ExcelWarningMsg.AppendLine($"Row {row} GSM {_RawMaterial.GSM} not exist.");
                            IsAllValid = false;
                        }


                        _oRitemMaster.Code =  _RawMaterial.RawMaterialCode;// ("RM-" + maxRMSNo);
                        _oRitemMaster.ConversionFactor =1;
                        _oRitemMaster.MinStock = _RawMaterial.MinimumLevel;
                        _oRitemMaster.MaxStock = _RawMaterial.MaximumLevel;
                        _oRitemMaster.Was = _RawMaterial.CostingWast;
                        _oRitemMaster.BomWasPercent = _RawMaterial.BOMWast;
                        _oRitemMaster.MaxWastage = _RawMaterial.MaximumWastage;
                        _oRitemMaster.ActualPurPrice = _RawMaterial.PCSWeight;
                        _oRitemMaster.Description = _RawMaterial.RMDescription;
                        _oRitemMaster.SuppCode = _RawMaterial.SupplierDescription;
                        _oRitemMaster.Title = "-";
                        _oRitemMaster.SessionYear = _RawMaterial.SessionYear;
                        _oRitemMaster.UserId = _RawMaterial.UserId;
                        _oRitemMaster.IsCertificateRequiredForPurchase = 0;
                        _oRitemMaster.CreatedDate = DateTime.Now.Date;
                        _oRitemMaster.RMUpdateOn = DateTime.Now.Date;
                        _oRitemMaster.ItOrCat = 1;
                        _oRitemMaster.Finish = "-";
                        _oRitemMaster.Colour = "-";
                        _oRitemMaster.Shape = "-";
                        _oRitemMaster.NickleFree = "-";
                        _oRitemMaster.SizeName = "-";
                        _oRitemMaster.WireSize = "-";
                        _oRitemMaster.Stone = "-";
                        _oRitemMaster.Dim1 = "-";
                        _oRitemMaster.Dim2 = "";
                        _oRitemMaster.Diameter = "";
                        _oRitemMaster.PickThickness = "-";
                        _oRitemMaster.PucrhasePrice = 0;
                        _oRitemMaster.CostPrice = 0;
                        _oRitemMaster.OpStock = 0;
                        _oRitemMaster.PanningWay = "-";
                        _oRitemMaster.Stucture = "-"; 
                        _oRitemMaster.Washable = "-"; 
                        _oRitemMaster.AverageArea = "-"; 
                        _oRitemMaster.Selection = "-";
                        _oRitemMaster.StrenthTest = "-";
                        _oRitemMaster.Base = "-";
                        _oRitemMaster.DyedSpe = "-"; 
                        _oRitemMaster.EuNorms = "-";
                        _oRitemMaster.MinDeliveryDays = 0;
                        _oRitemMaster.Dnsity = "-";
                        _oRitemMaster.ColorFast = "-";
                        _oRitemMaster.Cloth = "-"; 
                        _oRitemMaster.Metal = "-";
                        _oRitemMaster.Quality = "-";
                        _oRitemMaster.Adhesive = "-";
                        _oRitemMaster.Cartoon = "-";
                        _oRitemMaster.FullName = _RawMaterial.Name;
                        _oRitemMaster.PurchaseType = "";
                        _oRitemMaster.ActualPunit = "";
                        _oRitemMaster.ActualCostUnit = "";  
                        _oRitemMaster.ActualCostPrice = 0;
                        _oRitemMaster.ActualConversionFactor = 0;
                        _oRitemMaster.MonthYear = 0;
                        _oRitemMaster.MaxWastage = 0;
                        _oRitemMaster.Thickness = "-";
                        _oRitemMaster.Design = "";
                        _oRitemMaster.Width = "-";
                        //_oRitemMaster.GSM = 0;
                        _oRitemMaster.RMBrandId = 1;
                        _oRitemMaster.RMReviewStatus = 0;
                        _oRitemMaster.RMReviewOn = DateTime.Now.Date;
                        _oRitemMaster.RMReviewUser = 0;
                        _oRitemMaster.RmCode = maxRMSNo;
                        _oRitemMaster.ActualPunit = "";
                        _lstRitemMaster.Add(_oRitemMaster);
                        RMId++;
                        maxRMSNo++;
                    }
                    aPIPostResponse._lstExcelWarningClass = _lstExcelWarningClass;
                    if (IsAllValid)
                    {
                        _context.RitemMaster.AddRange(_lstRitemMaster);
                        _context.RItemSupp.AddRange(_lstRItemSupp);
                        _context.SaveChanges();
                        aPIPostResponse.DocType = "Raw Material";
                        aPIPostResponse.DocId = _oRitemMaster.RitemId;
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
