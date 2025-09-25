using MediatR;
using StructureMap;
using System.Reflection;

namespace WebApi.Cqrs.Dapper.StructureMap.Infrastructure
{
    public class MediatRRegistry : Registry
    {
        public MediatRRegistry()
        {
            var assembly = Assembly.GetExecutingAssembly();

            For<IMediator>().Use<Mediator>().Singleton();

            Scan(scan =>
            {
                scan.Assembly(assembly);
                scan.ConnectImplementationsToTypesClosing(typeof(IRequestHandler<,>));
                scan.ConnectImplementationsToTypesClosing(typeof(IRequestHandler<>));
                scan.AddAllTypesOf(typeof(INotificationHandler<>));
            });

            For<ServiceFactory>().Use(ctx =>
            {
                var container = ctx.GetInstance<IContainer>();
                return t => container.TryGetInstance(t);
            }).Singleton();
        }
    }
}
