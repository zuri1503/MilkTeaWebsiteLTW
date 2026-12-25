using System.Linq;
using System.Web.Mvc;

namespace MilkTeaWebsite.Controllers
{
    public class AuthController : Controller
    {
        private readonly Entities db = new Entities();

        [HttpGet]
        public ActionResult Login()
        {
            if (Session["AccountId"] != null)
                return RedirectToAction("Index", "Product");

            return View();
        }

        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            username = (username ?? "").Trim();
            ViewBag.Username = username;

            if (username.Length == 0 || string.IsNullOrEmpty(password))
            {
                ViewBag.ErrorMessage = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.";
                return View();
            }

            var account = db.Accounts.FirstOrDefault(item => item.Username == username && item.Password == password);
            if (account == null)
            {
                ViewBag.ErrorMessage = "Sai tên đăng nhập hoặc mật khẩu.";
                return View();
            }

            SaveLogin(account);
            return RedirectToAction("Index", "Product");
        }

        [HttpGet]
        public ActionResult Register()
        {
            if (Session["AccountId"] != null)
                return RedirectToAction("Profile");

            return View();
        }

        [HttpPost]
        public ActionResult Register(string username, string password, string confirmPassword, string fullName, string phone, string address)
        {
            username = (username ?? "").Trim();
            fullName = (fullName ?? "").Trim();
            phone = (phone ?? "").Trim();
            address = (address ?? "").Trim();

            ViewBag.Username = username;
            ViewBag.FullName = fullName;
            ViewBag.Phone = phone;
            ViewBag.Address = address;

            if (username.Length == 0 || string.IsNullOrEmpty(password))
                ViewBag.ErrorMessage = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.";
            else if (password != confirmPassword)
                ViewBag.ErrorMessage = "Mật khẩu xác nhận không khớp.";
            else if (db.Accounts.Any(account => account.Username == username))
                ViewBag.ErrorMessage = "Tên đăng nhập đã tồn tại, vui lòng chọn tên khác.";

            if (ViewBag.ErrorMessage != null)
                return View();

            var newAccount = new Accounts
            {
                Username = username,
                Password = password,
                FullName = fullName,
                Phone = phone,
                Address = address
            };

            db.Accounts.Add(newAccount);
            db.SaveChanges();
            SaveLogin(newAccount);
            return RedirectToAction("Index", "Product");
        }

        [HttpGet]
        public new ActionResult Profile()
        {
            var account = GetCurrentAccount();
            if (account == null)
                return RedirectToAction("Login");

            LoadAccountStats(account.AccountId);
            return View(account);
        }

        [HttpPost]
        public new ActionResult Profile(string fullName, string phone, string address)
        {
            var account = GetCurrentAccount();
            if (account == null)
                return RedirectToAction("Login");

            account.FullName = (fullName ?? "").Trim();
            account.Phone = (phone ?? "").Trim();
            account.Address = (address ?? "").Trim();
            db.SaveChanges();

            Session["FullName"] = account.FullName;
            ViewBag.SuccessMessage = "Cập nhật thông tin tài khoản thành công.";
            LoadAccountStats(account.AccountId);
            return View(account);
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }

        private Accounts GetCurrentAccount()
        {
            int? accountId = Session["AccountId"] as int?;
            if (!accountId.HasValue)
                return null;

            var account = db.Accounts.Find(accountId.Value);
            if (account == null)
                Session.Clear();

            return account;
        }

        private void SaveLogin(Accounts account)
        {
            Session["AccountId"] = account.AccountId;
            Session["Username"] = account.Username;
            Session["FullName"] = account.FullName;
        }

        private void LoadAccountStats(int accountId)
        {
            var invoices = db.Invoices.Where(invoice => invoice.AccountId == accountId);
            ViewBag.OrderCount = invoices.Count();
            ViewBag.TotalSpent = invoices.Sum(invoice => (decimal?)invoice.TotalAmount) ?? 0m;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();

            base.Dispose(disposing);
        }
    }
}
