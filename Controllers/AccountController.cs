using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using RentAFit.Models;
using System.Security.Cryptography;
using System.Text;
using System.Data.Entity.Validation;

namespace RentAFit.Controllers
{
    public class AccountController : Controller
    {
        RentAFitDBEntities db = new RentAFitDBEntities();

        public ActionResult Register(string role = "Renter")
        {
            ViewBag.Role = role;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(User user, string ConfirmPassword)
        {
            if (user.PasswordHash != ConfirmPassword)
            {
                ModelState.AddModelError("PasswordHash", "Passwords do not match.");
                return View(user);
            }
            ModelState.Remove("JoinDate"); 
            ModelState.Remove("IsActive"); 
            ModelState.Remove("Role");
            ModelState.Remove("Rentals");
            ModelState.Remove("Products");
            ModelState.Remove("Disputes");
            ModelState.Remove("Reviews");

            if (db.Users.Any(u => u.Email == user.Email))
            {
                ModelState.AddModelError("Email", "This Email is already registered.");
                return View(user);
            }

            if (ModelState.IsValid)
            {
                user.PasswordHash = HashPassword(user.PasswordHash);

                if (string.IsNullOrEmpty(user.Role)) user.Role = "Renter";
                user.IsActive = true;        
                user.JoinDate = DateTime.Now;  

                db.Users.Add(user);
                db.SaveChanges();

                Session["UserID"] = user.UserID;
                Session["UserEmail"] = user.Email;
                Session["FullName"] = user.FullName;
                Session["Role"] = user.Role;

                if (user.Role == "Lender")
                    return RedirectToAction("Dashboard", "Lender");
                else
                    return RedirectToAction("Index", "Home");
            }

            return View(user);
        }

        public ActionResult Login()
        {
            if (Session["UserID"] != null)
            {
                if (Session["Role"] != null && Session["Role"].ToString() == "Lender")
                    return RedirectToAction("Dashboard", "Lender");
                else
                    return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string Email, string PasswordHash)
        {
            string encryptedPassword = HashPassword(PasswordHash);

            var user = db.Users.FirstOrDefault(u => u.Email == Email && u.PasswordHash == encryptedPassword);

            if (user != null)
            {
                Session["UserID"] = user.UserID;
                Session["UserEmail"] = user.Email;
                Session["FullName"] = user.FullName;
                Session["Role"] = user.Role;

                if (user.Role == "Lender")
                {
                    return RedirectToAction("Dashboard", "Lender");
                }
                else
                {
                    return RedirectToAction("Index", "Home");
                }
            }
            else
            {
                ViewBag.Error = "Invalid Email or Password.";
                return View();
            }
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }

        private string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password)) return "";
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes) builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }
    }
}