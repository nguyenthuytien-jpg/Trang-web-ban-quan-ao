using System.Linq;
using System.Web.Mvc;
using WebBanQuanAo_Main_.Models;

namespace WebBanQuanAo_Main_.Areas.Admin.Controllers
{
    public class DashboardController : Controller
    {
        private DBQLQuanAoEntities db = new DBQLQuanAoEntities();

        private ActionResult CheckAuth()
        {
            if (Session["AdminUser"] == null)
                return RedirectToAction("Login", "AdminAccount", new { area = "Admin" });
            return null;
        }

        public ActionResult Index()
        {
            var auth = CheckAuth();
            if (auth != null) return auth;
            int totalProducts = db.Product.Count();
            ViewBag.TotalProducts = totalProducts;
            return View();
        }
    }
}
