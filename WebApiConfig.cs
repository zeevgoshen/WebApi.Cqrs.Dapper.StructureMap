using System.Web.Http;
using FluentValidation.WebApi;

namespace WebApi.Cqrs.Dapper.StructureMap
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );

            // Automatic FluentValidation integration
            FluentValidationModelValidatorProvider.Configure(config);
        }
    }
}
