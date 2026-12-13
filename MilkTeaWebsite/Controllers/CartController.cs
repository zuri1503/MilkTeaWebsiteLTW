using MilkTeaWebsite;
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
            int totalAmount = 0;
            foreach (CartItem item in cart)
            {
                totalAmount += item.Subtotal;
            }

            int accountId = (int)Session["AccountId"];
            Accounts account = (from a in db.Accounts
                               where a.AccountId == accountId
                               select a).FirstOrDefault();

            ViewBag.TotalAmount = totalAmount;
            ViewBag.ReceiverName = account != null && !string.IsNullOrEmpty(account.FullName) ? account.FullName : Session["Username"];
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

            if (quantity < 1)
            {
                quantity = 1;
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
                    newItem.Size = size;
                    newItem.SugarLevel = sugarLevel;
                    newItem.IceLevel = iceLevel;
                    newItem.Topping = topping;
                    newItem.Price = finalPrice;
                    newItem.Quantity = quantity;

                    cart.Add(newItem);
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
                }
                else
                {
                    cart[index].Quantity = quantity;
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
                cart.RemoveAt(index);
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
            return RedirectToAction("Index", "Cart");
        }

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

            if (string.IsNullOrEmpty(receiverName) && account != null)
            {
                receiverName = string.IsNullOrEmpty(account.FullName) ? account.Username : account.FullName;
            }
            if (string.IsNullOrEmpty(phone) && account != null)
            {
                phone = account.Phone;
            }
            if (string.IsNullOrEmpty(address) && account != null)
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

            Invoices invoice = (from inv in db.Invoices
                               where inv.InvoiceId == id
                               select inv).FirstOrDefault();

            if (invoice == null)
            {
                return RedirectToAction("Index", "Product");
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
    }
}
