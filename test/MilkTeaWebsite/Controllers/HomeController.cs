using System.Linq;
using System.Web.Mvc;

namespace MilkTeaWebsite.Controllers
{
    public class HomeController : Controller
    {
        private readonly Entities db = new Entities();

        public ActionResult Index()
        {
            int[] featuredIds = { 1, 8, 11, 13 };
            int[] heroIds = { 6, 9, 10, 15 };

            var products = db.Products.Include("Categories").OrderBy(product => product.ProductId);
            var featuredProducts = products.Where(product => featuredIds.Contains(product.ProductId)).ToList();

            if (featuredProducts.Count == 0)
                featuredProducts = products.Take(4).ToList();

            ViewBag.HeroProducts = db.Products
                .Where(product => heroIds.Contains(product.ProductId))
                .OrderBy(product => product.ProductId)
                .ToList();
            ViewBag.TotalProducts = db.Products.Count();

            return View(featuredProducts);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();

            base.Dispose(disposing);
        }
    }
}
