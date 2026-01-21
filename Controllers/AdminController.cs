using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using RentAFit.Models;
using System.Data.Entity;

namespace RentAFit.Controllers
{
    public class AdminController : Controller
    {
        private RentAFitDBEntities db = new RentAFitDBEntities();

        private bool IsAdmin()
        {
            return Session["UserID"] != null && Session["Role"] != null && Session["Role"].ToString() == "Admin";
        }

        public ActionResult Dashboard()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            ViewBag.TotalUsers = db.Users.Count();
            ViewBag.PendingProducts = db.Products.Count(p => p.Status == "Pending");
            ViewBag.ActiveRentals = db.Rentals.Count(r => r.Status == "Active");

            var totalVolume = db.Rentals
                                .Where(r => r.Status == "Active" || r.Status == "Completed")
                                .Sum(r => (decimal?)r.TotalAmount) ?? 0;

            ViewBag.TotalVolume = totalVolume;
            ViewBag.PlatformRevenue = totalVolume * 0.10m;

            var recentProducts = db.Products
                                   .Include(p => p.User)
                                   .Where(p => p.Status == "Pending")
                                   .OrderByDescending(p => p.CreatedDate)
                                   .Take(5)
                                   .ToList();

            var recentDisputes = db.Disputes
                                   .Include(d => d.Rental)
                                   .Where(d => d.Status == "Pending")
                                   .OrderByDescending(d => d.CreatedDate)
                                   .Take(5)
                                   .ToList();

            ViewBag.RecentDisputes = recentDisputes;

            return View(recentProducts);
        }

        [HttpPost]
        public ActionResult ReviewProduct(int productId, string decision)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var product = db.Products.Find(productId);

            if (product != null)
            {
                if (decision == "Approve")
                {
                    product.Status = "Active";
                }
                else if (decision == "Reject")
                {
                    product.Status = "Rejected";
                }

                db.SaveChanges();
            }

            return RedirectToAction("Dashboard");
        }

        public ActionResult Products()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var items = db.Products
                          .Include(p => p.User)
                          .OrderByDescending(p => p.Status == "Pending")
                          .ThenByDescending(p => p.CreatedDate)
                          .ToList();

            return View(items);
        }

        [HttpPost]
        public ActionResult ApproveProduct(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var product = db.Products.Find(id);
            if (product != null)
            {
                product.Status = "Active";
                db.SaveChanges();
            }
            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        public ActionResult RejectProduct(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var product = db.Products.Find(id);
            if (product != null)
            {
                product.Status = "Rejected";
                db.SaveChanges();
            }
            return RedirectToAction("Dashboard");
        }
        public ActionResult Users()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var users = db.Users.ToList();
            return View(users);
        }

        public ActionResult UserDetails(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var user = db.Users.Find(id);
            if (user == null) return HttpNotFound();

            ViewBag.Products = db.Products.Where(p => p.LenderID == id).ToList();
            ViewBag.Rentals = db.Rentals.Where(r => r.RenterID == id).ToList();

            ViewBag.Earnings = db.Rentals
                                 .Where(r => r.Product.LenderID == id && (r.Status == "Active" || r.Status == "Completed"))
                                 .Sum(r => (decimal?)r.TotalAmount) ?? 0;

            return View(user);
        }
    }
}