using System.Linq;
using Microsoft.AspNetCore.Mvc;
using ERP.DataAccess;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using ERP.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERP.API;
using System.Net.Http;

namespace ERP.Api
{                                                 
    [Route("api/[controller]")]
    public class BuyerController : ControllerBase
    {
        IMemoryCache _memoryCache;
        DBContext _context;
        UserTokenInfo _UserTokenInfo;
        private object transaction;
        private readonly BuyerWebhookService _webhookService;
        public BuyerController(IMemoryCache memoryCache, DBContext context, BuyerWebhookService webhookService)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
            _webhookService = webhookService;
        }

        // GET api/values
        [HttpGet]
        public IQueryable<BuyerDetails> Get()
        {
            return _context.BuyerDetails.AsQueryable();
        }

        [HttpGet]
        [Route("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                return Ok(_context.BuyerDetails.Where(x => x.BuyerId == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetBuyerTypeList")]
        public IActionResult GetBuyerTypeList()
        {
            try
            {
                object buyerType;
                buyerType = _context.BuyerType
                                        .OrderBy(c => c.BuyerTypeId)
                                        .Select(x => new { Id = x.BuyerTypeId, Value = x.BuyerTypeName }).ToList();
                return Ok(buyerType);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpGet]
        [Route("GetCountryList")]
        public IActionResult GetCountryList()
        {
            try
            {
                object countries;
                countries = _context.BuyerCountryDetails
                                        .OrderBy(c => c.BuyerCountryName)
                                        .Select(x => new { Id = x.BuyerCountryId, Value = x.BuyerCountryName }).ToList();
                return Ok(countries);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetStateList/{CountryId}")]
        public IActionResult GetStateList(int Countryid)
        {
            try
            {
                object states;
                states = _context.BuyerStateDetails
                                        .Where(x => x.BuyerCountryId == Countryid)
                                        .OrderBy(c => c.BuyerStateName)
                                        .Select(x => new { Id = x.BuyerStateId, Value = x.BuyerStateName }).ToList();
                return Ok(states);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetCityList/{StateId}")]
        public IActionResult GetCityList(int Stateid)
        {
            try
            {
                object cities;
                cities = _context.BuyerCityDetails
                         .Where(x => x.BuyerStateId == Stateid)
                         .OrderBy(c => c.BuyerCityName)
                         .Select(x => new { Id = x.BuyerCityId, Value = x.BuyerCityName }).ToList();
                return Ok(cities);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //public IActionResult GetListAssignInquiry(string search)
        //{
        //    try
        //    {
        //        var existingTwisting = _context.TblAssignInquiry.Select(x => x.InquiryMasterId).ToList();


        //        if (string.IsNullOrEmpty(search))
        //            return Ok(_context.ViewInquiryList.Where(x => !existingTwisting.Contains(x.InquiryMasterID)).OrderByDescending(x => x.InquiryMasterID));
        //        else
        //            return Ok(_context.ViewInquiryList
        //                .Where(x => x.SourceOfInquiry.Contains(search) && !existingTwisting.Contains(x.InquiryMasterID))
        //                .OrderByDescending(x => x.InquiryMasterID));
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        [HttpGet]
        [Route("GetBuyerList")]
        public IActionResult GetBuyerList(string search)
        {
            try
            {
                //_UserTokenInfo = TokenHelper.GetUserTokenInfo(HttpContext);
                //var BranchIds = _context.UserBranch.Where(x => x.UserId == _UserTokenInfo.UserID).Select(x => x.BranchID).ToList();
                //var BuyerIds = _context.BuyerBranch.Where(x => BranchIds.Contains(x.BranchID)).Select(x => x.BuyerId).ToList();
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.ViewBuyerDetails.OrderByDescending(x => x.BuyerId));
                else
                    return Ok(_context.ViewBuyerDetails
                        .Where(x => x.BuyerCode.Contains(search) || x.BuyerName.Contains(search) || x.ContactPerson.Contains(search) || x.BuyerAddress.Contains(search) || x.BuyerCityName.Contains(search) || x.BuyerEmail.Contains(search) || x.BuyerPhoneNo.Contains(search) || x.BuyerMobileNo.Contains(search))
                        .OrderByDescending(x => x.BuyerId));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewBuyerId")]
        public IActionResult GetNewBuyerId()
        {
            try
            {
                long BuyerId = 0;
                var lastBuyer = _context.BuyerDetails.OrderBy(x => x.BuyerId).LastOrDefault();
                BuyerId = (lastBuyer == null ? 0 : lastBuyer.BuyerId) + 1;
                return Ok(BuyerId);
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
                var existingBuyer = _context.BuyerDetails.Where(x => x.BuyerName == value).FirstOrDefault<BuyerDetails>();
                if (existingBuyer != null)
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
        public IActionResult Post([FromBody] BuyerDetails value)
        {
            try
            {
                long BuyerId = 0;
                BuyerDetails _oBuyerDetails = new BuyerDetails();
                _oBuyerDetails = _context.BuyerDetails.OrderBy(x => x.BuyerId).LastOrDefault();
                BuyerId = (_oBuyerDetails == null ? 0 : _oBuyerDetails.BuyerId) + 1;
                value.BuyerId = BuyerId;

                _context.BuyerDetails.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //[HttpPut]
        //public IActionResult Put([FromBody] BuyerDetails value)
        [HttpPut]
        public async Task<IActionResult> Put([FromBody] BuyerDetails value)
        {
            try
            {
                var existingBuyer = _context.BuyerDetails
                       .Where(x => x.BuyerId == value.BuyerId)
                       .Include(x => x.BuyerConsigneeDetails)
                       .Include(x => x.BuyerBranch)
                       .SingleOrDefault();

                if (existingBuyer != null)
                {
                    // Update parent
                    //_context.Entry(existingbuyerconsignee).CurrentValues.SetValues(value);
                    existingBuyer.BuyerName = value.BuyerName;
                    existingBuyer.BuyerCode = value.BuyerCode;
                    existingBuyer.ContactPerson = value.ContactPerson;
                    existingBuyer.BuyerCode = value.BuyerCode;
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
                    existingBuyer.BuyerDesc = value.BuyerDesc;
                    existingBuyer.BlackListed = value.BlackListed;
                    existingBuyer.BuyerUserID = value.BuyerUserID;
                    if (value.LogoPath != null)
                    {
                        existingBuyer.LogoPath = value.LogoPath;
                    }
                    existingBuyer.BuyerAddress = value.BuyerAddress;
                    existingBuyer.SalesPersonId = value.SalesPersonId;
                    existingBuyer.BuyerTypeId = value.BuyerTypeId;
                    _context.BuyerDetails.Update(existingBuyer);
                    _context.SaveChanges();

                    var result = await _webhookService.UpdateBuyerToAllFactoriesAsync(existingBuyer);

                    //return Ok(result ? "Record Saved and Transferred" : "Record Saved but Transfer Failed");
                    return Ok(result ? "Record Updated but Transfer Failed" : "Record Updated and Transferred");
                }
                return Ok("Record Updated");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpDelete]
        [Route("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var existingBuyer = _context.BuyerDetails.Where(x => x.BuyerId == id).Include(x => x.BuyerConsigneeDetails).Include(x => x.BuyerBranch).FirstOrDefault<BuyerDetails>();
                if (existingBuyer != null)
                {
                    _context.BuyerDetails.RemoveRange(existingBuyer);
                    _context.SaveChanges();
                    return Ok("Record Deleted");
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
        // Use In PO
        //[HttpGet]
        //[Route("BuyerList")]
        //public IActionResult BuyerList()
        //{
        //    try
        //    {
        //        object Buyers;
        //        Buyers = _context.BuyerDetails
        //                            .OrderBy(c => c.BuyerCode)
        //                            .Select(x => new { Id = x.BuyerId, Value = x.BuyerCode }).ToList();
        //        return Ok(Buyers);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}
        [HttpGet]
        [Route("GetBuyerNameList")]
        public IActionResult GetBuyerNameList()
        {
            try
            {
                object buyer;
                buyer = _context.ViewBuyerDetails
                                        .OrderBy(c => c.BuyerName)
                                        .Select(x => new { Id = x.BuyerId, Value = x.BuyerName + " - " + x.BuyerCityName }).ToList();
                return Ok(buyer);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        //[HttpGet]
        //[Route("GetBuyerList")]
        //public IActionResult GetBuyerList()
        //{
        //    try
        //    {
        //        object buyer;
        //        buyer = _context.ViewBuyerDetails
        //                                .OrderBy(c => c.BuyerName)
        //                                .Select(x => new { Id = x.BuyerId, Value = x.BuyerName + " - " + x.BuyerCityName }).ToList();
        //        return Ok(buyer);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}

        //Use In PI
        //Use In Invoice
        [HttpGet]
        [Route("GetBuyerDetails/{buyerid}")]
        public IActionResult GetBuyerDetails(long buyerid)
        {
            try
            {
                object buyer;
                buyer = _context.ViewBuyerDetails.Where(x => x.BuyerId == buyerid).OrderBy(x => x.BuyerId).FirstOrDefault();
                return Ok(buyer);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewBuyerConsigneeId")]
        public IActionResult GetNewBuyerConsigneeId()
        {
            try
            {
                long BuyerConsigneeId = 0;
                var lastconsignee = _context.BuyerConsigneeDetails.OrderBy(x => x.BuyerConsigneeId).LastOrDefault();
                BuyerConsigneeId = (lastconsignee == null ? 0 : lastconsignee.BuyerConsigneeId) + 1;
                return Ok(BuyerConsigneeId);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetBuyerConsignee/{buyerid}")]
        public ActionResult GetBuyerConsignee(long buyerid)
        {
            try
            {
                var obj = _context.BuyerConsigneeDetails.Where(x => x.BuyerId == buyerid).AsQueryable();
                return Ok(obj);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetBuyerBank/{id}")]
        public IActionResult GetBuyerBank(long id)
        {
            try
            {
                var buyerbank = _context.ViewBuyerBank
                                        .Where(x => x.BuyerId == id)
                                        .OrderBy(x => x.BuyerBankId);
                return Ok(buyerbank);

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpPost]
        [Route("PostBuyerBank")]
        public IActionResult PostBuyerBank([FromBody] BuyerBankDetails value)
        {
            try
            {
                _context.BuyerBankDetails.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetNewBuyerBankId")]
        public IActionResult GetNewBuyerBankId()
        {
            try
            {
                long BuyerbankId = 0;
                var lastBuyer = _context.BuyerBankDetails.OrderBy(x => x.BuyerBankId).LastOrDefault();
                BuyerbankId = (lastBuyer == null ? 0 : lastBuyer.BuyerBankId) + 1;
                return Ok(BuyerbankId);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpDelete]
        [Route("DeleteBuyerBank/{id}")]
        public IActionResult DeleteBuyerBank(int id)
        {
            try
            {
                var existingBuyerbank = _context.BuyerBankDetails.Where(x => x.BuyerBankId == id).FirstOrDefault<BuyerBankDetails>();
                if (existingBuyerbank != null)
                {
                    _context.BuyerBankDetails.Remove(existingBuyerbank);
                    _context.SaveChanges();
                    return Ok("Record Deleted");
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
        [Route("BuyerConsigneePrint/{id}")]
        public IActionResult BuyerConsigneePrint(long id)
        {
            try
            {
                var buyerbank = _context.ViewBuyerConsignee
                                        .Where(x => x.BuyerId == id)
                                        .OrderBy(x => x.BuyerConsigneeId);
                return Ok(buyerbank);

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        #region Buyer Instruction
        [HttpPost]
        [Route("PostBuyerInstruction")]
        public IActionResult PostBuyerInstruction([FromBody] BuyerInstruction value)
        {
            try
            {
                long BuyerInstructionId = 0;
                var lastBuyerInstruction = _context.BuyerInstruction.OrderBy(x => x.BuyerInstructionId).LastOrDefault();
                BuyerInstructionId = (lastBuyerInstruction == null ? 0 : lastBuyerInstruction.BuyerInstructionId) + 1;
                value.BuyerInstructionId = BuyerInstructionId;
                _context.BuyerInstruction.Add(value);
                _context.SaveChanges();
                return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        [Route("GetBuyerInstructionList")]
        public IActionResult GetBuyerInstructionList([FromBody] BuyerInstructionSearch BI)
        {
            try
            {
                IQueryable<ViewBuyerInstruction> query = _context.ViewBuyerInstruction;

                if (BI.BuyerId > 0)
                    query = query.Where(x => x.buyerId == BI.BuyerId);

                if (!string.IsNullOrEmpty(BI.Instruction))
                    query = query.Where(x => x.Instruction.Contains(BI.Instruction));

                //1 All Status , 2 Active Status, 3 Inactive Status
                if (BI.StatusId == 2)
                    query = query.Where(x => x.ActiveStatus == 1); // Active Status
                else if (BI.StatusId == 3)
                    query = query.Where(x => x.ActiveStatus == 0); //Inactive Status

                query = query.OrderByDescending(x => x.ActiveStatus).ThenByDescending(x => x.buyerId);

                var record = query.ToList();
                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPut]
        [Route("PutBuyerInstruction")]
        public IActionResult PutBuyerInstruction([FromBody] BuyerInstruction value)
        {
            try
            {
                var existingBuyerInstruction = _context.BuyerInstruction
                       .Where(x => x.BuyerInstructionId == value.BuyerInstructionId)
                       .SingleOrDefault();

                if (existingBuyerInstruction != null)
                {
                    existingBuyerInstruction.buyerId = value.buyerId;
                    existingBuyerInstruction.Instruction = value.Instruction;
                    existingBuyerInstruction.ApplyDate = value.ApplyDate;
                    existingBuyerInstruction.InstructionRefrence = value.InstructionRefrence;

                    if (value.InstructionDocument != null)
                    {
                        existingBuyerInstruction.InstructionDocument = value.InstructionDocument;
                    }

                    _context.BuyerInstruction.Update(existingBuyerInstruction);
                    _context.SaveChanges();
                }
                return Ok("Record Updated");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetBuyerInstruction/{id}")]
        public IActionResult GetBuyerInstruction(int id)
        {
            try
            {
                return Ok(_context.BuyerInstruction.Where(x => x.BuyerInstructionId == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpDelete]
        [Route("DeleteBuyerInstruction/{id}")]
        public IActionResult DeleteBuyerInstruction(int id)
        {
            try
            {
                var existingBuyerInstruction = _context.BuyerInstruction.Where(x => x.BuyerInstructionId == id).FirstOrDefault<BuyerInstruction>();
                if (existingBuyerInstruction != null)
                {
                    _context.BuyerInstruction.Remove(existingBuyerInstruction);
                    _context.SaveChanges();
                    return Ok("Record Deleted");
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
        [Route("PutActiveStatus/{BuyerInstructionId}")]
        public IActionResult PutActiveStatus(long BuyerInstructionId)
        {
            try
            {
                var existingBuyerInstruction = _context.BuyerInstruction.Find(BuyerInstructionId);
                if (existingBuyerInstruction.ActiveStatus == 0)
                {
                    existingBuyerInstruction.ActiveStatus = 1;
                }
                else
                {
                    existingBuyerInstruction.ActiveStatus = 0;
                }
                _context.BuyerInstruction.Update(existingBuyerInstruction);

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
        [Route("GetBuyerBranchDetails/{id}")]
        public IActionResult GetBuyerBranchDetails(long id)
        {
            try
            {
                List<BuyerBranch> result = new List<BuyerBranch>();
                result = _context.BuyerBranch.Where(x => x.BuyerId == id).OrderBy(x => x.BranchID).ToList();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        #endregion

        [Route("GetBuyerValue/{buyerid}")]
        public IActionResult GetBuyerValue(long buyerid)
        {
            try
            {
                object buyer;
                buyer = _context.ViewBuyerDetails.Where(x => x.BuyerId == buyerid).SingleOrDefault();
                return Ok(buyer);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //[HttpGet]
        //[Route("GetBuyerCodeList")]
        //public IActionResult GetBuyerCodeList()
        //{
        //    try
        //    {

        //        object buyer;
        //        buyer = _context.BuyerDetails
        //                                .OrderBy(c => c.BuyerCode)
        //                                .Select(x => new { Id = x.BuyerId, Value = x.BuyerCode }).ToList();
        //        return Ok(buyer);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}
        [HttpGet]
        [Route("GetBuyerCodeList")]
        public IActionResult GetBuyerCodeList()
        {
            try
            {
                _UserTokenInfo = TokenHelper.GetUserTokenInfo(HttpContext);
                var BranchIds = _context.UserBranch.Where(x => x.UserId == _UserTokenInfo.UserID).Select(x => x.BranchID).ToList();
                var BuyerIds = _context.BuyerBranch.Where(x => BranchIds.Contains(x.BranchID)).Select(x => x.BuyerId).ToList();
                object Buyers;
                Buyers = _context.BuyerDetails.Where(x => BuyerIds.Contains(x.BuyerId))
                                .OrderBy(x => x.BuyerCode)
                                .Select(x => new { Id = x.BuyerId, Value = x.BuyerCode })
                                .ToList();
                return Ok(Buyers);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
        [HttpGet]
        [Route("BuyerList")]
        public IActionResult fillBuyer()
        {
            try
            {
                object buyerDetails;
                buyerDetails = _context.BuyerDetails.OrderBy(c => c.BuyerCode).Select(x => new { Id = x.BuyerId, Value = x.BuyerCode + " @ " + x.BuyerName }).ToList();
                return Ok(buyerDetails);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }


        [HttpPost]
        [Route("SaveApprovedStatus")]
        public async Task<IActionResult> SaveApprovedStatus([FromBody] BuyerApprovalDetails value)
        {
            try
            {
                long BuyerApprovalId = 0;
                BuyerApprovalDetails _otblSaleOrderApproval = new BuyerApprovalDetails();
                _otblSaleOrderApproval = _context.BuyerApprovalDetails.OrderBy(x => x.BuyerApprovalId).LastOrDefault();
                BuyerApprovalId = (_otblSaleOrderApproval == null ? 0 : _otblSaleOrderApproval.BuyerApprovalId) + 1;
                value.BuyerApprovalId = BuyerApprovalId;
                _context.BuyerApprovalDetails.Add(value);
                _context.SaveChanges();

                BuyerDetails _oBuyerDetails = new BuyerDetails();
                _oBuyerDetails = _context.BuyerDetails.FirstOrDefault(x => x.BuyerId == value.BuyerId);
                // Call the Webhook Service
                var result = await _webhookService.SendBuyerToAllFactoriesAsync(_oBuyerDetails);
                var approvalresult = await _webhookService.SendBuyerApprovalToAllFactoriesAsync(value);
                //return Ok(result ? "Record Saved and Transferred" : "Record Saved but Transfer Failed");
                return Ok(result && approvalresult ? "Record Saved but Transfer Failed" :"Record Saved and Transferred");

                //return Ok("Record Save");
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("BuyerListForApproval")]
        public IActionResult BuyerListForApproval()
        {
            try
            {
                List<ViewBuyerApprovalDetails> _lstViewBuyerApprovalDetails = new List<ViewBuyerApprovalDetails>();
                _lstViewBuyerApprovalDetails = _context.ViewBuyerApprovalDetails.Where(x => x.IsApproved == 0)
                                        .OrderByDescending(x => x.BuyerId).ToList();
                return Ok(_lstViewBuyerApprovalDetails);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetBuyerListForMerging")]
        public IActionResult GetBuyerListForMerging(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.BuyerDetails.OrderByDescending(x => x.BuyerId));
                else
                    return Ok(_context.BuyerDetails
                        .Where(x => x.BuyerCode.Contains(search) || x.BuyerName.Contains(search) || x.ContactPerson.Contains(search) || x.BuyerAddress.Contains(search) || x.BuyerEmail.Contains(search) || x.BuyerPhoneNo.Contains(search) || x.BuyerMobileNo.Contains(search))
                        .OrderByDescending(x => x.BuyerId));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        //[HttpGet]
        //[Route("MergeBuyer/{BuyerFromId}/{BuyerToId}")]
        //public IActionResult MergeBuyer(long BuyerFromId, long BuyerToId)
        //{
        //    try
        //    {
        //        var existingrecord = _context.BuyerDetails
        //            .Where(x =>x.BuyerId ==  BuyerToId).OrderBy(x => x.BuyerId).FirstOrDefault();
        //        if (existingrecord != null)
        //        {
        //            var dispatchbuyerids = _context.DispatchMaster.Where(x => x.BuyerId == BuyerToId).ToList();
        //            dispatchbuyerids.ForEach(x => x.BuyerId = BuyerFromId);

        //            var orderbuyerids = _context.SaleOrderMaster.Where(x => x.BuyerId == BuyerToId).ToList();
        //            orderbuyerids.ForEach(x => x.BuyerId = BuyerFromId);

        //            _context.DispatchMaster.UpdateRange(dispatchbuyerids);
        //            _context.SaleOrderMaster.UpdateRange(orderbuyerids);
        //            _context.BuyerDetails.Remove(existingrecord);

        //            _context.SaveChanges();
        //            return Ok("Record Merge Successfully");
        //        }
        //        return Ok(existingrecord);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Ok(ex.InnerException);
        //    }
        //}



        [HttpGet]
        [Route("MergeBuyer/{BuyerFromId}/{BuyerToId}")]
        public async Task<IActionResult> MergeBuyer(long BuyerFromId, long BuyerToId)
        {
            try
            {
                //BuyerToId meand large Id
                var existingrecord = _context.BuyerDetails
                    .Where(x => x.BuyerId == BuyerToId)
                    .OrderBy(x => x.BuyerId)
                    .FirstOrDefault();

                if (existingrecord != null)
                {
                    // Call APIs for updating Dispatch and Order entries
                    using (var client = new HttpClient())
                    {
                        //var baseUrl = "http://localhost:22502/api/Buyer";
                        var baseUrl = "http://103.205.66.8:81/skydecorapi/api/Buyer";

                        // Call MergeOrderEntries API
                        var orderResponse = await client.GetAsync($"{baseUrl}/MergeOrderEntries/{BuyerFromId}/{BuyerToId}");
                        if (!orderResponse.IsSuccessStatusCode)
                            return BadRequest("Failed to update order records.");
                    }

                    // Remove the BuyerToId record
                    _context.BuyerDetails.Remove(existingrecord);
                    _context.SaveChanges();
                    return Ok("Record Merged Successfully");
                }
                return NotFound("BuyerToId not found.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }


        [HttpGet]
        [Route("MergeOrderEntries/{BuyerFromId}/{BuyerToId}")]
        public IActionResult MergeOrderEntries(long BuyerFromId, long BuyerToId)
        {
            try
            {
                var orderbuyerids = _context.SaleOrderMaster
                    .Where(x => x.BuyerId == BuyerToId)
                    .ToList();

                if (orderbuyerids.Any())
                {
                    orderbuyerids.ForEach(x => x.BuyerId = BuyerFromId);
                    _context.SaleOrderMaster.UpdateRange(orderbuyerids);
                    _context.SaveChanges();
                    //return Ok("Order records updated successfully.");
                }

                var dispatchbuyerids = _context.DispatchMaster
           .Where(x => x.BuyerId == BuyerToId)
           .ToList();

                if (dispatchbuyerids.Any())
                {
                    dispatchbuyerids.ForEach(x => x.BuyerId = BuyerFromId);
                    _context.DispatchMaster.UpdateRange(dispatchbuyerids);
                    _context.SaveChanges();
                    //return Ok("Dispatch records updated successfully.");
                }

                using var transaction = _context.Database.BeginTransaction();
                var buyeridforupdate = _context.BuyerDetails.Where(x => x.BuyerId == BuyerToId).FirstOrDefault();
                if (buyeridforupdate != null)
                {
                    _context.Database.ExecuteSqlRaw("UPDATE BuyerDetails SET BuyerId = {0} WHERE BuyerId = {1}", BuyerFromId, BuyerToId);
                    //buyeridforupdate.BuyerId = BuyerFromId;
                    //_context.BuyerDetails.Update(buyeridforupdate);
                    //_context.SaveChanges();
                    //return Ok("Buyer Id records updated successfully.");
                }
                transaction.Commit();
                return Ok("Merging Complete");
                //return NotFound("No order records found for BuyerToId.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
