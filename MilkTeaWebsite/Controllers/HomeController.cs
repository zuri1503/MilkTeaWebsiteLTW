using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace MilkTeaWebsite.Controllers
{
    public class HomeController : Controller
    {
        Entities db = new Entities();

        public ActionResult Index()
        {
            int[] featuredIds = new int[] { 1, 8, 11, 13 };
            List<Products> featuredProducts = (from p in db.Products.Include("Categories")
                                               where featuredIds.Contains(p.ProductId)
                                               orderby p.ProductId
                                               select p).ToList();

            if (featuredProducts.Count == 0)
            {
                featuredProducts = (from p in db.Products.Include("Categories")
                                    orderby p.ProductId
                                    select p).Take(4).ToList();
            }

            int[] heroIds = new int[] { 6, 9, 10, 15 };
            List<Products> heroProducts = (from p in db.Products
                                           where heroIds.Contains(p.ProductId)
                                           orderby p.ProductId
                                           select p).ToList();

            ViewBag.HeroProducts = heroProducts;
            ViewBag.TotalProducts = db.Products.Count();
            return View(featuredProducts);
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
