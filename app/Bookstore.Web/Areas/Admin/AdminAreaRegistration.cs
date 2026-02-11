using Microsoft.AspNetCore.Mvc;


namespace Bookstore.Web.Areas.Admin
{
    // Helper class preserving original route configuration for later manual registration
    public static class AdminAreaRegistration
    {
        public const string AreaName = "Admin";
        public const string RouteName = "Admin_default";
        public const string RoutePattern = "Admin/{controller}/{action}/{id}";
        public const string DefaultAction = "Index";
        public const string DefaultId = "{id?}";
    }
}
