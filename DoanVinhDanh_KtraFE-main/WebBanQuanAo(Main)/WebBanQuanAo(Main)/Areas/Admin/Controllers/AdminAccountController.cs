using System.Linq;
using System.Web.Mvc;
using WebBanQuanAo_Main_.Models;

namespace WebBanQuanAo_Main_.Areas.Admin.Controllers
{
    public class AdminAccountController : Controller
    {
        private DBQLQuanAoEntities db = new DBQLQuanAoEntities();

        // GET: /Admin/Login
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ thông tin.";
                return View();
            }

            var admin = db.AdminUser.FirstOrDefault(a => a.NameUser == username && a.PasswordUser == password && a.RoleUser == "Admin");
            if (admin != null)
            {
                Session["AdminUser"] = admin.NameUser;
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
            }
            ViewBag.Error = "Tên đăng nhập hoặc mật khẩu không đúng.";
            return View();
        }

        public ActionResult Logout()
        {
            Session.Remove("AdminUser");
            return RedirectToAction("Login", "AdminAccount", new { area = "Admin" });
        }
    }
}
