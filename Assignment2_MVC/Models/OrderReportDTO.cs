using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Assignment2_MVC.Models
{
    public class OrderReportDTO
    {
        public string ItemName { get; set; }
        public string Size { get; set; }
        public int Quantity { get; set; }
        public decimal UnitAmount { get; set; }
    }
}