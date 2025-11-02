using System.Data;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using WebBanQuanAo_Main_.Models;

namespace WebBanQuanAo_Main_.Areas.Admin.Controllers
{
    public class ProductController : Controller
    {
        private DBQLQuanAoEntities db = new DBQLQuanAoEntities();

        private ActionResult CheckAuth()
        {
            if (Session["AdminUser"] == null)
                return RedirectToAction("Login", "AdminAccount", new { area = "Admin" });
            return null;
        }

        // GET: Admin/Product
        public ActionResult Index()
        {
            var auth = CheckAuth();
            if (auth != null) return auth;
            var products = db.Product.ToList();
            return View(products);
        }

        // GET: Admin/Product/Create
        public ActionResult Create()
        {
            var auth = CheckAuth();
            if (auth != null) return auth;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ProductID,NamePro,DecriptionPro,IDCate,Price,ImagePro")] Product product)
        {
            var auth = CheckAuth();
            if (auth != null) return auth;
            if (ModelState.IsValid)
            {
                db.Product.Add(product);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(product);
        }

        // GET: Admin/Product/Edit/5
        public ActionResult Edit(int? id)
        {
            var auth = CheckAuth();
            if (auth != null) return auth;
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            Product product = db.Product.Find(id);
            if (product == null) return HttpNotFound();
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ProductID,NamePro,DecriptionPro,IDCate,Price,ImagePro")] Product product)
        {
            var auth = CheckAuth();
            if (auth != null) return auth;
            if (ModelState.IsValid)
            {
                db.Entry(product).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(product);
        }

        // GET: Admin/Product/Delete/5
        public ActionResult Delete(int? id)
        {
            var auth = CheckAuth();
            if (auth != null) return auth;
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            Product product = db.Product.Find(id);
            if (product == null) return HttpNotFound();
            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var auth = CheckAuth();
            if (auth != null) return auth;
            Product product = db.Product.Find(id);
            db.Product.Remove(product);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
