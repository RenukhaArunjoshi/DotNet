using System.Web;
using System.Web.Http;
namespace LoanApi
{
    public class WebApiApplication : HttpApplication
    {
        protected void Application_Start() { GlobalConfiguration.Configure(WebApiConfig.Register); }
    }
}
