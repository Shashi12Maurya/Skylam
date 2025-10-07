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
    public class ImportSupplierController : Controller
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        public ImportSupplierController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }
        [HttpPost]
        [Route("PostSupplierExcel")]
        public IActionResult PostSupplierExcel([FromBody] List<SupplierExcelModel> _SupplierExcelModelList)
        {
            try
            {
                int row = 0;
                bool IsAllValid = true;
                long SupplierId = 0;
                StringBuilder ExcelWarningMsg = new StringBuilder();
                APIPostResponse _OAPIPostResponse = new APIPostResponse();

                if (_SupplierExcelModelList == null || _SupplierExcelModelList.Count() <= 0)
                {
                    ExcelWarningMsg.AppendLine("No record in excel to upload. Please check file");
                    _OAPIPostResponse.Message = ExcelWarningMsg.ToString();
                    _OAPIPostResponse.Status = 400;
                    _OAPIPostResponse.DocType = "Supplier";
                    _OAPIPostResponse.DocDate = DateTime.Now.Date;
                    return BadRequest(_OAPIPostResponse);
                }

                List<SupplierDetails> _SupplierDetailsList = new List<SupplierDetails>();
                SupplierId = GetNewSupplierId();
                if (_SupplierExcelModelList == null)
                {
                    return BadRequest(_OAPIPostResponse);
                }
                foreach (var supplierdetails in _SupplierExcelModelList)
                {
                    row++;
                    SupplierDetails _oSupplierDetails = new SupplierDetails();
                    var CurrencyDetailsObject = _context.CurrencyDetails.FirstOrDefault(x => x.Cname == supplierdetails.Currency);
                    if (CurrencyDetailsObject == null)
                    {
                        ExcelWarningMsg.AppendLine($"Row {row}: Currency {supplierdetails.Currency} does not exist.");
                        IsAllValid = false;
                    }
                    var CountryDetailsObject = _context.CountryDetails.FirstOrDefault(x => x.CountryName == supplierdetails.CountryName);
                    if (CountryDetailsObject == null)
                    {
                        ExcelWarningMsg.AppendLine($"Row {row}: Country {supplierdetails.CountryName} does not exist.");
                        IsAllValid = false;
                        continue;
                    }
                    var StateDetailsObject = _context.StateDetails.FirstOrDefault(x => x.StateName == supplierdetails.StateName);
                    if (StateDetailsObject == null)
                    {
                        ExcelWarningMsg.AppendLine($"Row {row}: State {supplierdetails.StateName} does not exist.");
                        IsAllValid = false;
                    }
                    else if (StateDetailsObject.CountryId != CountryDetailsObject.CountryId)
                    {
                        ExcelWarningMsg.AppendLine($"Row {row}: State {supplierdetails.StateName} does not belong to Country {supplierdetails.CountryName}.");
                        IsAllValid = false;
                    }
                    else
                    {
                        _oSupplierDetails.CountryId = StateDetailsObject.CountryId;
                        var CityDetailsObject = _context.CityDetails.FirstOrDefault(x => x.CityName == supplierdetails.CityName);
                        if (CityDetailsObject == null)
                        {
                            ExcelWarningMsg.AppendLine($"Row {row}: City {supplierdetails.CityName} does not exist.");
                        }
                        else if (CityDetailsObject.StateId != StateDetailsObject.StateId)
                        {
                            ExcelWarningMsg.AppendLine($"Row {row}: City {supplierdetails.CityName} does not belong to State {supplierdetails.StateName}.");
                            IsAllValid = false;
                        }
                        else
                        {
                            _oSupplierDetails.StateId = StateDetailsObject.StateId;
                            _oSupplierDetails.CityId = CityDetailsObject.CityId;
                            _oSupplierDetails.CurrencyID = CurrencyDetailsObject.Cid;
                        }
                    }
                    _oSupplierDetails.SupplierFaxNo = supplierdetails.SupplierFaxNo;
                    _oSupplierDetails.GSTN = supplierdetails.GSTN;
                    _oSupplierDetails.SupplierUPTTNo = supplierdetails.SupplierUPTTNo;
                    _oSupplierDetails.SupplierTINNo = supplierdetails.SupplierTINNo;
                    _oSupplierDetails.SupplierTerms = supplierdetails.SupplierTerms;
                    _oSupplierDetails.SupplierEmail = supplierdetails.SupplierEmail;
                    _oSupplierDetails.SupplierWeb = supplierdetails.SupplierWeb;
                    _oSupplierDetails.SupplierDesc = supplierdetails.SupplierDesc;
                    _oSupplierDetails.SupplierLocalTAX = supplierdetails.SupplierLocalTAX;
                    _oSupplierDetails.SupplierCSTNo = supplierdetails.SupplierCSTNo;
                    _oSupplierDetails.SupplierPANNo = supplierdetails.SupplierPANNo;
                    _oSupplierDetails.SupplierName = supplierdetails.SupplierName;
                    _oSupplierDetails.SupplierCode = SupplierId.ToString();
                    _oSupplierDetails.SupplierId = SupplierId;
                    _oSupplierDetails.ContactPerson = supplierdetails.ContactPerson;
                    _oSupplierDetails.SupplierAddress = supplierdetails.SupplierAddress;
                    _oSupplierDetails.Pincode = supplierdetails.Pincode;
                    _oSupplierDetails.SupplierPhoneNo = supplierdetails.SupplierPhoneNo;
                    _oSupplierDetails.SupplierMobileNo = supplierdetails.SupplierMobileNo;
                    _oSupplierDetails.UserId = supplierdetails.UserId;
                    _oSupplierDetails.EntryDate = supplierdetails.EntryDate;
                    _oSupplierDetails.SessionYear = supplierdetails.SessionYear;
                    _oSupplierDetails.BlackListed = supplierdetails.BlackListed;
                    _oSupplierDetails.PType = supplierdetails.PType;
                    _SupplierDetailsList.Add(_oSupplierDetails);
                    SupplierId++;
                }
                if (IsAllValid)
                {
                    _context.SupplierDetails.AddRange(_SupplierDetailsList);
                    _context.SaveChanges();
                    _OAPIPostResponse.Message = "File Uploaded successfully!!";
                    _OAPIPostResponse.Status = 200;
                    _OAPIPostResponse.DocType = "Supplier";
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
        private long GetNewSupplierId()
        {
            var lastSupplier = _context.SupplierDetails.OrderByDescending(x => x.SupplierId).FirstOrDefault();
            return (lastSupplier?.SupplierId ?? 0) + 1;
        }
    }
}
