using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using RentAFit.Models;
using System.Data.Entity;

namespace RentAFit.Controllers
{
    public class HomeController : Controller
    {
        private RentAFitDBEntities db = new RentAFitDBEntities();

        public ActionResult Index(string query, string category, string sortOrder)
        {
            var products = db.Products
                             .Include(p => p.Category)
                             .Where(p => p.Status == "Active" && p.IsAvailable == true);

            if (!string.IsNullOrEmpty(query))
            {
                products = products.Where(p => p.Title.Contains(query) || p.Brand.Contains(query));
                ViewBag.CurrentFilter = query;
            }

            if (!string.IsNullOrEmpty(category))
            {
                products = products.Where(p => p.Category.CategoryName == category);
                ViewBag.CurrentCategory = category;
            }

            ViewBag.CurrentSort = sortOrder;

            switch (sortOrder)
            {
                case "name_desc":
                    products = products.OrderByDescending(p => p.Title);
                    break;
                case "price_asc":
                    products = products.OrderBy(p => p.PricePerDay);
                    break;
                case "price_desc":
                    products = products.OrderByDescending(p => p.PricePerDay);
                    break;
                default:
                    products = products.OrderBy(p => p.Title);
                    break;
            }

            return View(products.ToList());
        }

        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Product product = db.Products
                                .Include(p => p.User)
                                .Include(p => p.Category)
                                .FirstOrDefault(p => p.ProductID == id);

            if (product == null)
            {
                return HttpNotFound();
            }

            return View(product);
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";
            return View();
        }
        public ActionResult Privacy()
        {
            return View();
        }

        public ActionResult Terms()
        {
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";
            return View();
        }
    }
}