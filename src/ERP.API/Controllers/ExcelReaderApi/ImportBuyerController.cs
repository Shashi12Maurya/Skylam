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
    public class ImportBuyerController : Controller
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        public ImportBuyerController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }
        [HttpPost]
        [Route("PostBuyerExcelData")]
        public IActionResult PostBuyerExcelData([FromBody] List<BuyerExcelModel> _BuyerExcelModelList)
        {
            try
            {
                int row = 0;
                bool IsAllValid = true;
                long BuyerId = 0;
                StringBuilder warningMsg = new StringBuilder();
                APIPostResponse _OAPIPostResponse = new APIPostResponse();
                List<BuyerDetails> _BuyerDetailsList = new List<BuyerDetails>();
                BuyerId = GetNewBuyerId();
                if (_BuyerExcelModelList == null)
                {
                    return BadRequest(_OAPIPostResponse);
                }
                foreach (var buyerdetails in _BuyerExcelModelList)
                {
                    row++;
                    BuyerDetails _oBuyerDetails = new BuyerDetails();
                    var BuyerDetailsObject = _context.BuyerDetails.FirstOrDefault(x => x.BuyerCode == buyerdetails.BuyerCode);
                    if(BuyerDetailsObject != null && BuyerDetailsObject.BuyerCode!=null)
                    {
                        warningMsg.AppendLine($"Row {row}: Buyer Code {buyerdetails.BuyerCode} already exist.");
                        IsAllValid = false;
                    }
                    else
                    {
                        _oBuyerDetails.BuyerCode = buyerdetails.BuyerCode;
                    }
                    var CurrencyDetailsObject = _context.CurrencyDetails.FirstOrDefault(x => x.Cname == buyerdetails.Currency);
                    if (CurrencyDetailsObject == null)
                    {
                        warningMsg.AppendLine($"Row {row}: Currency {buyerdetails.Currency} does not exist.");
                        IsAllValid = false;
                    }
                    else
                    {
                        _oBuyerDetails.CurrencyID = CurrencyDetailsObject.Cid;
                    }
                    var CountryDetailsObject = _context.CountryDetails.FirstOrDefault(x => x.CountryName == buyerdetails.CountryName);
                    if (CountryDetailsObject == null)
                    {
                        warningMsg.AppendLine($"Row {row}: Country {buyerdetails.CountryName} does not exist.");
                        IsAllValid = false;
                        continue;
                    }
                    var StateDetailsObject = _context.StateDetails.FirstOrDefault(x => x.StateName == buyerdetails.StateName);
                    if (StateDetailsObject == null)
                    {
                        warningMsg.AppendLine($"Row {row}: State {buyerdetails.StateName} does not exist.");
                        IsAllValid = false;
                    }
                    else if (StateDetailsObject.CountryId != CountryDetailsObject.CountryId)
                    {
                        warningMsg.AppendLine($"Row {row}: State {buyerdetails.StateName} does not belong to Country {buyerdetails.CountryName}.");
                        IsAllValid = false;
                    }
                    else
                    {
                        _oBuyerDetails.CountryId = StateDetailsObject.CountryId;
                        var CityDetailsObject = _context.CityDetails.FirstOrDefault(x => x.CityName == buyerdetails.CityName);
                        if (CityDetailsObject == null)
                        {
                            warningMsg.AppendLine($"Row {row}: City {buyerdetails.CityName} does not exist.");
                        }
                        else if (CityDetailsObject.StateId != StateDetailsObject.StateId)
                        {
                            warningMsg.AppendLine($"Row {row}: City {buyerdetails.CityName} does not belong to State {buyerdetails.StateName}.");
                            IsAllValid = false;
                        }
                        else
                        {
                            _oBuyerDetails.StateId = StateDetailsObject.StateId;
                            _oBuyerDetails.CityId = CityDetailsObject.CityId;
                        }
                    }
                    _oBuyerDetails.BuyerAddress = buyerdetails.BuyerAddress;
                    _oBuyerDetails.BuyerName = buyerdetails.BuyerName;
                    _oBuyerDetails.ContactPerson = buyerdetails.ContactPerson;
                    _oBuyerDetails.BuyerPW = buyerdetails.BuyerPW;
                    _oBuyerDetails.FOB_CIF = buyerdetails.FOB_CIF;
                    _oBuyerDetails.IsActive = buyerdetails.IsActive;
                    _oBuyerDetails.IsAllowLogin = buyerdetails.IsAllowLogin;
                    _oBuyerDetails.IsGeneralBuyer = buyerdetails.IsGeneralBuyer;
                    _oBuyerDetails.LogoPath = buyerdetails.LogoPath;
                    _oBuyerDetails.BuyerUPTTNo = buyerdetails.BuyerUPTTNo;
                    _oBuyerDetails.BuyerId = BuyerId;
                    _oBuyerDetails.BuyerCSTNo = buyerdetails.BuyerCSTNo;
                    _oBuyerDetails.BuyerFaxNo = buyerdetails.BuyerFaxNo;
                    _oBuyerDetails.BuyerPANNo = buyerdetails.BuyerPANNo;
                    _oBuyerDetails.BuyerLocalTAX = buyerdetails.BuyerLocalTAX;
                    _oBuyerDetails.BuyerTINNo = buyerdetails.BuyerTINNo;
                    _oBuyerDetails.BuyerWeb = buyerdetails.BuyerWeb;
                    _oBuyerDetails.BuyerEmail = buyerdetails.BuyerEmail;
                    _oBuyerDetails.BuyerTerms = buyerdetails.BuyerTerms;
                    _oBuyerDetails.BuyerDesc = buyerdetails.BuyerDesc;
                    _oBuyerDetails.UserId = buyerdetails.UserId;
                    _oBuyerDetails.EntryDate = buyerdetails.EntryDate;
                    _oBuyerDetails.Pincode = buyerdetails.Pincode;
                    _oBuyerDetails.SessionYear = buyerdetails.SessionYear;
                    _BuyerDetailsList.Add(_oBuyerDetails);
                    BuyerId++;
                }
                if (IsAllValid)
                {
                    _context.BuyerDetails.AddRange(_BuyerDetailsList);
                    _context.SaveChanges();
                    _OAPIPostResponse.Message = "File Uploaded successfully!!";
                    _OAPIPostResponse.Status = 200;
                    _OAPIPostResponse.DocType = "Buyer";
                    _OAPIPostResponse.DocDate = DateTime.Now.Date;
                    //_OAPIPostResponse.DocId = _oCityDetails.CityId;
                    return Ok(_OAPIPostResponse);
                }
                else
                {
                    _OAPIPostResponse.Message = warningMsg.ToString();
                    _OAPIPostResponse.Status = 400;
                    return BadRequest(_OAPIPostResponse);
                }

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        private long GetNewBuyerId()
        {
            var lastBuyer= _context.BuyerDetails.OrderByDescending(x => x.BuyerId).FirstOrDefault();
            return (lastBuyer?.BuyerId ?? 0) + 1;
        }
    }
}
