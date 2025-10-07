using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.API.Controllers.Buyer
{
    [Route("api/[controller]")]
    public class BuyerForWebhookController : ControllerBase
    {
        DBContext _context;
        public BuyerForWebhookController( DBContext context)
        {
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }

        [HttpPost]
        public IActionResult Post([FromBody] BuyerDetails value)
        {
            try
            {
                _context.BuyerDetails.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("UpdateBuyer")]
        public IActionResult UpdateBuyer([FromBody] BuyerDetails value)
        {
            try
            {
                var existingBuyer = _context.BuyerDetails.Where(x => x.BuyerId == value.BuyerId).SingleOrDefault();
                if (existingBuyer != null)
                {
                    existingBuyer.BuyerCode = value.BuyerCode;
                    existingBuyer.BuyerName = value.BuyerName;
                    existingBuyer.ContactPerson = value.ContactPerson;
                    existingBuyer.BuyerAddress = value.BuyerAddress;
                    existingBuyer.CountryId = value.CountryId;
                    existingBuyer.StateId = value.StateId;
                    existingBuyer.CityId = value.CityId;
                    existingBuyer.Pincode = value.Pincode;
                    existingBuyer.BuyerPhoneNo = value.BuyerPhoneNo;
                    existingBuyer.BuyerMobileNo = value.BuyerMobileNo;
                    existingBuyer.BuyerFaxNo = value.BuyerFaxNo;
                    existingBuyer.BuyerEmail = value.BuyerEmail;
                    existingBuyer.BuyerWeb = value.BuyerWeb;
                    existingBuyer.BuyerPANNo = value.BuyerPANNo;
                    existingBuyer.BuyerUPTTNo = value.BuyerUPTTNo;
                    existingBuyer.BuyerTerms = value.BuyerTerms;
                    existingBuyer.BuyerUserID = value.BuyerUserID;
                    if (value.LogoPath != null)
                    {
                        existingBuyer.LogoPath = value.LogoPath;
                    }                    
                    _context.BuyerDetails.Update(existingBuyer);
                    _context.SaveChanges();
                }
                return Ok("Record Updated");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("BuyerApproval")]
        public IActionResult BuyerApproval([FromBody] BuyerApprovalDetails value)
        {
            try
            {
                _context.BuyerApprovalDetails.Add(value);
                _context.SaveChanges();
                return Ok("Buyer Approved Succesfully!");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

    }
}
