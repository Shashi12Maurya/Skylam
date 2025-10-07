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
    public class ImportOPStockController : Controller
    {

        IMemoryCache _memoryCache;
        DBContext _context;
        public ImportOPStockController(IMemoryCache memoryCache, DBContext context)
        {
            _memoryCache = memoryCache;
            _context = context;
            _context.Database.SetCommandTimeout(360);
        }
        [HttpPost]
        [Route("PostOPStockExcel")]
        public IActionResult PostOPStockExcel([FromBody] List<OPStockExcelModel> _lstOPStockExcelModel)
        {
            try
            {
                int row = 0;
                bool IsAllValid = true;
                long OPStockId = 0;
                StringBuilder ExcelWarningMsg = new StringBuilder();
                APIPostResponse _OAPIPostResponse = new APIPostResponse();

                if (_lstOPStockExcelModel == null || _lstOPStockExcelModel.Count() <= 0)
                {
                    ExcelWarningMsg.AppendLine("No record in excel to upload. Please check file");
                    _OAPIPostResponse.Message = ExcelWarningMsg.ToString();
                    _OAPIPostResponse.Status = 400;
                    _OAPIPostResponse.DocType = "Opening Stock";
                    _OAPIPostResponse.DocDate = DateTime.Now.Date;
                    return BadRequest(_OAPIPostResponse);
                }

                List<OpeningStockDetails> _lstOpeningStockDetails = new List<OpeningStockDetails>();
                OPStockId = GetNewOPStockId();

                foreach (var opstockdetails in _lstOPStockExcelModel)
                {

                    OpeningStockDetails _oOpeningStockDetails = new OpeningStockDetails();
                    _oOpeningStockDetails.OpeningStockID = OPStockId;
                    row++;

                    var ritem = _context.RitemMaster.FirstOrDefault(x => x.Name == opstockdetails.RM);
                    if (ritem == null)
                    {
                        ExcelWarningMsg.AppendLine($"Row {row}: Raw Material {opstockdetails.RM} does not exist.");
                        IsAllValid = false;
                    }
                    else
                    {
                        _oOpeningStockDetails.RitemID = ritem.RitemId;
                    }

                    var supplier = _context.SupplierDetails.FirstOrDefault(x => x.SupplierName == opstockdetails.Supplier);
                    if (supplier == null)
                    {
                        ExcelWarningMsg.AppendLine($"Row {row}: Supplier {opstockdetails.Supplier} does not exist.");
                        IsAllValid = false;
                    }
                    else
                    {
                        _oOpeningStockDetails.SupplierID = supplier.SupplierId;
                    }

                    var store = _context.StoreMasterDetails.FirstOrDefault(x => x.StoreName == opstockdetails.Store);
                    if (store == null)
                    {
                        ExcelWarningMsg.AppendLine($"Row {row}: Store {opstockdetails.Store} does not exist.");
                        IsAllValid = false;
                    }
                    var rack = _context.RackMaster.FirstOrDefault(x => x.RackNo == opstockdetails.Rack);
                    if (rack == null)
                    {
                        ExcelWarningMsg.AppendLine($"Row {row}: Rack No. {opstockdetails.Rack} does not exist.");
                        IsAllValid = false;
                    }
                    else
                    {
                        _oOpeningStockDetails.RackID = rack.RackId;
                    }

                    _oOpeningStockDetails.OpeningStockQty = opstockdetails.OPStock;
                    _oOpeningStockDetails.LotNo = opstockdetails.BatchLOT;
                    _oOpeningStockDetails.Rate = opstockdetails.Rate;
                    _oOpeningStockDetails.SessionYear = opstockdetails.SessionYear;
                    _oOpeningStockDetails.UserID = opstockdetails.UserID;
                    _oOpeningStockDetails.Side = 0;
                    _oOpeningStockDetails.Amount = ((_oOpeningStockDetails.OpeningStockQty)*(_oOpeningStockDetails.Rate));
                    _oOpeningStockDetails.EntryDate = DateTime.Now.Date;
                    _oOpeningStockDetails.OpeningStockEntryDate = DateTime.Now.Date;
                    _lstOpeningStockDetails.Add(_oOpeningStockDetails);
                    OPStockId++;
                }
                if (IsAllValid)
                {
                    _context.OpeningStockDetails.AddRange(_lstOpeningStockDetails);
                    _context.SaveChanges();
                    _OAPIPostResponse.Message = "File Uploaded successfully!!";
                    _OAPIPostResponse.Status = 200;
                    _OAPIPostResponse.DocType = "Opening Stock";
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
        private long GetNewOPStockId()
        {
            var lastOPStock = _context.OpeningStockDetails.OrderByDescending(x => x.OpeningStockID).FirstOrDefault();
            return (lastOPStock?.OpeningStockID ?? 0) + 1;
        }
    }
}
