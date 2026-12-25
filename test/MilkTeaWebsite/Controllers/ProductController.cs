using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using MilkTeaWebsite.Models;

namespace MilkTeaWebsite.Controllers
{
    public class ProductController : Controller
    {
        private readonly Entities db = new Entities();

        public ActionResult Index(int? categoryId, string keyword)
        {
            if (Session["AccountId"] == null)
                return RedirectToAction("Login", "Auth");

            IQueryable<Products> products = db.Products.Include("Categories");
            string search = (keyword ?? "").Trim();

            if (categoryId.HasValue)
                products = products.Where(product => product.CategoryId == categoryId.Value);
            if (search.Length > 0)
                products = products.Where(product => product.ProductName.Contains(search));

            ViewBag.Categories = db.Categories.OrderBy(category => category.CategoryId).ToList();
            ViewBag.SelectedCategoryId = categoryId;
            ViewBag.Keyword = search;
            ViewBag.CartCount = GetCartCount();

            return View(products.OrderBy(product => product.ProductId).ToList());
        }

        public ActionResult Details(int? id)
        {
            if (Session["AccountId"] == null)
                return RedirectToAction("Login", "Auth");
            if (!id.HasValue)
                return RedirectToAction("Index");

            var product = db.Products.Include("Categories")
                .FirstOrDefault(item => item.ProductId == id.Value);
            if (product == null)
                return RedirectToAction("Index");

            ViewBag.CartCount = GetCartCount();
            return View(product);
        }

        private int GetCartCount()
        {
            var cart = Session["Cart"] as List<CartItem>;
            return cart == null ? 0 : cart.Sum(item => item.Quantity);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();

            base.Dispose(disposing);
        }
    }
}
