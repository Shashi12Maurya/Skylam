using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ERP.DataAccess;
using ERP.Domain.Entities;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;

namespace ERP.Api
{
	[Route("api/[controller]")]
	public class PackController : ControllerBase
	{
		DBContext _context;
		IMemoryCache _memoryCache;

		public PackController(IMemoryCache memoryCache, DBContext context)
		{
			_memoryCache = memoryCache;
			_context = context;
			_context.Database.SetCommandTimeout(360);
		}

        [HttpGet]
        public IQueryable<TblPackDetails> Get()
        {
            return _context.TblPackDetails.AsQueryable();
        }

        [Route("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                return Ok(_context.TblPackDetails.Where(x => x.PackMasterId == id).FirstOrDefault());
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

       
        [Route("GetPackList")]
        public IActionResult GetPackList(string search)
        {
            try
            {
                if (string.IsNullOrEmpty(search))
                    return Ok(_context.ViewPackMasterList.OrderByDescending(x => x.PackMasterId));
                else
                    return Ok(_context.ViewPackMasterList
                        .Where(x => x.MFName.Contains(search) || x.THName.Contains(search) || x.PackName.Contains(search))
                        .OrderByDescending(x => x.PackMasterId));
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }

        public long GetNewPackMasterId()
		{

			long PackMasterId = 0;
			var last = _context.TblPackDetails.OrderBy(x => x.PackMasterId).LastOrDefault();
            PackMasterId = (last == null ? 0 : last.PackMasterId) + 1;
			return PackMasterId;
		}


		public long GetPackChildId()
		{
			long PackChildId = 0;
			var lastRecipeChild = _context.TblPackRM.OrderBy(x => x.PackChildId).LastOrDefault();
            PackChildId = (lastRecipeChild == null ? 0 : lastRecipeChild.PackChildId) + 1;
			return PackChildId;
		}

		[HttpPost]
		public IActionResult Post([FromBody] TblPackDetails value)
		{
			try
			{
				APIPostResponse _OAPIPostResponse = new APIPostResponse();
				long PackMasterId = GetNewPackMasterId();
				value.PackMasterId = PackMasterId;
				List<TblPackRM> newChildEntries = new List<TblPackRM>();
				long PackChildId = GetPackChildId();

				foreach (var childItem in value.TblPackRM)
				{

                    TblPackRM _oTblPackRM = new TblPackRM
                    {
                        PackChildId = PackChildId,
                        PackMasterId = PackMasterId,
						RitemId = childItem.RitemId,						
						RawMaterialQty = childItem.RawMaterialQty,
						Remarks = childItem.Remarks,
						SNo = childItem.SNo
					};
                    PackChildId++;
					newChildEntries.Add(_oTblPackRM);
				}
				value.TblPackRM = newChildEntries;
				_context.TblPackDetails.Add(value);
				_context.SaveChanges();
				_OAPIPostResponse.Message = "Record Save successfully!!";
				_OAPIPostResponse.Status = 200;
				return Ok(_OAPIPostResponse);
			}
			catch (Exception ex)
			{
				return BadRequest(ex.Message);
			}
		}

		[Route("GetPack/{id}")]
		public IActionResult GetPack(long id)
		{
			try
			{
				return Ok(_context.ViewPackDetails.Where(x => x.PackMasterId == id).FirstOrDefault());
			}
			catch (Exception ex)
			{
				return Ok(ex.InnerException);
			}
		}

		[Route("GetPackChild/{id}")]
		public IQueryable<ViewPackDetails> GetPackChild(long id)

		{
			return _context.ViewPackDetails.Where(x => x.PackMasterId == id).AsQueryable();
		}

		[HttpPut]
		public IActionResult Put([FromBody] TblPackDetails value)
		{
			try
			{
				APIPostResponse aPIPostResponse = new APIPostResponse();
				var existing = _context.TblPackDetails
						.Where(x => x.PackMasterId == value.PackMasterId)
						.Include(x => x.TblPackRM)
						.SingleOrDefault();

				if (existing != null)
				{
					existing.THID = value.THID;
					existing.MFID = value.MFID;
					existing.PackName = value.PackName;
					existing.TissueOrBarrierId = value.TissueOrBarrierId;
                    existing.PRDPackFinishId = value.PRDPackFinishId;
                    // Delete children
                    if (value.TblPackRM != null)
					{
						foreach (var ExistingPackChild in existing.TblPackRM.ToList())
						{
							_context.TblPackRM.Remove(ExistingPackChild);
						}
						long PackChildId;
						TblPackRM _oTblTblPackRM = new TblPackRM();
						_oTblTblPackRM = _context.TblPackRM.OrderBy(x => x.PackChildId).LastOrDefault();
						PackChildId = (_oTblTblPackRM == null ? 0 : _oTblTblPackRM.PackChildId) + 1;
						// Update and Insert children
						TblPackRM newChild;
						foreach (var childPack in value.TblPackRM)
						{
							// Insert child 1
							newChild = new TblPackRM();
							newChild.PackChildId = PackChildId;
							newChild.PackMasterId = childPack.PackMasterId;
							newChild.RitemId = childPack.RitemId;
							newChild.RawMaterialQty = childPack.RawMaterialQty;
							newChild.Remarks = childPack.Remarks;
							newChild.SNo = childPack.SNo;
							existing.TblPackRM.Add(newChild);
							PackChildId++;
						}
					}
					_context.SaveChanges();
					aPIPostResponse.DocType = "Recipe";
					aPIPostResponse.DocId = value.PackMasterId;
					aPIPostResponse.Status = 200;

					aPIPostResponse.Message = "Record Update";
					return Ok(aPIPostResponse);
				}
				aPIPostResponse.DocType = "Recipe";
				aPIPostResponse.DocId = value.PackMasterId;
				aPIPostResponse.Status = 400;

				aPIPostResponse.Message = "Record Not Found";
				return Ok(aPIPostResponse);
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
                var existingPack = _context.TblPackDetails
                       .Where(x => x.PackMasterId == id)
                       .Include(x => x.TblPackRM)
                       .SingleOrDefault();
                if (existingPack != null)
                {
                    _context.TblPackDetails.Remove(existingPack);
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
		//[Route("GetPackDetailsList/{MFID}/{THID}")]
		[Route("GetPackDetailsList/{packmasterid}")]
		//public IQueryable<ViewPackDetails> GetPackDetailsList(int MFID, int THID)
		public IQueryable<ViewPackDetails> GetPackDetailsList(int packmasterid)
		{
			//var data = _context.ViewPackDetails.Where(x => x.MFID == MFID && x.THID == THID).AsQueryable();
			var data = _context.ViewPackDetails.Where(x => x.PackMasterId == packmasterid).AsQueryable();
			return data;
		}



		[HttpGet]
		[Route("GetRMForListPack")]
		public IActionResult GetRMForListPack()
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
		[Route("CheckDuplicate")]
		public IActionResult CheckDuplicate(string value)
		{
			try
			{

				var existing = _context.TblPackDetails.Where(x => x.PackName == value).FirstOrDefault<TblPackDetails>();
				if (existing != null)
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

        [HttpGet("GetPRDPackFinish")]
        public IActionResult GetPRDPackFinish()
        {
            try
            {
                object rmlist;
                rmlist = _context.TblPRDPackFinish
                                    .OrderBy(c => c.PRDPackFinishName)
                                    .Select(x => new { Id = x.PRDPackFinishId, Value = x.PRDPackFinishName }).ToList();
                return Ok(rmlist);
            }
            catch (Exception ex)
            {
                return Ok(ex.InnerException);
            }
        }
    }
}
