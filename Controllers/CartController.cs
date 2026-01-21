using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using RentAFit.Models;

namespace RentAFit.Controllers
{
    public class CartController : Controller
    {
        private RentAFitDBEntities db = new RentAFitDBEntities();

        public ActionResult Index()
        {
            var cart = Session["Cart"] as List<int> ?? new List<int>();

            var productsInCart = db.Products
                                   .Where(p => cart.Contains(p.ProductID))
                                   .ToList();

            return View(productsInCart);
        }

        public ActionResult Add(int id)
        {
            var cart = Session["Cart"] as List<int> ?? new List<int>();

            if (!cart.Contains(id))
            {
                cart.Add(id);
                Session["Cart"] = cart;
            }

            return Redirect(Request.UrlReferrer != null ? Request.UrlReferrer.ToString() : Url.Action("Index", "Home"));
        }

        public ActionResult Remove(int id)
        {
            var cart = Session["Cart"] as List<int> ?? new List<int>();

            if (cart.Contains(id))
            {
                cart.Remove(id);
                Session["Cart"] = cart;
            }

            return RedirectToAction("Index");
        }
    }
}