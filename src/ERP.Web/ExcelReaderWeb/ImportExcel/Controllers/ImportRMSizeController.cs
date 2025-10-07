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
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace ERP.Web
{
    [AuthLogin]
    [Area("ImportExcel")]
    public class ImportRMSizeController : Controller
    {
        IHostingEnvironment _env;
        IImportRMSizeContract _isize;

        public ImportRMSizeController(IHostingEnvironment env, IImportRMSizeContract size)
        {
            _env = env;
            _isize = size;
        }

        public IActionResult ImportRMSizeExcel()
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
        public async Task<IActionResult> ImportRMSizeExcel(IFormFile file)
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
                            List<ProductSizeExcelModel> _lstProductSizeExcelModel = new List<ProductSizeExcelModel>();
                            foreach (DataRow dr in dt.Rows)
                            {
                                row++;
                                ProductSizeExcelModel _oProductSizeExcelModel = new ProductSizeExcelModel();
                                _oProductSizeExcelModel.EntryDate = DateTime.Now;
                                _oProductSizeExcelModel.SessionYear = Helper.Create_Session();
                                _oProductSizeExcelModel.UserId = HttpContext.Session.GetInt32("userid").Value;
                                _oProductSizeExcelModel.SizeName = dr["SizeName"].ToString();
                                _oProductSizeExcelModel.SizeDesc = dr["SizeDesc"].ToString();
                                _lstProductSizeExcelModel.Add(_oProductSizeExcelModel);
                            }

                            if (_lstProductSizeExcelModel.Count() <= 0)
                            {
                                TempData["ExcelWarningMsg"] = "No record in excel to upload. Please check file ";
                                return RedirectToAction("ImportRMSizeExcel");
                            }

                            if (IsAllValid)
                            {
                                APIPostResponse sizeresult = _isize.PostSizeExcel(_lstProductSizeExcelModel).Result;
                                string msg = sizeresult.Message;
                                int status = sizeresult.Status;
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
                return RedirectToAction("ImportRMSizeExcel", "ImportRMSize");
            }
            catch (Exception ex)
            {
                throw;
            }
        }


    }
}
