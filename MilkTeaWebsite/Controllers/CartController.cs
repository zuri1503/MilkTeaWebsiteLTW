using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using MilkTeaWebsite.Models;

namespace MilkTeaWebsite.Controllers
{
    public class CartController : Controller
    {
        Entities db = new Entities();

        private List<CartItem> GetCart()
        {
            List<CartItem> cart = Session["Cart"] as List<CartItem>;
            if (cart == null)
            {
                cart = new List<CartItem>();
                Session["Cart"] = cart;
            }
            return cart;
        }

        public ActionResult Index()
        {
            if (Session["AccountId"] == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            List<CartItem> cart = GetCart();
            int totalAmount = cart.Sum(x => x.Subtotal);

            int accountId = (int)Session["AccountId"];
            Accounts account = (from a in db.Accounts
                                where a.AccountId == accountId
                                select a).FirstOrDefault();

            ViewBag.TotalAmount = totalAmount;
            ViewBag.ReceiverName = account != null && !string.IsNullOrWhiteSpace(account.FullName)
                ? account.FullName
                : Session["Username"];
            ViewBag.Phone = account != null ? account.Phone : "";
            ViewBag.Address = account != null ? account.Address : "";

            return View(cart);
        }

        public ActionResult AddItem(int id, string size = "Size M", string sugarLevel = "100% đường", string iceLevel = "100% đá", string topping = "Không topping", int quantity = 1)
        {
            if (Session["AccountId"] == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            if (string.IsNullOrWhiteSpace(size)) size = "Size M";
            if (string.IsNullOrWhiteSpace(sugarLevel)) sugarLevel = "100% đường";
            if (string.IsNullOrWhiteSpace(iceLevel)) iceLevel = "100% đá";
            if (string.IsNullOrWhiteSpace(topping)) topping = "Không topping";

            if (quantity < 1)
            {
                quantity = 1;
            }
            else if (quantity > 50)
            {
                quantity = 50;
            }

            List<CartItem> cart = GetCart();
            CartItem existingItem = cart.FirstOrDefault(x =>
                x.ProductId == id &&
                x.Size == size &&
                x.SugarLevel == sugarLevel &&
                x.IceLevel == iceLevel &&
                x.Topping == topping);

            if (existingItem != null)
            {
                existingItem.Quantity = existingItem.Quantity + quantity;
                if (existingItem.Quantity > 50)
                {
                    existingItem.Quantity = 50;
                }
                TempData["CartMessage"] = "Đã cập nhật số lượng món \"" + existingItem.ProductName + "\" trong giỏ hàng.";
            }
            else
            {
                Products product = (from p in db.Products
                                    where p.ProductId == id
                                    select p).FirstOrDefault();

                if (product != null)
                {
                    int finalPrice = product.Price;
                    if (size == "Size L")
                    {
                        finalPrice += 5000;
                    }

                    if (topping == "Trân châu đen" || topping == "Trân châu trắng")
                    {
                        finalPrice += 5000;
                    }
                    else if (topping == "Thạch phô mai" || topping == "Pudding trứng")
                    {
                        finalPrice += 7000;
                    }

                    CartItem newItem = new CartItem();
                    newItem.ProductId = product.ProductId;
                    newItem.ProductName = product.ProductName;
                    newItem.ImagePath = product.ImagePath;
                    newItem.Size = size;
                    newItem.SugarLevel = sugarLevel;
                    newItem.IceLevel = iceLevel;
                    newItem.Topping = topping;
                    newItem.Price = finalPrice;
                    newItem.Quantity = quantity;

                    cart.Add(newItem);
                    TempData["CartMessage"] = "Đã thêm \"" + product.ProductName + "\" vào giỏ hàng.";
                }
            }

            return RedirectToAction("Index", "Cart");
        }

        [HttpPost]
        public ActionResult UpdateQuantity(int index, int quantity)
        {
            if (Session["AccountId"] == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            List<CartItem> cart = GetCart();
            if (index >= 0 && index < cart.Count)
            {
                if (quantity <= 0)
                {
                    cart.RemoveAt(index);
                    TempData["CartMessage"] = "Đã gỡ sản phẩm khỏi giỏ hàng.";
                }
                else
                {
                    cart[index].Quantity = quantity > 50 ? 50 : quantity;
                    TempData["CartMessage"] = "Đã cập nhật số lượng sản phẩm.";
                }
            }

            return RedirectToAction("Index", "Cart");
        }

        public ActionResult RemoveItem(int index)
        {
            if (Session["AccountId"] == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            List<CartItem> cart = GetCart();
            if (index >= 0 && index < cart.Count)
            {
                string removedName = cart[index].ProductName;
                cart.RemoveAt(index);
                TempData["CartMessage"] = "Đã gỡ \"" + removedName + "\" khỏi giỏ hàng.";
            }

            return RedirectToAction("Index", "Cart");
        }

        public ActionResult ClearCart()
        {
            if (Session["AccountId"] == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            Session["Cart"] = null;
            TempData["CartMessage"] = "Đã xóa toàn bộ sản phẩm trong giỏ hàng.";
            return RedirectToAction("Index", "Cart");
        }

        [HttpPost]
        public ActionResult Checkout(string receiverName, string phone, string address)
        {
            if (Session["AccountId"] == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            List<CartItem> cart = GetCart();
            if (cart.Count == 0)
            {
                return RedirectToAction("Index", "Cart");
            }

            int accountId = (int)Session["AccountId"];
            Accounts account = (from a in db.Accounts
                                where a.AccountId == accountId
                                select a).FirstOrDefault();

            receiverName = receiverName != null ? receiverName.Trim() : "";
            phone = phone != null ? phone.Trim() : "";
            address = address != null ? address.Trim() : "";

            if (string.IsNullOrWhiteSpace(receiverName) && account != null)
            {
                receiverName = string.IsNullOrWhiteSpace(account.FullName) ? account.Username : account.FullName;
            }
            if (string.IsNullOrWhiteSpace(phone) && account != null)
            {
                phone = account.Phone;
            }
            if (string.IsNullOrWhiteSpace(address) && account != null)
            {
                address = account.Address;
            }

            int totalAmount = cart.Sum(x => x.Subtotal);

            Invoices invoice = new Invoices();
            invoice.AccountId = accountId;
            invoice.CreatedDate = DateTime.Now;
            invoice.ReceiverName = receiverName;
            invoice.Phone = phone;
            invoice.Address = address;
            invoice.TotalAmount = totalAmount;

            db.Invoices.Add(invoice);
            db.SaveChanges();

            foreach (CartItem item in cart)
            {
                InvoiceItems invoiceItem = new InvoiceItems();
                invoiceItem.InvoiceId = invoice.InvoiceId;
                invoiceItem.ProductId = item.ProductId;
                invoiceItem.Size = item.Size;
                invoiceItem.SugarLevel = item.SugarLevel;
                invoiceItem.IceLevel = item.IceLevel;
                invoiceItem.Topping = item.Topping;
                invoiceItem.Quantity = item.Quantity;
                invoiceItem.UnitPrice = item.Price;

                db.InvoiceItems.Add(invoiceItem);
            }
            db.SaveChanges();

            Session["Cart"] = null;

            return RedirectToAction("Invoice", new { id = invoice.InvoiceId });
        }

        public ActionResult Invoice(int? id)
        {
            if (Session["AccountId"] == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            if (id == null)
            {
                return RedirectToAction("Index", "Product");
            }

            int accountId = (int)Session["AccountId"];
            Invoices invoice = (from inv in db.Invoices
                                where inv.InvoiceId == id && inv.AccountId == accountId
                                select inv).FirstOrDefault();

            if (invoice == null)
            {
                return RedirectToAction("History", "Cart");
            }

            List<InvoiceItems> invoiceItems = (from item in db.InvoiceItems.Include("Products")
                                               where item.InvoiceId == invoice.InvoiceId
                                               select item).ToList();

            Accounts account = (from a in db.Accounts
                                where a.AccountId == invoice.AccountId
                                select a).FirstOrDefault();

            ViewBag.InvoiceItems = invoiceItems;
            ViewBag.BuyerUsername = account != null ? account.Username : "";

            return View(invoice);
        }

        public ActionResult History()
        {
            if (Session["AccountId"] == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            int accountId = (int)Session["AccountId"];
            List<Invoices> invoices = (from inv in db.Invoices
                                       where inv.AccountId == accountId
                                       orderby inv.InvoiceId descending
                                       select inv).ToList();

            return View(invoices);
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
