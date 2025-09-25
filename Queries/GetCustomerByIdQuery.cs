using MediatR;
using WebApi.Cqrs.Dapper.StructureMap.Models;

namespace WebApi.Cqrs.Dapper.StructureMap.Queries
{
    public class GetCustomerByIdQuery : IRequest<Customer>
    {
        public int Id { get; set; }
        public GetCustomerByIdQuery(int id) { Id = id; }
    }
}
