using System.Web.Mvc;

namespace WebBanQuanAo_Main_.Areas.Admin
{
    public class AdminAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get { return "Admin"; }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            // Map /Admin/Login to AdminAccountController.Login
            context.MapRoute(
                "Admin_default",
                "Admin/{action}/{id}",
                new { controller = "AdminAccount", action = "Login", id = UrlParameter.Optional }
            );

            context.MapRoute(
                "Admin_full",
                "Admin/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}
