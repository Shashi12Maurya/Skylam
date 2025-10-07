using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.PackingWeight.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace ERP.Web.Areas.PackingWeight.Controllers
{
    [AuthLogin]
    [Area("PackingWeight")]
    public class PackingWeightController : Controller
    {
        PackingWeightModel _packweightmodel = new PackingWeightModel();
        IHostingEnvironment _env;
        IPackingWeightContract _ipackingweight;

        public PackingWeightController(IHostingEnvironment env, IPackingWeightContract ipackweight)
        {
            _env = env;
            _ipackingweight = ipackweight;
        }

        public ActionResult PackingWeight()
        {
            try
            {
                _packweightmodel = new PackingWeightModel();
                _packweightmodel.PackingNoList = Helper.ConvertObjectToSelectList(_ipackingweight.GetPackingNoList().Result);
                _packweightmodel.EditMode = 0;
                return View(_packweightmodel);
            }
            catch (Exception ex)
            {
                return Json("PackingWeight " + ex.Message);
            }
        }

        public ActionResult PackingDetailofCartons(long packingid)
        {
            try
            {
                List<ViewPackingCartons> _packingcartons = new List<ViewPackingCartons>();
                _packingcartons = _ipackingweight.GetPackingCartonDetails(packingid).Result;

                List<PackingWeightDetails> _Listpackingweight = new List<PackingWeightDetails>();
                _Listpackingweight = _ipackingweight.GetPackingWeightDetails(packingid).Result;
                //Comment

                List<PackingWeightModel> _listpackweightmodel = new List<PackingWeightModel>();
                PackingWeightModel _packweightmodel;

                foreach (var opacking in _packingcartons)
                {
                    _packweightmodel = new PackingWeightModel();
                    _packweightmodel.Dimension = opacking.Dimension;
                    _packweightmodel.CartonWeight = opacking.Weight;
                    PackingWeightDetails _objPackingWeightDetails = _Listpackingweight.Find(x => x.CartonNo == opacking.CartonNo);
                    if (_objPackingWeightDetails != null)
                    {
                        _packweightmodel.CartonNo = _objPackingWeightDetails.CartonNo;
                        //  _packweightmodel.Dimension = _objPackingWeightDetails.Dimension;
                        // _packweightmodel.CartonWeight = _objPackingWeightDetails.CartonWeight;
                        _packweightmodel.GrossWeight = _objPackingWeightDetails.GrossWeight;
                        _packweightmodel.NetWeight = _objPackingWeightDetails.NetWeight;
                        _packweightmodel.CartonID = _objPackingWeightDetails.CartonID;
                        _packweightmodel.PackingID = _objPackingWeightDetails.PackingID;
                    }
                    else
                    {
                        _packweightmodel.CartonNo = opacking.CartonNo;
                        // _packweightmodel.Dimension = opacking.Dimension;
                        // _packweightmodel.CartonWeight = opacking.Weight;
                        _packweightmodel.GrossWeight = 0.00;
                        _packweightmodel.NetWeight = 0.00;
                        _packweightmodel.CartonID = opacking.CartonID;
                        _packweightmodel.PackingID = opacking.PackingID;
                    }
                    lock (_listpackweightmodel)
                    {
                        _listpackweightmodel.Add(_packweightmodel);
                    }
                }

                //_packingmodel.OrderDate = _orderitemsforpacking[0].OrderDate;
                //_packingmodel.DispatchDate = _orderitemsforpacking[0].DeliveryDate;

                return PartialView("_PackingCartonDetail", _listpackweightmodel);
            }
            catch (Exception ex)
            {
                return Json("PackingDetailofCartons " + ex.Message);
            }
        }

        public ActionResult IsPackingWeightExist(long packingid)
        {
            try
            {
                return Ok(_ipackingweight.IsPackingWeightExist(packingid).Result);
            }
            catch (Exception ex)
            {
                return Json("IsPackingWeightExist " + ex.Message);
            }
        }

        public ActionResult EditPackingWeight(long packingid)
        {
            try
            {
                _packweightmodel = new PackingWeightModel();
                _packweightmodel.PackingNoList = Helper.ConvertObjectToSelectList(_ipackingweight.GetPackingNoList().Result);

                _packweightmodel.PackingID = packingid; // _packingMaster.PackingID;
                                                        //_packingmodel.CartonID = _packingMaster.PackingNo;
                                                        //_packingmodel.CartonNo= _packingMaster.PackingSerial;
                                                        //_packingmodel.Dimension = _packingMaster.PackingDate;
                                                        //_packingmodel.CartonWeight = _packingMaster.TotalPackingQty;
                                                        //_packingmodel.GrossWeight= _packingMaster.BuyerID;
                                                        //_packingmodel.NetWeight = _packingMaster.BuyerID;
                _packweightmodel.EditMode = 1;

                return View("PackingWeight", _packweightmodel);
            }
            catch (Exception ex)
            {
                return Json("EditPackingWeight " + ex.Message);
            }
        }

        public ActionResult EditPackingDetailofCartons(long packingid)
        {
            try
            {
                List<PackingWeightDetails> _Listpackingweight = new List<PackingWeightDetails>();
                _Listpackingweight = _ipackingweight.GetPackingWeightDetails(packingid).Result;

                List<PackingWeightModel> _listpackweightmodel = new List<PackingWeightModel>();
                PackingWeightModel _packweightmodel;

                for (int i = 0; i < _Listpackingweight.Count; i++)
                {
                    _packweightmodel = new PackingWeightModel();

                    _packweightmodel.CartonNo = _Listpackingweight[i].CartonNo;
                    _packweightmodel.Dimension = _Listpackingweight[i].Dimension;
                    _packweightmodel.CartonWeight = _Listpackingweight[i].CartonWeight;
                    _packweightmodel.GrossWeight = _Listpackingweight[i].GrossWeight; //0.00;
                    _packweightmodel.NetWeight = _Listpackingweight[i].NetWeight;  //0.00;

                    _packweightmodel.CartonID = _Listpackingweight[i].CartonID;
                    _packweightmodel.PackingID = _Listpackingweight[i].PackingID;
                    lock (_listpackweightmodel)
                    {
                        _listpackweightmodel.Add(_packweightmodel);
                    }
                }

                //_packingmodel.OrderDate = _orderitemsforpacking[0].OrderDate;
                //_packingmodel.DispatchDate = _orderitemsforpacking[0].DeliveryDate;

                return PartialView("_PackingCartonDetail", _listpackweightmodel);
            }
            catch (Exception ex)
            {
                return Json("EditPackingDetailofCartons " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult SavePackingWeight([FromBody] List<PackingWeightModel> _listpackweightmodel)
        {
            try
            {
                List<PackingWeightDetails> _listpackingweight = new List<PackingWeightDetails>();

                PackingWeightDetails _packingweight;
                long PackingWeightID = _ipackingweight.GetNewPackingWeightID().Result;

                for (int i = 0; i < _listpackweightmodel.Count; i++)
                {
                    _packingweight = new PackingWeightDetails();
                    _packingweight.PackingWeightID = PackingWeightID;
                    _packingweight.PackingID = _listpackweightmodel[i].PackingID;
                    _packingweight.CartonID = _listpackweightmodel[i].CartonID;
                    _packingweight.CartonNo = _listpackweightmodel[i].CartonNo;
                    _packingweight.Dimension = _listpackweightmodel[i].Dimension;
                    _packingweight.CartonWeight = _listpackweightmodel[i].CartonWeight;
                    _packingweight.GrossWeight = _listpackweightmodel[i].GrossWeight;
                    _packingweight.NetWeight = _listpackweightmodel[i].NetWeight;
                    _packingweight.EntryDate = DateTime.Now.Date;
                    _packingweight.SessionYear = Helper.Create_Session();
                    _packingweight.UserID = HttpContext.Session.GetInt32("userid").Value;

                    lock (_listpackingweight)
                    {
                        _listpackingweight.Add(_packingweight);
                    }
                    PackingWeightID++;
                }

                string result;
                if (_listpackweightmodel[0].EditMode == 1)
                {
                    result = _ipackingweight.Put(_listpackingweight).Result;
                }
                else
                {
                    string Packingstatus = _ipackingweight.ChangeStatus(_listpackweightmodel[0].PackingID).Result;
                    result = _ipackingweight.Post(_listpackingweight).Result;
                }

                return Json(result);
            }
            catch (Exception ex)
            {
                return Json("SavePackingWeight " + ex.Message);
            }
        }

    }
}
