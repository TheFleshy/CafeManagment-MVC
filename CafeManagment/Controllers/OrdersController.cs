using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Odbc;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using CafeManagment.Models;
using Microsoft.AspNet.Identity;

namespace CafeManagment.Controllers
{
    public class OrdersController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Orders
        public ActionResult Index()
        {
            var orders = db.Orders.Include(o => o.MenuItem).Include(o => o.Table);
            return View(orders.ToList());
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
            var userId = User.Identity.GetUserId();
            var userEmail = User.Identity.GetUserName();


            ViewBag.CustomerId = new SelectList(
                    new List<object>
                    {
            new { Id = userId, Email = userEmail }
                    },
                    "Id",
                    "Email",
                    userId
                );

            ViewBag.MenuItemId = new SelectList(db.MenuItems, "Id", "Name");
            ViewBag.TableId = new SelectList(db.Tables.Where(t => !t.IsDeleted && !t.IsOccupied), "Id", "Number");
            return View();
        }

        // POST: Orders/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,TableId,CustomerId,MenuItemId,Quantity,Total")] Order order)
        {
            if (ModelState.IsValid)
            {
                var menuItem = db.MenuItems.Find(order.MenuItemId);
                if (menuItem == null)
                {
                    ModelState.AddModelError("", "Invalid Menu Item.");
                    ViewBag.TableId = new SelectList(db.Tables.Where(t => !t.IsDeleted && !t.IsOccupied), "Id", "Number", order.TableId);
                    ViewBag.MenuItemId = new SelectList(db.MenuItems, "Id", "Name", order.MenuItemId);
                    return View(order);
                }

                order.Total = order.Quantity * menuItem.Price;
                db.Orders.Add(order);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.MenuItemId = new SelectList(db.MenuItems, "Id", "Name", order.MenuItemId);
            ViewBag.TableId = new SelectList(db.Tables.Where(t => !t.IsDeleted && !t.IsOccupied), "Id", "Number", order.TableId);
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

            if (order.CustomerId != User.Identity.GetUserId() && !User.IsInRole("Manager"))
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden);
            }

            ViewBag.MenuItemId = new SelectList(db.MenuItems, "Id", "Name", order.MenuItemId);
            ViewBag.TableId = new SelectList(db.Tables, "Id", "Id", order.TableId);
            return View(order);
        }

        // POST: Orders/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,TableId,CustomerId,MenuItemId,Quantity,Total")] Order order)
        {
            if (ModelState.IsValid)
            {
                db.Entry(order).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.MenuItemId = new SelectList(db.MenuItems, "Id", "Name", order.MenuItemId);
            ViewBag.TableId = new SelectList(db.Tables, "Id", "Id", order.TableId);
            return View(order);
        }

        public ActionResult Delete(int id)
        {
            Order order = db.Orders.Find(id);
            db.Orders.Remove(order);

            if (order.CustomerId != User.Identity.GetUserId() && !User.IsInRole("Manager"))
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden);
            }

            db.SaveChanges();
            return RedirectToAction("Index");
        }
        [Authorize(Roles = "Manager")]
        public ActionResult DailyReport()
        {
            var paidOrders = db.Orders
                .Where(o => o.Table != null && o.Table.IsDeleted)
                .ToList();

            ViewBag.TotalSum = paidOrders.Sum(o => o.Total);

            return View(paidOrders);
        }



        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
