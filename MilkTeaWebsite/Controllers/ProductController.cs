using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using MilkTeaWebsite.Models;

namespace MilkTeaWebsite.Controllers
{
    public class ProductController : Controller
    {
        Entities db = new Entities();

        private int GetCartCount()
        {
            List<CartItem> cart = Session["Cart"] as List<CartItem>;
            if (cart == null)
            {
                return 0;
            }
            return cart.Sum(x => x.Quantity);
        }

        public ActionResult Index(int? categoryId, string keyword)
        {
            if (Session["AccountId"] == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            List<Categories> categories = (from c in db.Categories
                                           orderby c.CategoryId
                                           select c).ToList();

            var query = from p in db.Products.Include("Categories")
                        select p;

            if (categoryId != null)
            {
                query = from p in query
                        where p.CategoryId == categoryId
                        select p;
            }

            string cleanKeyword = keyword != null ? keyword.Trim() : "";
            if (!string.IsNullOrEmpty(cleanKeyword))
            {
                query = from p in query
                        where p.ProductName.Contains(cleanKeyword)
                        select p;
            }

            List<Products> products = query.OrderBy(p => p.ProductId).ToList();

            ViewBag.Categories = categories;
            ViewBag.SelectedCategoryId = categoryId;
            ViewBag.Keyword = cleanKeyword;
            ViewBag.CartCount = GetCartCount();

            return View(products);
        }

        public ActionResult Details(int? id)
        {
            if (Session["AccountId"] == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            if (id == null)
            {
                return RedirectToAction("Index");
            }

            Products product = (from p in db.Products.Include("Categories")
                                where p.ProductId == id
                                select p).FirstOrDefault();

            if (product == null)
            {
                return RedirectToAction("Index");
            }

            ViewBag.CartCount = GetCartCount();
            return View(product);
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
