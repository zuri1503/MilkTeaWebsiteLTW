using MilkTeaWebsite;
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
            List<Products> featuredProducts = (from p in db.Products.Include("Categories")
                                              orderby p.ProductId
                                              select p).Take(3).ToList();

            return View(featuredProducts);
        }
    }
}
