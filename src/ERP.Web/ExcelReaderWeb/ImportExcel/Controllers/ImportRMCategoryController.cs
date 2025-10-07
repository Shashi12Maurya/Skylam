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
    public class ImportRMCategoryController : Controller
    {
        IHostingEnvironment _env;
        IImportRMCategoryContract _icategory;

        public ImportRMCategoryController(IHostingEnvironment env, IImportRMCategoryContract category)
        {
            _env = env;
            _icategory = category;
        }

        public IActionResult ImportRMCategoryExcel()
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
        public async Task<IActionResult> ImportRMCategoryExcel(IFormFile file)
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
                            List<CategoryExcelModel> _lstCategoryExcelModel = new List<CategoryExcelModel>();
                            foreach (DataRow dr in dt.Rows)
                            {
                                CategoryExcelModel _oCategoryExcelModel = new CategoryExcelModel();
                                _oCategoryExcelModel.CategoryName = dr["CategoryName"].ToString();
                                _oCategoryExcelModel.ShortCode = dr["ShortCode"].ToString();
                                _oCategoryExcelModel.Description = dr["Description"].ToString();
                                _oCategoryExcelModel.DisplayOrder =Convert.ToInt32(dr["DisplayOrder"]);
                                _lstCategoryExcelModel.Add(_oCategoryExcelModel);
                            }

                            if (_lstCategoryExcelModel.Count() <= 0)
                            {
                                TempData["ExcelWarningMsg"] = "No record in excel to upload. Please check file ";
                                return RedirectToAction("ImportRMCategoryExcel");
                            }

                            if (IsAllValid)
                            {
                                APIPostResponse categoryresult = _icategory.PostCategoryExcel(_lstCategoryExcelModel).Result;
                                string msg = categoryresult.Message;
                                int status = categoryresult.Status;
                                if (status == 200)
                                {
                                    TempData["msg"] = msg.ToString();
                                }
                                else
                                {
                                    TempData["ExcelWarningMsg"] = msg.ToString();
                                }
                            }
                        }
                    }
                }
                #endregion
                return RedirectToAction("ImportRMCategoryExcel", "ImportRMCategory");
            }
            catch (Exception ex)
            {
                throw;
            }
        }


    }
}
