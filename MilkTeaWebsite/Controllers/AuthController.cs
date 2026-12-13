using System.Linq;
using System.Web.Mvc;

namespace MilkTeaWebsite.Controllers
{
    public class AuthController : Controller
    {
        Entities db = new Entities();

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
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ViewBag.ErrorMessage = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.";
                return View();
            }

            Accounts account = (from a in db.Accounts
                               where a.Username == username && a.Password == password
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
            return View();
        }

        [HttpPost]
        public ActionResult Register(string username, string password, string confirmPassword, string fullName, string phone, string address)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ViewBag.ErrorMessage = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.";
                return View();
            }

            if (password != confirmPassword)
            {
                ViewBag.ErrorMessage = "Mật khẩu xác nhận không khớp.";
                return View();
            }

            string cleanUsername = username.Trim();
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
            newAccount.FullName = fullName;
            newAccount.Phone = phone;
            newAccount.Address = address;

            db.Accounts.Add(newAccount);
            db.SaveChanges();

            Session["AccountId"] = newAccount.AccountId;
            Session["Username"] = newAccount.Username;
            Session["FullName"] = newAccount.FullName;

            return RedirectToAction("Index", "Product");
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login", "Auth");
        }
    }
}
