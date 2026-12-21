using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication1.Services
{
    public class Forpaging
    {
        public int Nowpage { get; set; }
        public int Maxpage { get; set; }
        public int ItemNum
        {
            get
            {
                return 5;
            }
        }
        public Forpaging()
        {
            this.Nowpage = 1;
        }
        public Forpaging(int page)
        {
            this.Nowpage = page;
        }
        public void SetRightPage()
        {
            if(this.Nowpage < 1)
            {
                this.Nowpage = 1;
            }
            if(this.Nowpage > this.Maxpage)
            {
                this.Nowpage =this.Maxpage;
            }
            if (this.Nowpage.Equals(0))
            {
                this.Nowpage = 1;
            }
        }
    }
}