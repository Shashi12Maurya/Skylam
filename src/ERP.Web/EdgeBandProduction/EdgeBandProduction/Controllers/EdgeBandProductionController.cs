using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.EdgeBandProduction.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;

namespace ERP.Web.Areas.EdgeBandProduction.Controllers
{
    [AuthLogin]
    [Area("EdgeBandProduction")]
    public class EdgeBandProductionController : Controller
    {
        EdgeBandProductionModel _oEdgeBandProductionModel = new EdgeBandProductionModel();
        IHostingEnvironment _env;
        IEdgeBandProductionContract _icontract;

        public EdgeBandProductionController(IHostingEnvironment env, IEdgeBandProductionContract contract)
        {
            _env = env;
            _icontract = contract;
        }

        public ActionResult CreateEdgeBandProduction()
        {
            try
            {
                EdgeBandProductionModel _oEdgeBandProductionModel = new EdgeBandProductionModel();
                _oEdgeBandProductionModel.EdgeBandList = Helper.ConvertObjectToSelectList(_icontract.GetProductForEdgeBand().Result);
                _oEdgeBandProductionModel.NewEdgeBandList = Helper.ConvertObjectToSelectList(_icontract.GetProductForEdgeBand().Result);
                return View(_oEdgeBandProductionModel);
            }
            catch (Exception ex)
            {
                return Json("CreateEdgeBandProduction" + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult Save([FromBody] EdgeBandProductionModel _model)
        {
            try
            {
                APIPostResponse result =new APIPostResponse();

                if (ModelState.IsValid)
                {
                    TblFolderProduction _oFolderProduction = new TblFolderProduction();
                    _oFolderProduction.SessionYear = Helper.Create_Session();
                    _oFolderProduction.UserId = HttpContext.Session.GetInt32("userid").Value;
                    _oFolderProduction.EntryDate = DateTime.Now;
                    _oFolderProduction.ProductId = _model.EdgeBandProductId;
                    _oFolderProduction.NOOfFolder = _model.NoOfBox;
                    _oFolderProduction.RackID = 1;
                    _oFolderProduction.Remark = "-";
                    _oFolderProduction.NoOfCarten = _model.NoOfBox;
                    _oFolderProduction.NoOfFolderEntry = _model.NoOfBox;
                    _oFolderProduction.FolderProductionDate =DateTime.Now.Date;
                    _oFolderProduction.ProductFromId = _model.NewEdgeBandProductId;
                    result = _icontract.Post(_oFolderProduction).Result;
                    ModelState.Clear();
                }
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { message = "Save failed", error = ex.Message });
            }
        }

        public JsonResult GetStock(long edgebandid)
        {
            try
            {
                return Json(_icontract.GetStock(edgebandid).Result);
            }
            catch (Exception ex)
            {
                return Json("GetStock " + ex.Message);
            }
        }
        public ActionResult EdgeBandProductionList()
        {
            try
            {
                _oEdgeBandProductionModel = new EdgeBandProductionModel();
                _oEdgeBandProductionModel.EdgeBandList = Helper.ConvertObjectToSelectList(_icontract.GetProductForEdgeBand().Result);
                _oEdgeBandProductionModel.NewEdgeBandList = Helper.ConvertObjectToSelectList(_icontract.GetProductForEdgeBand().Result);
                _oEdgeBandProductionModel.DateFrom = DateTime.Now;
                _oEdgeBandProductionModel.DateTo = DateTime.Now;
                return View(_oEdgeBandProductionModel);
            }
            catch (Exception ex)
            {
                return Json("EdgeBandProductionList" + ex.Message);
            }
        }
        [HttpPost]
        public ActionResult EdgeBandProductionLoadData(EdgeBandProductionSearch _osearch)
        {
            AuthStaticClass.AuthString = HttpContext.Session.GetString("AuthString");
            try
            {
                _osearch.draw = Convert.ToInt64(Request.Form["draw"].FirstOrDefault());
                _osearch.start = Convert.ToInt64(Request.Form["start"].FirstOrDefault());
                _osearch.length = Convert.ToInt64(Request.Form["length"].FirstOrDefault());
                _osearch.sortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
                _osearch.sortColumnDirection = Request.Form["order[0][dir]"].FirstOrDefault();
                _osearch.searchValue = Request.Form["search[value]"].FirstOrDefault();

                var result = _icontract.EdgeBandProductionLoadData(_osearch).Result;
                return Json(new { result.recordsFiltered, result.recordsTotal, result.data });
            }
            catch (Exception ex)
            {
                return Json(" " + ex.Message);
            }
        }
    }
}
