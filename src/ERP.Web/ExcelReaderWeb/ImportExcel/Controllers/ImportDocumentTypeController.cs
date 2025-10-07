using Microsoft.AspNetCore.Mvc;
using ERP.Business;
using ERP.Domain.Entities;
using ExcelDataReader;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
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
    public class ImportDocumentTypeController : Controller
    {
        IHostingEnvironment _env;
        IImportDocumentTypeContract _importExcel;
        public ImportDocumentTypeController(IHostingEnvironment env, IImportDocumentTypeContract importexcel)
        {
            _env = env;
            _importExcel = importexcel;

        }
        public ActionResult UploadDocumentTypeExcel()
        {
            ViewData["excelWarning"] = TempData["ExcelWarningMsg"];
            ViewData["SuccessMsg"] = TempData["SuccessMsg"];
            return View("ImportDocumentTypeExcel");
        }
        [HttpPost]
        public async Task<IActionResult> PostUploadDocumentTypeExcel(IFormFile file)
        {
            try
            {
                #region Variable Declaration
                StringBuilder excelWarning = new StringBuilder();
                StringBuilder successMsg = new StringBuilder();
                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
                DataSet dsexcelRecords = new DataSet();
                IExcelDataReader excelReader = null;
                string filename = file.FileName;
                string fileLocation = Path.Combine(_env.WebRootPath, "uploads/excelfile/" + filename);
                //create file in specified location
                using (var fileStream = new FileStream(fileLocation, FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }
                //open excel data from specified location
                using (FileStream fs = System.IO.File.Open(fileLocation, FileMode.Open))
                {
                    excelReader = ExcelReaderFactory.CreateReader(fs);
                    if (excelReader != null)
                    {
                        DataSet result = excelReader.AsDataSet(new ExcelDataSetConfiguration()
                        {
                            ConfigureDataTable = (_) => new ExcelDataTableConfiguration()
                            {
                                UseHeaderRow = true
                            }
                        });
                        List<DocumentTypeExcelModel> _DocumentTypeExcelModelList = new List<DocumentTypeExcelModel>();
                        //DocumentTypeExcelModel _oDocumenttypeExcelModel;
                        DataTable dt = result.Tables[0];
                        foreach (DataRow dtRow in dt.Rows)
                        {
                            DocumentTypeExcelModel _oDocumenttypeExcelModel = new DocumentTypeExcelModel();
                            //excel entry
                            _oDocumenttypeExcelModel.DocumentTypeName = dtRow["DocumentTypeName"].ToString();
                            _oDocumenttypeExcelModel.Remark = dtRow["Remark"].ToString();
                            _oDocumenttypeExcelModel.SessionYear = Helper.Create_Session();
                            _oDocumenttypeExcelModel.EntryDate = DateTime.Now.Date;
                            _oDocumenttypeExcelModel.UserId = HttpContext.Session.GetInt32("userid").Value;
                            _DocumentTypeExcelModelList.Add(_oDocumenttypeExcelModel);
                        }

                        if (_DocumentTypeExcelModelList.Count() <= 0)
                        {
                            TempData["ExcelWarningMsg"] = "No record in excel to upload. Please check file ";
                            return RedirectToAction("UploadDocumentTypeExcel");
                        }

                        APIPostResponse fileResult = _importExcel.PostDocumentTypeExcel(_DocumentTypeExcelModelList).Result;
                        string msg = fileResult.Message;
                        int statuscode = fileResult.Status;
                        if (statuscode == 200)
                        {
                            TempData["SuccessMsg"] = msg;
                        }
                        else if (statuscode == 400)
                        {
                            TempData["ExcelWarningMsg"] = msg;
                        }
                    }
                }
                #endregion


                return RedirectToAction("UploadDocumentTypeExcel");
            }
            catch (Exception ex)
            {
                return Json("DocumentTypeList " + ex.Message);
            }
        }

    }
}
