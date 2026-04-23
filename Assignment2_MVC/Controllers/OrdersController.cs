using Assignment2_MVC;
using Assignment2_MVC.Models;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace Assignment2_MVC.Controllers
{
    public class OrdersController : Controller
    {
        private Assignment2_DBEntities db = new Assignment2_DBEntities();

        // GET: Orders
        public ActionResult Index()
        {
            return View(db.Orders.ToList());
        }

        // GET: Orders/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Order order = db.Orders.Find(id);
            if (order == null)
            {
                return HttpNotFound();
            }
            return View(order);
        }

        // GET: Orders/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Orders/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "OrderID,OrderDate")] Order order)
        {
            if (ModelState.IsValid)
            {
                db.Orders.Add(order);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(order);
        }

        // GET: Orders/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Order order = db.Orders.Find(id);
            if (order == null)
            {
                return HttpNotFound();
            }
            return View(order);
        }

        // POST: Orders/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "OrderID,OrderDate")] Order order)
        {
            if (ModelState.IsValid)
            {
                db.Entry(order).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(order);
        }

        // GET: Orders/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Order order = db.Orders.Find(id);
            if (order == null)
            {
                return HttpNotFound();
            }
            return View(order);
        }

        // POST: Orders/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Order order = db.Orders.Find(id);
            db.Orders.Remove(order);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
        public ActionResult PrintReport(int id)
        {
            // 1. Truy vấn lấy chi tiết của Đơn hàng (id) được chọn
            var orderDetails = db.OrderDetails
                .Where(od => od.Order.OrderID == id)
                .Select(od => new OrderReportDTO
                {
                    ItemName = od.Item.ItemName,
                    Size = od.Item.Size,
                    Quantity = od.Quantity ?? 0,
                    UnitAmount = od.UnitAmount ?? 0
                }).ToList();

            // 2. Cấu hình file Report
            LocalReport localReport = new LocalReport();
            string reportPath = Server.MapPath("~/Reports/OrderReport.rdlc");
            localReport.ReportPath = reportPath;

            // 3. Đổ dữ liệu vào đúng cái DataSet1 đã tạo bên file RDLC
            ReportDataSource reportDataSource = new ReportDataSource("DataSet1", orderDetails);
            localReport.DataSources.Add(reportDataSource);

            // 4. Xuất ra file PDF và trả về trình duyệt
            var reportBytes = localReport.Render("PDF");
            return File(reportBytes, "application/pdf", "Invoice_Order_" + id + ".pdf");
        }
    }
}
