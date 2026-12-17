using System.Linq;
using System.Web.Mvc;

namespace MilkTeaWebsite.Controllers
{
    public class AuthController : Controller
    {
        Entities db = new Entities();

        private void LoadAccountStats(int accountId)
        {
            ViewBag.OrderCount = (from i in db.Invoices
                                  where i.AccountId == accountId
                                  select i).Count();
            ViewBag.TotalSpent = (from i in db.Invoices
                                  where i.AccountId == accountId
                                  select (decimal?)i.TotalAmount).Sum() ?? 0;
        }

        [HttpGet]
        public ActionResult Login()
        {
            if (Session["AccountId"] != null)
            {
                return RedirectToAction("Index", "Product");
            }
            return View();
        }

        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            string cleanUsername = username != null ? username.Trim() : "";
            ViewBag.Username = cleanUsername;

            if (string.IsNullOrWhiteSpace(cleanUsername) || string.IsNullOrEmpty(password))
            {
                ViewBag.ErrorMessage = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.";
                return View();
            }

            Accounts account = (from a in db.Accounts
                                where a.Username == cleanUsername && a.Password == password
                                select a).FirstOrDefault();

            if (account == null)
            {
                ViewBag.ErrorMessage = "Sai tên đăng nhập hoặc mật khẩu.";
                return View();
            }

            Session["AccountId"] = account.AccountId;
            Session["Username"] = account.Username;
            Session["FullName"] = account.FullName;

            return RedirectToAction("Index", "Product");
        }

        [HttpGet]
        public ActionResult Register()
        {
            if (Session["AccountId"] != null)
            {
                return RedirectToAction("Profile", "Auth");
            }
            return View();
        }

        [HttpPost]
        public ActionResult Register(string username, string password, string confirmPassword, string fullName, string phone, string address)
        {
            string cleanUsername = username != null ? username.Trim() : "";
            string cleanFullName = fullName != null ? fullName.Trim() : "";
            string cleanPhone = phone != null ? phone.Trim() : "";
            string cleanAddress = address != null ? address.Trim() : "";

            ViewBag.Username = cleanUsername;
            ViewBag.FullName = cleanFullName;
            ViewBag.Phone = cleanPhone;
            ViewBag.Address = cleanAddress;

            if (string.IsNullOrWhiteSpace(cleanUsername) || string.IsNullOrEmpty(password))
            {
                ViewBag.ErrorMessage = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.";
                return View();
            }

            if (password != confirmPassword)
            {
                ViewBag.ErrorMessage = "Mật khẩu xác nhận không khớp.";
                return View();
            }

            Accounts existing = (from a in db.Accounts
                                 where a.Username == cleanUsername
                                 select a).FirstOrDefault();

            if (existing != null)
            {
                ViewBag.ErrorMessage = "Tên đăng nhập đã tồn tại, vui lòng chọn tên khác.";
                return View();
            }

            Accounts newAccount = new Accounts();
            newAccount.Username = cleanUsername;
            newAccount.Password = password;
            newAccount.FullName = cleanFullName;
            newAccount.Phone = cleanPhone;
            newAccount.Address = cleanAddress;

            db.Accounts.Add(newAccount);
            db.SaveChanges();

            Session["AccountId"] = newAccount.AccountId;
            Session["Username"] = newAccount.Username;
            Session["FullName"] = newAccount.FullName;

            return RedirectToAction("Index", "Product");
        }

        [HttpGet]
        public new ActionResult Profile()
        {
            if (Session["AccountId"] == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            int accountId = (int)Session["AccountId"];
            Accounts account = (from a in db.Accounts
                                where a.AccountId == accountId
                                select a).FirstOrDefault();

            if (account == null)
            {
                Session.Clear();
                return RedirectToAction("Login", "Auth");
            }

            LoadAccountStats(accountId);
            return View(account);
        }

        [HttpPost]
        public new ActionResult Profile(string fullName, string phone, string address)
        {
            if (Session["AccountId"] == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            int accountId = (int)Session["AccountId"];
            Accounts account = (from a in db.Accounts
                                where a.AccountId == accountId
                                select a).FirstOrDefault();

            if (account == null)
            {
                Session.Clear();
                return RedirectToAction("Login", "Auth");
            }

            account.FullName = fullName != null ? fullName.Trim() : "";
            account.Phone = phone != null ? phone.Trim() : "";
            account.Address = address != null ? address.Trim() : "";
            db.SaveChanges();

            Session["FullName"] = account.FullName;
            ViewBag.SuccessMessage = "Cập nhật thông tin tài khoản thành công.";
            LoadAccountStats(accountId);

            return View(account);
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login", "Auth");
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
