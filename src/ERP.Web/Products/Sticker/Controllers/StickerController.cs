using ERP.Business.Contracts;
using ERP.Domain.Entities;
using ERP.Web.Areas.Sticker.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace ERP.Web.Areas.Sticker.Controllers
{
    [AuthLogin]
    [Area("Sticker")]
    public class StickerController : Controller
    {
        StickerModel _stickermodel = new StickerModel();
        IHostingEnvironment _env;
        IStickerContract _istickercont;
        public StickerController(IHostingEnvironment env, IStickerContract ISC)
        {
            _env = env;
            _istickercont = ISC;
        }

        public ActionResult CreateSticker()
        {
            try
            {
                _stickermodel = new StickerModel();
                _stickermodel.BuyerList = Helper.ConvertObjectToSelectList(_istickercont.BuyerList().Result);
                return View(_stickermodel);
            }
            catch (Exception ex)
            {
                return Json("CreateSticker " + ex.Message);
            }
        }

        public ActionResult StickerList()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                return Json("StickerList " + ex.Message);
            }
        }

        public ActionResult StickerList_Partial(String search)
        {
            try
            {
                return PartialView("_StickerList", _istickercont.GetStickerDetialsList(search).Result);

            }
            catch (Exception ex)
            {
                return Json("StickerList_Partial " + ex.Message);
            }
        }

        [HttpPost]
        public ActionResult CreateSticker(StickerModel Psc)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    StickerDetials _stricker = new StickerDetials();
                    //int duplicate = 0;
                    //duplicate = _istickercont.CheckDuplicate(Psc.StickerName, Psc.BuyerId ).Result;
                    //if (duplicate == 0)
                    //{
                    _stricker.StickerID = _istickercont.GetNewStickerId().Result;
                    _stricker.StickerName = Psc.StickerName;
                    _stricker.BuyerId = Psc.BuyerId;
                    _stricker.Description = Psc.Description;
                    _stricker.Sessionyear = Helper.Create_Session();
                    _stricker.UserID = HttpContext.Session.GetInt32("userid").Value;
                    _stricker.EntryDate = DateTime.Now.Date;
                    string result = _istickercont.Post(_stricker).Result;
                    ModelState.Clear();
                    return Ok(result);
                    //}
                    //else
                    //{
                    //    return BadRequest("1");
                    //}
                }
                return View(Psc);
            }
            catch (Exception ex)
            {
                return Json("CreateSticker " + ex.Message);
            }
        }

        [HttpPost, ActionName("EditSticker")]
        public IActionResult EditSticker(StickerModel SM)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    StickerDetials _stricker = new StickerDetials();
                    _stricker.StickerID = SM.StickerID;
                    _stricker.BuyerId = SM.BuyerId;
                    _stricker.Description = SM.Description;
                    _stricker.StickerName = SM.StickerName;
                    string result = _istickercont.Put(_stricker).Result;
                    ModelState.Clear();
                    return Ok(result);
                }
                return View(SM);
            }
            catch (Exception ex)
            {
                return Json("EditSticker " + ex.Message);
            }
        }

        public ActionResult EditSticker(int id)
        {
            try
            {
                StickerDetials _subcate = new StickerDetials();
                _subcate = _istickercont.Get(id).Result;

                _stickermodel = new StickerModel();
                _stickermodel.BuyerList = Helper.ConvertObjectToSelectList(_istickercont.BuyerList().Result);
                _stickermodel.StickerID = _subcate.StickerID;
                _stickermodel.BuyerId = _subcate.BuyerId;
                _stickermodel.StickerName = _subcate.StickerName;
                _stickermodel.Description = _subcate.Description;
                return View(_stickermodel);
            }
            catch (Exception ex)
            {
                return Json("EditSticker " + ex.Message);
            }
        }

        public ActionResult DeleteSticker(int id)
        {
            try
            {
                _istickercont.Delete(id);
                return RedirectToAction("StickerList");
            }
            catch (Exception ex)
            {
                return Json("DeleteSticker " + ex.Message);
            }
        }
    }
}
