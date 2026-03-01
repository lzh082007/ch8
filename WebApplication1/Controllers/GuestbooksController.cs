using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Service;
using WebApplication1.ViewModel;
using WebApplication1.Models;


namespace WebApplication1.Controllers
{
    public class GuestbooksController : Controller
    {
        private readonly GuestbooksDBService GuestbooksService = new GuestbooksDBService();
        // GET: Guestbooks
        public ActionResult Index()
        {
            GuestbooksViewModel DataList = new GuestbooksViewModel();
            DataList.DataList = GuestbooksService.GetDataList();
            return View(DataList);
        }
        public ActionResult Create()
        {
            return PartialView();
        }
        [HttpPost]
        public ActionResult Create([Bind(Include =("Name,Content"))]Guestbook newdata)
        {
            GuestbooksService.InsertGuestbooks(newdata);
            return RedirectToAction("Index");
        }
        public ActionResult Edit(int id)
        {
            return View(GuestbooksService.GetDataById(id));
        }
        [HttpPost]
        public ActionResult Edit(int id,[Bind(Include = ("Name,Content"))] Guestbook updatedata)
        {
            if (GuestbooksService.checkdata(id))
            {
                GuestbooksService.UpdateGuestbooks(id,updatedata);
            }
            return RedirectToAction("Index");
        }
        public ActionResult Reply(int id)
        {
            return View(GuestbooksService.GetDataById(id));
        }
        [HttpPost]
        public ActionResult Reply(int id, [Bind(Include = ("Reply"))] Guestbook replydata)
        {
            GuestbooksService.ReplyGuestbooks(id, replydata);
            return RedirectToAction("Index");
        }
    }
}