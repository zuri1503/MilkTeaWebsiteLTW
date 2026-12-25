using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using MilkTeaWebsite.Models;

namespace MilkTeaWebsite.Controllers
{
    public class CartController : Controller
    {
        private const int MaxQuantity = 50;
        private readonly Entities db = new Entities();

        public ActionResult Index()
        {
            if (Session["AccountId"] == null)
                return RedirectToAction("Login", "Auth");

            var cart = GetCart();
            var account = db.Accounts.Find((int)Session["AccountId"]);

            ViewBag.TotalAmount = cart.Sum(item => item.Subtotal);
            ViewBag.ReceiverName = Session["Username"];
            ViewBag.Phone = account == null ? "" : account.Phone;
            ViewBag.Address = account == null ? "" : account.Address;
            if (!string.IsNullOrWhiteSpace(account?.FullName))
                ViewBag.ReceiverName = account.FullName;

            return View(cart);
        }

        public ActionResult AddItem(int id, string size = "Size M", string sugarLevel = "100% đường", string iceLevel = "100% đá", string topping = "Không topping", int quantity = 1)
        {
            if (Session["AccountId"] == null)
                return RedirectToAction("Login", "Auth");

            if (string.IsNullOrWhiteSpace(size)) size = "Size M";
            if (string.IsNullOrWhiteSpace(sugarLevel)) sugarLevel = "100% đường";
            if (string.IsNullOrWhiteSpace(iceLevel)) iceLevel = "100% đá";
            if (string.IsNullOrWhiteSpace(topping)) topping = "Không topping";
            quantity = Math.Min(MaxQuantity, Math.Max(1, quantity));

            var cart = GetCart();
            var existingItem = cart.Find(item => item.ProductId == id && item.Size == size
                && item.SugarLevel == sugarLevel && item.IceLevel == iceLevel && item.Topping == topping);

            if (existingItem != null)
            {
                existingItem.Quantity = Math.Min(MaxQuantity, existingItem.Quantity + quantity);
                TempData["CartMessage"] = "Đã cập nhật số lượng món \"" + existingItem.ProductName + "\" trong giỏ hàng.";
                return RedirectToAction("Index");
            }

            var product = db.Products.Find(id);
            if (product == null)
                return RedirectToAction("Index");

            cart.Add(new CartItem
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                ImagePath = product.ImagePath,
                Size = size,
                SugarLevel = sugarLevel,
                IceLevel = iceLevel,
                Topping = topping,
                Price = GetUnitPrice(product.Price, size, topping),
                Quantity = quantity
            });

            TempData["CartMessage"] = "Đã thêm \"" + product.ProductName + "\" vào giỏ hàng.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult UpdateQuantity(int index, int quantity)
        {
            if (Session["AccountId"] == null)
                return RedirectToAction("Login", "Auth");

            var cart = GetCart();
            if (index < 0 || index >= cart.Count)
                return RedirectToAction("Index");

            if (quantity <= 0)
            {
                cart.RemoveAt(index);
                TempData["CartMessage"] = "Đã gỡ sản phẩm khỏi giỏ hàng.";
            }
            else
            {
                cart[index].Quantity = Math.Min(MaxQuantity, quantity);
                TempData["CartMessage"] = "Đã cập nhật số lượng sản phẩm.";
            }

            return RedirectToAction("Index");
        }

        public ActionResult RemoveItem(int index)
        {
            if (Session["AccountId"] == null)
                return RedirectToAction("Login", "Auth");

            var cart = GetCart();
            if (index < 0 || index >= cart.Count)
                return RedirectToAction("Index");

            string removedName = cart[index].ProductName;
            cart.RemoveAt(index);
            TempData["CartMessage"] = "Đã gỡ \"" + removedName + "\" khỏi giỏ hàng.";
            return RedirectToAction("Index");
        }

        public ActionResult ClearCart()
        {
            if (Session["AccountId"] == null)
                return RedirectToAction("Login", "Auth");

            Session.Remove("Cart");
            TempData["CartMessage"] = "Đã xóa toàn bộ sản phẩm trong giỏ hàng.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult Checkout(string receiverName, string phone, string address)
        {
            if (Session["AccountId"] == null)
                return RedirectToAction("Login", "Auth");

            var cart = GetCart();
            if (cart.Count == 0)
                return RedirectToAction("Index");

            var account = db.Accounts.Find((int)Session["AccountId"]);
            if (account == null)
            {
                Session.Clear();
                return RedirectToAction("Login", "Auth");
            }

            receiverName = (receiverName ?? "").Trim();
            phone = (phone ?? "").Trim();
            address = (address ?? "").Trim();

            if (receiverName.Length == 0)
                receiverName = string.IsNullOrWhiteSpace(account.FullName) ? account.Username : account.FullName;
            if (phone.Length == 0)
                phone = account.Phone;
            if (address.Length == 0)
                address = account.Address;

            var invoice = new Invoices
            {
                AccountId = account.AccountId,
                CreatedDate = DateTime.Now,
                ReceiverName = receiverName,
                Phone = phone,
                Address = address,
                TotalAmount = cart.Sum(item => item.Subtotal)
            };

            foreach (var item in cart)
            {
                invoice.InvoiceItems.Add(new InvoiceItems
                {
                    ProductId = item.ProductId,
                    Size = item.Size,
                    SugarLevel = item.SugarLevel,
                    IceLevel = item.IceLevel,
                    Topping = item.Topping,
                    Quantity = item.Quantity,
                    UnitPrice = item.Price
                });
            }

            // Lưu hóa đơn và các dòng món cùng một lần.
            db.Invoices.Add(invoice);
            db.SaveChanges();
            Session.Remove("Cart");

            return RedirectToAction("Invoice", new { id = invoice.InvoiceId });
        }

        public ActionResult Invoice(int? id)
        {
            if (Session["AccountId"] == null)
                return RedirectToAction("Login", "Auth");
            if (!id.HasValue)
                return RedirectToAction("Index", "Product");

            int accountId = (int)Session["AccountId"];
            var invoice = db.Invoices.Include("Accounts")
                .FirstOrDefault(item => item.InvoiceId == id.Value && item.AccountId == accountId);
            if (invoice == null)
                return RedirectToAction("History");

            ViewBag.InvoiceItems = db.InvoiceItems.Include("Products")
                .Where(item => item.InvoiceId == invoice.InvoiceId).ToList();
            ViewBag.BuyerUsername = invoice.Accounts == null ? "" : invoice.Accounts.Username;
            return View(invoice);
        }

        public ActionResult History()
        {
            if (Session["AccountId"] == null)
                return RedirectToAction("Login", "Auth");

            int accountId = (int)Session["AccountId"];
            var invoices = db.Invoices.Where(invoice => invoice.AccountId == accountId)
                .OrderByDescending(invoice => invoice.InvoiceId).ToList();

            return View(invoices);
        }

        private List<CartItem> GetCart()
        {
            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null)
            {
                cart = new List<CartItem>();
                Session["Cart"] = cart;
            }

            return cart;
        }

        private static int GetUnitPrice(int price, string size, string topping)
        {
            if (size == "Size L")
                price += 5000;

            switch (topping)
            {
                case "Trân châu đen":
                case "Trân châu trắng":
                    return price + 5000;

                case "Thạch phô mai":
                case "Pudding trứng":
                    return price + 7000;

                default:
                    return price;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();

            base.Dispose(disposing);
        }
    }
}
