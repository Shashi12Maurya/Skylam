using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.Extensions.Caching.Memory;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace ERP.API.Controllers.POTransit
{
    [Route("api/[controller]")]
    public class POImportController : ControllerBase
    {
        DBContext _context;
        IMemoryCache _memoryCache;

        public POImportController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
        }

        [HttpGet]
        [Route("CheckInvoiceNo")]
        public IActionResult CheckInvoiceNo(string InvoiceNo)
        {
            try
            {
                var existingCheckinvoiceNo = _context.ImportFormMaster.Where(x => x.InvoiceNo == InvoiceNo).FirstOrDefault<ImportFormMaster>();
                if (existingCheckinvoiceNo != null)
                    return Ok(1);
                else
                    return Ok(0);

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetImportFormList/{id}")]
        public IActionResult GetImportFormList(long id)
        {
            try
            {
                var record = _context.ViewImportFormList.Where(x => x.ImportFormMasterID == id).OrderBy(x => x.ImportFormMasterID).ToList();
                return Ok(record);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpDelete]
        [Route("DeleteImportForm/{id}")]
        public IActionResult DeleteImportForm(int id)
        {
            try
            {
                var existingimportform = _context.ImportFormMaster.Where(x => x.ImportFormMasterID == id).Include(x => x.ImportFormChild).ToList();
                if (existingimportform != null)
                {
                    _context.ImportFormMaster.RemoveRange(existingimportform);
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
        [HttpPost]
        [Route("GetImportMasterList")]
        public IActionResult GetImportMasterList([FromBody] POSearch obj)
        {
            try
            {
                IQueryable<ViewImportForm> query = _context.ViewImportForm;

                if (!string.IsNullOrEmpty(obj.InvoiceNo))
                    query = query.Where(x => x.InvoiceNo.Contains(obj.InvoiceNo));

                if (!string.IsNullOrEmpty(obj.BillOfEntryNo))
                    query = query.Where(x => x.BillOfEntryNo.Contains(obj.BillOfEntryNo));

                if (!string.IsNullOrEmpty(obj.CName))
                    query = query.Where(x => x.CName.Contains(obj.CName));

                if (obj.Conversion > 0)

                    query = query.Where(x => x.Conversion == (obj.Conversion));
                if (obj.ChkInvoiceDateFromInt == 1 && obj.ChkInvoiceDateToInt == 1)
                    query = query.Where(x => x.InvoiceDate >= (obj.InvoiceDateFrom) && x.InvoiceDate <= obj.InvoiceDateTo);
                if (obj.ChkInvoiceDateFromInt == 1 && obj.ChkInvoiceDateToInt == 0)
                    query = query.Where(x => x.InvoiceDate == (obj.InvoiceDateFrom));

                if (obj.ChkBillOfEntryDateFromInt == 1 && obj.ChkBillOfEntryDateToInt == 1)
                    query = query.Where(x => x.BillOfEntryDate >= (obj.BillOfEntryDateFrom) && x.BillOfEntryDate <= obj.BillOfEntryDateTo);
                if (obj.ChkBillOfEntryDateFromInt == 1 && obj.ChkBillOfEntryDateToInt == 0)
                    query = query.Where(x => x.BillOfEntryDate == (obj.BillOfEntryDateFrom));
                query = query.OrderBy(x => x.ImportFormMasterID);
                int pageSize = obj.length != null ? Convert.ToInt32(obj.length) : 0;
                int skip = obj.start != null ? Convert.ToInt32(obj.start) : 0;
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
        [Route("GetMultiPOChildRecord")]
        public IActionResult GetMultiPOChildRecord(long[] poids)
        {
            try
            {
                var pochildrecord = _context.ViewPOForImport.Where(x => poids.Contains(x.POID)).OrderBy(x => x.POChildID).ToList();
                return Ok(pochildrecord);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpGet]
        [Route("GetPONoList/{suppid}")]
        public IActionResult GetPONoList(long suppid)
        {
            try
            {
                object PoNoList;
                PoNoList = _context.ViewPOForImport.Where(x => x.SID == suppid)
                                         .OrderBy(x => x.POID)
                                         .Select(x => new { Id = x.POID, Value = x.PONO }).Distinct().ToList();
                return Ok(PoNoList);

            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        [HttpPost]
        [Route("PostImportForm")]
        public IActionResult PostImportForm([FromBody] ImportFormMaster value)
        {
            try
            {
                APIPostResponse aPIPostResponse = new APIPostResponse();
                long ImportFormMasterId = 0;
                ImportFormMaster _oImportFormMaster = new ImportFormMaster();
                _oImportFormMaster = _context.ImportFormMaster.OrderBy(x => x.ImportFormMasterID).LastOrDefault();
                ImportFormMasterId = (_oImportFormMaster == null ? 0 : _oImportFormMaster.ImportFormMasterID) + 1;
                value.ImportFormMasterID = ImportFormMasterId;

                long ImportFormChildId;
                ImportFormChild _oImportFormChild = new ImportFormChild();
                _oImportFormChild = _context.ImportFormChild.OrderBy(x => x.ImportFormChildID).LastOrDefault();
                ImportFormChildId = (_oImportFormChild == null ? 0 : _oImportFormChild.ImportFormChildID) + 1;
                foreach (var onerow in value.ImportFormChild)
                {
                    onerow.ImportFormChildID = ImportFormChildId;
                    ImportFormChildId++;
                }
                _context.ImportFormMaster.Add(value);
                _context.SaveChanges();
                aPIPostResponse.DocType = "ImportForm";
                aPIPostResponse.DocId = ImportFormMasterId;
                aPIPostResponse.Status = 200;
                aPIPostResponse.DocDate = value.InvoiceDate;
                aPIPostResponse.Message = "Record Save";
                return Ok(aPIPostResponse);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
