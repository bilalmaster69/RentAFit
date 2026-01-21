using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using RentAFit.Models;

namespace RentAFit.Controllers
{
    public class PaymentController : Controller
    {
        RentAFitDBEntities db = new RentAFitDBEntities();

        public ActionResult Gateway(int rentalId)
        {
            if (Session["UserID"] == null) return RedirectToAction("Login", "Account");

            var rental = db.Rentals.Find(rentalId);
            if (rental == null || rental.Status != "Pending Payment")
            {
                return RedirectToAction("Dashboard", "Renter");
            }

            ViewBag.Rental = rental;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Process(int rentalId, string CardHolder, string CardNumber)
        {
            var rental = db.Rentals.Find(rentalId);
            if (rental == null) return HttpNotFound();

            Payment payment = new Payment
            {
                RentalID = rentalId,
                Amount = rental.TotalAmount,
                PaymentDate = DateTime.Now,
                PaymentMethod = "Credit Card",
                PaymentStatus = "Success"
            };

            db.Payments.Add(payment);

            rental.Status = "Active";

            db.SaveChanges();

            db.Entry(rental).Reference(r => r.Product).Load();

            return View("~/Views/Renter/BookingSuccess.cshtml", rental);
        }
    }
}