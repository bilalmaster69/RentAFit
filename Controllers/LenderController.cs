using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using RentAFit.Models;

namespace RentAFit.Controllers
{
    public class LenderController : Controller
    {
        private RentAFitDBEntities db = new RentAFitDBEntities();

        private bool IsLender()
        {
            return Session["UserID"] != null && Session["Role"] != null && Session["Role"].ToString() == "Lender";
        }
        public ActionResult Dashboard()
        {
            if (!IsLender()) return RedirectToAction("Login", "Account");

            int lenderId = (int)Session["UserID"];

            var myProducts = db.Products.Where(p => p.LenderID == lenderId).ToList();

            var incomingRentals = db.Rentals
                                    .Include("Product")
                                    .Include("User")
                                    .Where(r => r.Product.LenderID == lenderId)
                                    .OrderByDescending(r => r.RentalID)
                                    .ToList();

            ViewBag.ItemsInCloset = myProducts.Count;

            ViewBag.ActiveRentals = incomingRentals.Count(r => r.Status == "Active");

            ViewBag.TotalEarnings = incomingRentals
                                    .Where(r => r.Status == "Active" || r.Status == "Completed")
                                    .Sum(r => (decimal?)r.TotalAmount) ?? 0;

            ViewBag.IncomingRentals = incomingRentals;

            return View(myProducts);
        }

        public ActionResult AddProduct()
        {
            if (!IsLender()) return RedirectToAction("Login", "Account");

            ViewBag.CategoryID = new SelectList(db.Categories, "CategoryID", "CategoryName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddProduct(Product product, IEnumerable<HttpPostedFileBase> files)
        {
            if (!IsLender()) return RedirectToAction("Login", "Account");

            if (product.CategoryID == 0)
            {
                ModelState.AddModelError("CategoryID", "Please select a category.");
            }

            if (ModelState.IsValid)
            {
                product.LenderID = (int)Session["UserID"];
                product.Status = "Pending"; 
                product.IsAvailable = true;
                product.CreatedDate = DateTime.Now;

                if (files != null && files.Any())
                {
                    string uploadDir = Server.MapPath("~/Content/Uploads/");
                    if (!Directory.Exists(uploadDir))
                    {
                        Directory.CreateDirectory(uploadDir);
                    }

                    int count = 1;
                    foreach (var file in files)
                    {
                        if (file != null && file.ContentLength > 0)
                        {
                            string fileName = Guid.NewGuid() + System.IO.Path.GetExtension(file.FileName);
                            string path = System.IO.Path.Combine(uploadDir, fileName);
                            file.SaveAs(path);

                            string dbPath = "~/Content/Uploads/" + fileName;

                            if (count == 1) product.ImageURL = dbPath;
                            else if (count == 2) product.ImageURL2 = dbPath;
                            else if (count == 3) product.ImageURL3 = dbPath;

                            count++;
                            if (count > 3) break;
                        }
                    }
                }

                if (string.IsNullOrWhiteSpace(product.Brand))
                {
                    product.Brand = "Unbranded";
                }

                db.Products.Add(product);
                db.SaveChanges();
                return RedirectToAction("Dashboard");
            }

            ViewBag.CategoryID = new SelectList(db.Categories, "CategoryID", "CategoryName", product.CategoryID);
            return View(product);
        }

        [HttpPost]
        public ActionResult UpdateStatus(int rentalId, string newStatus)
        {
            if (!IsLender()) return RedirectToAction("Login", "Account");

            var rental = db.Rentals.Find(rentalId);

            if (rental != null && rental.Product.LenderID == (int)Session["UserID"])
            {
                rental.Status = newStatus;
                db.SaveChanges();
            }

            return RedirectToAction("Dashboard");
        }
        [HttpPost]
        public ActionResult ProcessReturn(int rentalId)
        {
            if (!IsLender()) return RedirectToAction("Login", "Account");

            var rental = db.Rentals.Find(rentalId);

            if (rental != null && rental.Product.LenderID == (int)Session["UserID"])
            {
                rental.Status = "Returned";

                db.SaveChanges();
            }

            return RedirectToAction("Dashboard");
        }
    }
}