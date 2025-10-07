using ERP.Business;
using ERP.Business.Contracts;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERP.Domain.Entities;

namespace ERP.Web
{
    [AuthLogin]
    [Area("CarpenterDashBoard")]
    public class CarpenterDashBoardController : Controller
    {
        CarpenterDashBoardModel _oCarpenterDashBoardModel = new CarpenterDashBoardModel();
        CarpenterListModel _oCarpenterListModel = new CarpenterListModel();
        IHostingEnvironment _env;
        ICarpenterDashBoardContract _icontract;

        public CarpenterDashBoardController(IHostingEnvironment env, ICarpenterDashBoardContract contract)
        {
            _env = env;
            _icontract = contract;
        }
        public ActionResult CarpenterDashBoard()
        {
            try
            {
                _oCarpenterDashBoardModel = new CarpenterDashBoardModel();
                _oCarpenterDashBoardModel = _icontract.GetCarpenterDashboard().Result;
                return View(_oCarpenterDashBoardModel);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "CarpenterDashBoard: " + ex.Message });
            }
        }

        public ActionResult GetCarpenterList_Partial(CarpenterSearch _Obj)
        {
            try
            {
                var _lstCarpenterListModel = _icontract.LoadCarpenterData(_Obj).Result;
                return PartialView("_CarpenterList", _lstCarpenterListModel);
            }
            catch (Exception ex)
            {
                return Json("Error in GetCarpenterList_Partial: " + ex.Message);
            }
        }

    }
}
