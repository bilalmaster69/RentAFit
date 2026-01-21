using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using RentAFit.Models;

namespace RentAFit.Controllers
{
    public class RenterController : Controller
    {
        private RentAFitDBEntities db = new RentAFitDBEntities();

        private bool IsRenter()
        {
            return Session["UserID"] != null && Session["Role"] != null && Session["Role"].ToString() == "Renter";
        }

        public ActionResult Dashboard()
        {
            if (!IsRenter()) return RedirectToAction("Login", "Account");

            int userId = (int)Session["UserID"];

            var myRentals = db.Rentals
                              .Include("Product")
                              .Where(r => r.RenterID == userId)
                              .OrderByDescending(r => r.StartDate)
                              .ToList();

            ViewBag.TotalSpent = myRentals
                .Where(r => r.Status == "Active" || r.Status == "Completed")
                .Sum(r => (decimal?)r.TotalAmount) ?? 0;

            ViewBag.ActiveOrders = myRentals.Count(r => r.Status == "Active");
            ViewBag.TotalOrders = myRentals.Count;

            return View(myRentals);
        }

        public ActionResult MyBookings()
        {
            if (!IsRenter()) return RedirectToAction("Login", "Account");

            int renterId = (int)Session["UserID"];

            var myRentals = db.Rentals
                              .Include("Product")
                              .Where(r => r.RenterID == renterId)
                              .OrderByDescending(r => r.RentalID)
                              .ToList();

            return View(myRentals);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ConfirmBooking(int ProductID, DateTime StartDate, DateTime EndDate)
        {
            if (!IsRenter()) return RedirectToAction("Login", "Account");

            if (StartDate < DateTime.Today) StartDate = DateTime.Today;
            if (EndDate < StartDate) EndDate = StartDate;

            var product = db.Products.Find(ProductID);
            if (product == null) return HttpNotFound();

            int numberOfDays = (int)(EndDate - StartDate).TotalDays;
            if (numberOfDays == 0) numberOfDays = 1;

            decimal rentAmount = product.PricePerDay * numberOfDays;
            decimal retailPrice = product.RetailPrice ?? 0;

            decimal totalToPay = 0;
            decimal refundablePart = 0;

            if (rentAmount < retailPrice)
            {
                totalToPay = retailPrice;
                refundablePart = retailPrice - rentAmount;
            }
            else
            {
                totalToPay = rentAmount;
                refundablePart = 0;
            }

            Rental newRental = new Rental
            {
                ProductID = ProductID,
                RenterID = (int)Session["UserID"],
                StartDate = StartDate,
                EndDate = EndDate,
                TotalAmount = totalToPay,
                RefundableAmount = refundablePart,
                Status = "Pending Payment",
                RentalDate = DateTime.Now
            };

            if (ModelState.IsValid)
            {
                db.Rentals.Add(newRental);
                db.SaveChanges();
                return RedirectToAction("Gateway", "Payment", new { rentalId = newRental.RentalID });
            }

            return RedirectToAction("Details", "Home", new { id = ProductID });
        }

        [HttpPost]
        public ActionResult SubmitReview(int rentalId, int rating, string comment)
        {
            if (!IsRenter()) return RedirectToAction("Login", "Account");

            var rental = db.Rentals.Find(rentalId);

            if (rental != null && rental.RenterID == (int)Session["UserID"])
            {
                Review newReview = new Review
                {
                    RentalID = rentalId,
                    ProductID = rental.ProductID,
                    RenterID = (int)Session["UserID"],
                    Rating = rating,
                    Comment = comment,
                    ReviewDate = DateTime.Now
                };

                db.Reviews.Add(newReview);
                db.SaveChanges();
            }

            return RedirectToAction("MyBookings");
        }
    }
}