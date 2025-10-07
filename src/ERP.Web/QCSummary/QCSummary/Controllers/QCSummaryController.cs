using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.QCSummary.Models;
using FastMember;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;

namespace ERP.Web.Areas.QCSummary.Controllers
{
    [AuthLogin]
    [Area("QCSummary")]
    public class QCSummaryController : Controller
    {
        QCSummaryModel _QCSummaryModel = new QCSummaryModel();
        IHostingEnvironment _env;

        IQCSummaryContract _iQCSummary;

        public QCSummaryController(IHostingEnvironment env, IQCSummaryContract QCSummary)
        {
            _env = env;
            _iQCSummary = QCSummary;
        }
        public ActionResult QCSummaryDateWise()
        {
            try
            {
                _QCSummaryModel = new QCSummaryModel();
                _QCSummaryModel.QCSummaryDate = DateTime.Now.Date;
                _QCSummaryModel.QCSummaryDateTo = DateTime.Now.Date;
                return View(_QCSummaryModel);
            }
            catch (Exception ex)
            {
                return Json("QCSummaryDateWise " + ex.Message);
            }
        }
        public ActionResult QCSummaryDateGradeWise()
        {
            try
            {
                _QCSummaryModel = new QCSummaryModel();
                _QCSummaryModel.QCSummaryDate = DateTime.Now.Date;
                _QCSummaryModel.QCSummaryDateTo = DateTime.Now.Date;
                return View(_QCSummaryModel);
            }
            catch (Exception ex)
            {
                return Json("QCSummaryGradeWise " + ex.Message);
            }
        }
        public ActionResult BGradeReport()
        {
            try
            {
                _QCSummaryModel = new QCSummaryModel();
                _QCSummaryModel.ErrorCodeList = Helper.ConvertObjectToSelectList(_iQCSummary.GetErrorCodeList().Result);

                _QCSummaryModel.QCSummaryDate = DateTime.Now.Date;
                _QCSummaryModel.QCSummaryDateTo = DateTime.Now.Date;
                return View(_QCSummaryModel);
            }
            catch (Exception ex)
            {
                return Json("BGradeReport " + ex.Message);
            }
        }

        public ActionResult LoadReport()
        {
            try
            {
                _QCSummaryModel = new QCSummaryModel();
                _QCSummaryModel.QCSummaryDate = DateTime.Now.Date;
                _QCSummaryModel.QCSummaryDateTo = DateTime.Now.Date;
                return View(_QCSummaryModel);
            }
            catch (Exception ex)
            {
                return Json("BGradeDailyReport " + ex.Message);
            }
        }
        public ActionResult PlanningReportMasterFinish()
        {
            try
            {
                _QCSummaryModel = new QCSummaryModel();
                _QCSummaryModel.QCSummaryDate = DateTime.Now.Date;
                _QCSummaryModel.QCSummaryDateTo = DateTime.Now.Date;
                return View(_QCSummaryModel);
            }
            catch (Exception ex)
            {
                return Json("BGradeDailyReport " + ex.Message);
            }
        }
        public ActionResult PlanSummarryThicknessWiseReport()
        {
            try
            {
                _QCSummaryModel = new QCSummaryModel();
                _QCSummaryModel.QCSummaryDate = DateTime.Now.Date;
                _QCSummaryModel.QCSummaryDateTo = DateTime.Now.Date;
                return View(_QCSummaryModel);
            }
            catch (Exception ex)
            {
                return Json("BGradeDailyReport " + ex.Message);
            }
        }
        public ActionResult SummarryThicknessWithBrandReport()
        {
            try
            {
                _QCSummaryModel = new QCSummaryModel();
                _QCSummaryModel.QCSummaryDate = DateTime.Now.Date;
                _QCSummaryModel.QCSummaryDateTo = DateTime.Now.Date;
                return View(_QCSummaryModel);
            }
            catch (Exception ex)
            {
                return Json("BGradeDailyReport " + ex.Message);
            }
        }

    }
}

