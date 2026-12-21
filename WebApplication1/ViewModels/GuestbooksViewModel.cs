using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.ViewModels
{
    public class GuestbooksViewModel
    {
        public List<Guestbooks> DataList { get; set; }

        [DisplayName("搜尋:")]
        public string search {  get; set; }
        public Forpaging paging { get; set; }
    }
}