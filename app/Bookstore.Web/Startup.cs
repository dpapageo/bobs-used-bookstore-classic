using Microsoft.AspNetCore.Owin;

using Microsoft.AspNetCore.Builder;




namespace Bookstore.Web
{
    public class Startup
    {
        public void Configuration(IApplicationBuilder app)
        {
            // AuthenticationConfig.ConfigureAuthentication(app); // Removed: AuthenticationConfig does not exist in ASP.NET Core migration context
        }
    }
}
