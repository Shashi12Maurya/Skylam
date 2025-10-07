using CrystalDecisions.CrystalReports.Engine;
using ERP.Business;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ExcelDataReader;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.IO;
using System.IO.Pipelines;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace ERP.Web
{
    [AuthLogin]
    [Area("ImportExcel")]
    public class ImportRawMaterialController : Controller
    {
        IHostingEnvironment _env;
        IImportRawMaterialContract _irawmaterial;

        public ImportRawMaterialController(IHostingEnvironment env, IImportRawMaterialContract rawmaterial)
        {
            _env = env;
            _irawmaterial = rawmaterial;
        }

        public IActionResult ImportRawMaterialExcel()
        {
            try
            {
                ViewData["msg"] = TempData["msg"];
                ViewData["excelwarning"] = TempData["ExcelWarningMsg"];
                return View();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> ImportRawMaterialExcel(IFormFile file)
        {
            try
            {
                #region Variable Declaration
                StringBuilder message = new StringBuilder();
                StringBuilder ExcelWarning = new StringBuilder();
                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
                DataSet dsexcelRecords = new DataSet();
                IExcelDataReader excelReader = null;
                Stream FileStream = null;
                var json = "";
                string filename = file.FileName;
                var FileLocation = Path.Combine(_env.WebRootPath, "uploads/excelfile/" + filename);
                using (var fileStream = new FileStream(FileLocation, FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }

                using (FileStream fs = System.IO.File.Open(FileLocation, FileMode.Open))
                {
                    excelReader = ExcelReaderFactory.CreateReader(fs);
                    bool IsAllValid = true;
                    if (excelReader != null)
                    {
                        DataSet result = excelReader.AsDataSet(new ExcelDataSetConfiguration()
                        {
                            ConfigureDataTable = (_) => new ExcelDataTableConfiguration()
                            {
                                UseHeaderRow = true
                            }
                        });

                        if (result != null)
                        {
                            DataTable dt = result.Tables[0];
                            List<RawMaterialExcelModel> _lstRawMaterialExcelModel = new List<RawMaterialExcelModel>();
                            foreach (DataRow dr in dt.Rows)
                            {
                                RawMaterialExcelModel _oRawMaterialExcelModel = new RawMaterialExcelModel();
                                _oRawMaterialExcelModel.CategoryName = dr["CategoryName"].ToString();
                                _oRawMaterialExcelModel.SubCategoryName = dr["SubCategoryName"].ToString();
                                _oRawMaterialExcelModel.RawMaterialCode = dr["RawMaterialCode"].ToString();
                                _oRawMaterialExcelModel.Name = dr["Name"].ToString();
                                _oRawMaterialExcelModel.ColorName = dr["ColorName"].ToString();
                                _oRawMaterialExcelModel.SizeName = dr["SizeName"].ToString();
                                _oRawMaterialExcelModel.HSNCode = dr["HSNCode"].ToString();
                                _oRawMaterialExcelModel.SuppUnit = dr["SuppUnit"].ToString();
                                _oRawMaterialExcelModel.FactoryUnit = dr["FactoryUnit"].ToString();
                                _oRawMaterialExcelModel.RItemSupp = dr["RItemSupplier"].ToString();
                                _oRawMaterialExcelModel.MinimumLevel = Convert.ToDouble(dr["MinimumLevel"]);
                                _oRawMaterialExcelModel.MaximumLevel = Convert.ToDouble(dr["MaximumLevel"]);
                                _oRawMaterialExcelModel.CostingWast = Convert.ToDouble(dr["CostingWast.%"]);
                                _oRawMaterialExcelModel.BOMWast = Convert.ToDouble(dr["BOMWast.%"]);
                                _oRawMaterialExcelModel.MaximumWastage = Convert.ToDouble(dr["MaximumWastage"]);
                                _oRawMaterialExcelModel.PCSWeight = Convert.ToDouble(dr["PCSWeight"]);
                                _oRawMaterialExcelModel.RMDescription = dr["RMDescription"].ToString();
                                _oRawMaterialExcelModel.SupplierDescription = dr["SupplierDescription"].ToString();
                                _oRawMaterialExcelModel.GSM = dr["GSM"].ToString();
                                _oRawMaterialExcelModel.SessionYear = Helper.Create_Session();
                                _oRawMaterialExcelModel.UserId = HttpContext.Session.GetInt32("userid").Value;
                                _oRawMaterialExcelModel.RMUpdateUser = HttpContext.Session.GetInt32("userid").Value;
                                _lstRawMaterialExcelModel.Add(_oRawMaterialExcelModel);
                            }

                            if (_lstRawMaterialExcelModel.Count() <= 0)
                            {
                                TempData["ExcelWarningMsg"] = "No record in excel to upload. Please check file ";
                                return RedirectToAction("ImportRawMaterialExcel");
                            }

                            if (IsAllValid)
                            {
                                APIPostResponse rmresult = _irawmaterial.PostRawMaterialExcel(_lstRawMaterialExcelModel).Result;
                                string msg = rmresult.Message;
                                int status = rmresult.Status;
                                if (status == 200)
                                {
                                    TempData["msg"] = msg.ToString();
                                }
                                else
                                {
                                    //TempData["ExcelWarningMsg"] = msg.ToString();
                                    return PartialView("_ExcelReaderMessage", rmresult);
                                }
                            }
                        }
                    }
                }
                #endregion
                return RedirectToAction("ImportRawMaterialExcel", "ImportRawMaterial");
            }
            catch (Exception ex)
            {
                throw;
            }
        }


    }
}
