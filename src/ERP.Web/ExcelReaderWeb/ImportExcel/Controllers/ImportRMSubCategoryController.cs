using CrystalDecisions.CrystalReports.Engine;
using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ExcelDataReader;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Web
{
    [AuthLogin]
    [Area("ImportExcel")]
    public class ImportRMSubCategoryController : Controller
    {
        IHostingEnvironment _env;
        IImportRMSubCategoryContract _isubcategory;

        public ImportRMSubCategoryController(IHostingEnvironment env, IImportRMSubCategoryContract subcategory)
        {
            _env = env;
            _isubcategory = subcategory;
        }

        public IActionResult ImportRMSubCategoryExcel()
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
        public async Task<IActionResult> ImportRMSubCategoryExcel(IFormFile file)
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
                    int row = 0;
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
                            List<SubCategoryExcelModel> _lstSubCategoryExcelModel = new List<SubCategoryExcelModel>();
                            foreach (DataRow dr in dt.Rows)
                            {
                                row++;
                                SubCategoryExcelModel _oSubCategoryExcelModel = new SubCategoryExcelModel();
                                _oSubCategoryExcelModel.SubCategoryName = dr["SubCategoryName"].ToString();
                                _oSubCategoryExcelModel.Description = dr["Description"].ToString();
                                _oSubCategoryExcelModel.CategoryName = dr["CategoryName"].ToString();
                                _oSubCategoryExcelModel.HSNCode = dr["HSNCode"].ToString();
                                _lstSubCategoryExcelModel.Add(_oSubCategoryExcelModel);
                            }

                            if (_lstSubCategoryExcelModel.Count() <= 0)
                            {
                                TempData["ExcelWarningMsg"] = "No record in excel to upload. Please check file ";
                                return RedirectToAction("ImportRMSubCategoryExcel");
                            }

                            if (IsAllValid)
                            {
                                APIPostResponse subcateresult = _isubcategory.PostSubCategoryExcel(_lstSubCategoryExcelModel).Result;
                                string msg = subcateresult.Message;
                                int status = subcateresult.Status;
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
                return RedirectToAction("ImportRMSubCategoryExcel", "ImportRMSubCategory");
            }
            catch (Exception ex)
            {
                throw;
            }
        }


    }
}
