using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;
using WebApplication1.Services;
using WebApplication1.ViewModels;

namespace WebApplication1.Controllers
{
    public class GuestbooksController : Controller
    {
        // GET: Guestbooks
        GuestbooksDBService GuestbooksService = new GuestbooksDBService();
        public ActionResult Index(string search,int page = 1)
        {
            GuestbooksViewModel data = new GuestbooksViewModel();
            data.search = search;
            data.paging = new Forpaging(page);
            data.DataList = GuestbooksService.GetDataList(data.paging, data.search);
            return View(data);
        }
        public ActionResult Create()
        {
            return PartialView();
        }
        [HttpPost]
        public ActionResult Create([Bind(Include =("Name,Content"))]Guestbooks data)
        {
            GuestbooksService.InsertGuestbooks(data);
            return RedirectToAction("Index");
        }
        public ActionResult Edit(int id)
        {
            return View(GuestbooksService.GetDataById(id));
        }
        [HttpPost]
        public ActionResult Edit(int id,[Bind(Include = ("Name,Content"))] Guestbooks data)
        {
            if(GuestbooksService.CheckUpdate(id))
            {
                GuestbooksService.UpdateGuestbooks(id,data);
            }
            return RedirectToAction("Index");
        }
        public ActionResult Reply(int id)
        {
            return View(GuestbooksService.GetDataById(id));
        }
        [HttpPost]
        public ActionResult Reply(int id, [Bind(Include = ("Reply"))] Guestbooks data)
        {
            if (GuestbooksService.CheckUpdate(id))
            {
                GuestbooksService.ReplyGuestbooks(id, data);
            }
            return RedirectToAction("Index");
        }
        public ActionResult Delete (int id)
        {
            GuestbooksService.DeleteGuestbooks(id);
            return RedirectToAction("Index");
        }
    }
}