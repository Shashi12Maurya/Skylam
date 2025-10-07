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
    public class ImportProductController : Controller
    {
        IHostingEnvironment _env;
        IImportProductContract _iproduct;

        public ImportProductController(IHostingEnvironment env, IImportProductContract product)
        {
            _env = env;
            _iproduct = product;
        }

        public IActionResult ImportProductExcel()
        {
            try
            {
                ViewData["msg"] = TempData["SuccessMsg"];
                ViewData["excelwarning"] = TempData["ExcelWarningMsg"];

                return View();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> ImportProductExcel(IFormFile file)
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
                            List<ProductExcelModel> _lstProductExcelModel = new List<ProductExcelModel>();
                            foreach (DataRow dr in dt.Rows)
                            {
                                row++;
                                ProductExcelModel _oProductExcelModel = new ProductExcelModel();
                                //_oProductExcelModel.BuyerName = dr["BuyerName"].ToString();
                                //_oProductExcelModel.OrderNo = dr["SampleOrder"].ToString();
                                _oProductExcelModel.ProductCategoryName = dr["ProductCategoryName"].ToString();
                                _oProductExcelModel.ProductSubCategoryName = dr["ProductSubCategoryName"].ToString();
                               // _oProductExcelModel.StyleName = dr["StyleName"].ToString();
                                _oProductExcelModel.ColorName = dr["ColorName"].ToString();
                                _oProductExcelModel.UName = dr["UName"].ToString();
                                _oProductExcelModel.CreatedDate =Convert.ToDateTime(dr["CreatedDate"]);
                                _oProductExcelModel.ProductCode =dr["ProductCode"].ToString();
                                //_oProductExcelModel.PartyCode =dr["PartyCode"].ToString();
                                _oProductExcelModel.BarCode =dr["BarCode"].ToString();
                                _oProductExcelModel.Name =dr["Name"].ToString();
                                _oProductExcelModel.Price =Convert.ToDouble(dr["Price"]);
                                _oProductExcelModel.ItemWeight =Convert.ToDouble(dr["ItemWeight"]);
                                _oProductExcelModel.Description = dr["Description"].ToString();
                                _oProductExcelModel.Size = dr["Size"].ToString();
                                _oProductExcelModel.Thickness = dr["Thickness"].ToString();
                                _oProductExcelModel.Finish = dr["Finish"].ToString();
                                _oProductExcelModel.RawMaterial = dr["RawMaterial"].ToString();
                                //_oProductExcelModel.PhotoPath = dr["PhotoPath"].ToString();
                                _oProductExcelModel.Brand = dr["Brand"].ToString();
                                _oProductExcelModel.ProductStatus = dr["ProductStatus"].ToString();
                                _oProductExcelModel.MinLevel = Convert.ToDouble(dr["Min"]);
                                _oProductExcelModel.MaxLevel = Convert.ToDouble(dr["Max"]);
                                _oProductExcelModel.MRP = Convert.ToDouble(dr["MRP"]);
                                _oProductExcelModel.UserId = HttpContext.Session.GetInt32("userid").Value;
                                _oProductExcelModel.SessionYear = Helper.Create_Session();
                                _oProductExcelModel.EntryDate = DateTime.Now.Date;
                                _lstProductExcelModel.Add(_oProductExcelModel);
                            }

                            if (_lstProductExcelModel.Count() <= 0)
                            {
                                TempData["ExcelWarningMsg"] = "No record in excel to upload. Please check file ";
                                return RedirectToAction("ImportProductExcel");
                            }


                            if (IsAllValid)
                            {
                                APIPostResponse response = _iproduct.PostProductExcel(_lstProductExcelModel).Result;
                                string msg = response.Message;
                                int statuscode = response.Status;
                                if (statuscode == 200)
                                {
                                    TempData["SuccessMsg"] = msg;
                                }
                                else if (statuscode == 400)
                                {
                                    return PartialView("_ExcelReaderMessage", response);
                                }
                            }
                        }
                    }
                }
                #endregion
                return RedirectToAction("ImportProductExcel","ImportProduct");
            }
            catch (Exception ex)
            {
                throw;
            }
        }


    }
}
