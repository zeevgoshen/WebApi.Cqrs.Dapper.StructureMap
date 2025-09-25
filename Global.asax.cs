using System.Web.Http;
using WebApi.Cqrs.Dapper.StructureMap.Infrastructure;
using System.Configuration;

namespace WebApi.Cqrs.Dapper.StructureMap
{
    public class WebApiApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            GlobalConfiguration.Configure(WebApiConfig.Register);
            var conn = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            StructureMapWebApi.Start(GlobalConfiguration.Configuration, conn);
        }
    }
}
