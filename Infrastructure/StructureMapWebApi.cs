using StructureMap;
using StructureMap.WebApi.DependencyResolver;
using System.Web.Http;
using WebApi.Cqrs.Dapper.StructureMap.Data;
using FluentValidation;

namespace WebApi.Cqrs.Dapper.StructureMap.Infrastructure
{
    public static class StructureMapWebApi
    {
        public static void Start(HttpConfiguration config, string connectionString)
        {
            var container = new Container(c =>
            {
                c.AddRegistry<MediatRRegistry>();

                c.For<DbConnectionFactory>().Use(new DbConnectionFactory(connectionString)).Singleton();
                c.For<ICustomerRepository>().Use<CustomerRepository>().Transient();

                // validators
                c.Scan(s =>
                {
                    s.AssemblyContainingType<StructureMapWebApi>();
                    s.ConnectImplementationsToTypesClosing(typeof(IValidator<>));
                });
            });

            config.DependencyResolver = new StructureMapWebApiDependencyResolver(container);
        }
    }
}
