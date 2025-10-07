using System.Linq;
using Microsoft.AspNetCore.Mvc;
using ERP.DataAccess;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using ERP.Domain.Entities;
using System.Collections.Generic;
using Polly;

namespace ERP.Api
{
	[Route("api/[controller]")]
	public class PaymentReceiptController : ControllerBase
	{
		IMemoryCache _memoryCache;
		DBContext _context;

		public PaymentReceiptController(IMemoryCache memoryCache, DBContext context)
		{
			_memoryCache = memoryCache;
			_context = context;
			_context.Database.SetCommandTimeout(360);
		}


		[HttpGet]
		[Route("GetFixedPaymentTransaction")]
		public IActionResult GetFixedPaymentTransaction([FromBody] TallySearch search)
		{
			if (search == null || search.FromDate == DateTime.MinValue || search.ToDate == DateTime.MinValue)
			{
				return Ok(new { StatusCode = 400, Message = "Please provide valid FromDate and ToDate.", Data = (object)null });
			}

			var fixedData = new PaymentTransactionRequest
			{
				Transactions = new List<TransactionMaster>
		{
			new TransactionMaster
			{
				DocumentType = "Payment",
				DocumentNo = "1",
				DocumentDate = "2025-04-02",
				Reference_No = "",
				Reference_Date = "",
				InstumentNo = "",
				InstumentDate = "",
				Narration = "",
				LedgerDetails = new List<LedgerDetail>
				{
					new LedgerDetail
					{
						LedgerName = "VENDOR",
						DrAmount = 20000.00m,
						CrAmount = 0.00m,
						BillList = new List<BillDetail>
						{
							new BillDetail
							{
								BillName = "Invoice1",
								BillDrAmt = 20000.00m,
								BillCrAmt = 0.00m
							}
						}
					},
					new LedgerDetail
					{
						LedgerName = "HDFC Bank",
						DrAmount = 0.00m,
						CrAmount = 20000.00m,
						BillList = null
					}
				}
			}
		}
			};

			return Ok(new
			{
				StatusCode = 200,
				Message = "Payment transactions retrieved successfully.",
				FromDate = search.FromDate.ToString("yyyy-MM-dd"),
				ToDate = search.ToDate.ToString("yyyy-MM-dd"),
				Data = fixedData
			});
		}



	}
}
