using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using ERP.Business;

using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.Product.Models;
using ERP.Web.Areas.SaleOrder.Models;
using FastMember;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MySqlX.XDevAPI.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;

namespace ERP.Web
{
	[AuthLogin]
	[Area("Pack")]
	public class PackController : Controller
	{
		PackModel _oPackModel = new PackModel();

		IHostingEnvironment _env;
		IPackContract _ipack;

		public PackController(IHostingEnvironment env, IPackContract pack)
		{
			_env = env;
			_ipack = pack;
		}


		public ActionResult PackList()
		{
			try
			{
				return View();
			}
			catch (Exception ex)
			{
				return Json("PackList " + ex.Message);
			}
		}
		public ActionResult PackList_Partial(String search)
		{
			try
			{
				return PartialView("_PackList", _ipack.GetPackList(search).Result);
			}
			catch (Exception ex)
			{
				return Json("PackList_Partial " + ex.Message);
			}
		}
		//public ActionResult PackDetailsList_Partial(int MFID, int THID)
		public ActionResult PackDetailsList_Partial(int packmasterid)
		{
			try
			{
				List<ViewPackDetails> _oViewPackDetails = new List<ViewPackDetails>();
				//_oViewPackDetails = _ipack.GetPackDetailsList(MFID, THID).Result;
				_oViewPackDetails = _ipack.GetPackDetailsList(packmasterid).Result;
				return View("_PackDetailsList", _oViewPackDetails);
			}
			catch (Exception ex)
			{
				return Json("PackDetailsList_Partial " + ex.Message);
			}
		}

		[HttpGet]
		public ActionResult CreatePack()
		{
			try
			{
				_oPackModel = new PackModel();
				_oPackModel.EditMode = 0;
				_oPackModel.RawMaterialList = Helper.ConvertObjectToSelectList(_ipack.GetRMForListPack().Result);
				_oPackModel.FinishsList = Helper.ConvertObjectToSelectList(_ipack.GetPRDPackFinish().Result);
				_oPackModel.ThicknessList = Helper.ConvertObjectToSelectList(_ipack.GetListThickness().Result);
                _oPackModel.TissueOrBarrierList = Helper.ConvertObjectToSelectList(_ipack.GetTissueOrBarrierList().Result);
                _oPackModel.PackMasterId = 0;
				return View("CreatePack", _oPackModel);
			}
			catch (Exception ex)
			{
				return Json("CreatePack " + ex.Message);
			}
		}
		[HttpPost]
		public JsonResult Save([FromBody] PackModel _oPackModel)
		{
			try
			{
				bool status = false;
				TblPackDetails _oTblPackDetails = new TblPackDetails();
				if (_oPackModel.EditMode == 1)
				{
					_oTblPackDetails.PackMasterId = _oPackModel.PackMasterId;
				}
				else
				{
					_oTblPackDetails.PackMasterId = 0;
				}

				_oTblPackDetails.THID = _oPackModel.THID;
				_oTblPackDetails.MFID = _oPackModel.FinishId;
				_oTblPackDetails.PackName = _oPackModel.PackName;
				_oTblPackDetails.SessionYear = Helper.Create_Sort_Session();
				_oTblPackDetails.UserID = HttpContext.Session.GetInt32("userid").Value;
				_oTblPackDetails.EntryDate = DateTime.Now;
				_oTblPackDetails.TissueOrBarrierId = _oPackModel.TissueOrBarrierId;

                _oTblPackDetails.PRDPackFinishId = _oPackModel.PRDPackFinishId;

                TblPackRM _oTblPackRM;
				List<TblPackRM> icollection = new List<TblPackRM>();

				for (int i = 0; i < _oPackModel.PackChildModel.Count; i++)
				{
					_oTblPackRM = new TblPackRM();
					_oTblPackRM.PackChildId = 0;
					_oTblPackRM.PackMasterId = _oPackModel.PackMasterId;
					_oTblPackRM.RitemId = _oPackModel.PackChildModel[i].RItem_ID;

					_oTblPackRM.RawMaterialQty = _oPackModel.PackChildModel[i].RawMaterialQty;
					_oTblPackRM.Remarks = _oPackModel.PackChildModel[i].Remarks;
					_oTblPackRM.SNo = _oPackModel.PackChildModel[i].SNo;

					lock (icollection)
					{
						icollection.Add(_oTblPackRM);
					}
				}
				_oTblPackDetails.TblPackRM = icollection;

				APIPostResponse aPIPostResponse = new APIPostResponse();
				if (_oPackModel.EditMode == 1)
				{
					aPIPostResponse = _ipack.Put(_oTblPackDetails).Result;
				}
				else
				{
					if (ModelState.IsValid)
					{
						int duplicate = 0;
						duplicate = _ipack.CheckDuplicate(_oTblPackDetails.PackName).Result;
						if (duplicate == 0)
						{
							aPIPostResponse = _ipack.Post(_oTblPackDetails).Result;
							return Json(aPIPostResponse);
						}
						else
						{
							return Json("1");
						}
					}

				}

				return Json(aPIPostResponse);
			}
			catch (Exception ex)
			{
				return Json("Save " + ex.Message);
			}
		}

		public JsonResult GetRitemDetails(long ritemId)
		{
			try
			{
				return Json(_ipack.GetRitemDetails(ritemId).Result);
			}
			catch (Exception ex)
			{
				return Json("GetRitemDetails " + ex.Message);
			}
		}


		public ActionResult DeletePack(int id)
		{
			try
			{
				_ipack.Delete(id);
				return RedirectToAction("PackList");
			}
			catch (Exception ex)
			{
				return Json("DeletePack " + ex.Message);
			}
		}
		public ActionResult EditPack(long id)
		{
			try
			{
				ViewPackDetails _oViewPackDetails = new ViewPackDetails();
				_oViewPackDetails = _ipack.Get(id).Result;

				_oPackModel = new PackModel();
				_oPackModel.RawMaterialList = Helper.ConvertObjectToSelectList(_ipack.GetRMForListPack().Result);
				_oPackModel.FinishsList = Helper.ConvertObjectToSelectList(_ipack.GetPRDPackFinish().Result);
				_oPackModel.ThicknessList = Helper.ConvertObjectToSelectList(_ipack.GetListThickness().Result);
				_oPackModel.TissueOrBarrierList = Helper.ConvertObjectToSelectList(_ipack.GetTissueOrBarrierList().Result);
				_oPackModel.PackName = _oViewPackDetails.PackName;				
				_oPackModel.PackMasterId = _oViewPackDetails.PackMasterId;
				_oPackModel.FinishId = _oViewPackDetails.MFID;
				_oPackModel.THID = _oViewPackDetails.THID;
				_oPackModel.EditMode = 1;
				_oPackModel.TissueOrBarrierId = _oViewPackDetails.TissueOrBarrierId;
                _oPackModel.PRDPackFinishId = _oViewPackDetails.PRDPackFinishId;

                PackChildModel _oPackChildModel;
				List<PackChildModel> _oPackChildModelList = new List<PackChildModel>();
				List<ViewPackDetails> icollection = new List<ViewPackDetails>();
				icollection = _ipack.GetPackChild(id).Result;
				for (int i = 0; i < icollection.Count; i++)
				{
					_oPackChildModel = new PackChildModel();
					_oPackChildModel.PackChildId = icollection[i].PackChildId;
					_oPackChildModel.PackMasterId = icollection[i].PackMasterId;
					_oPackChildModel.RItem_ID = icollection[i].RitemId;
					_oPackChildModel.RawMaterialName = icollection[i].RawMaterialName;
					_oPackChildModel.RawMaterialQty = icollection[i].RawMaterialQty;
					_oPackChildModel.Remarks = icollection[i].Remarks;
					_oPackChildModel.SNo = icollection[i].SNo;

					lock (_oPackChildModelList)
					{
						_oPackChildModelList.Add(_oPackChildModel);
					}
				}
				_oPackModel.PackChildModel = _oPackChildModelList;
				return View("CreatePack", _oPackModel);
			}
			catch (Exception ex)
			{
				return Json("EditPack " + ex.Message);
			}
		}
	}
}

