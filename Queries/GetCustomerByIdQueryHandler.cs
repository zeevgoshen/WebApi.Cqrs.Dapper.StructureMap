using System.Threading;
using System.Threading.Tasks;
using MediatR;
using WebApi.Cqrs.Dapper.StructureMap.Data;
using WebApi.Cqrs.Dapper.StructureMap.Models;

namespace WebApi.Cqrs.Dapper.StructureMap.Queries
{
    public class GetCustomerByIdQueryHandler : IRequestHandler<GetCustomerByIdQuery, Customer>
    {
        private readonly ICustomerRepository _repo;
        public GetCustomerByIdQueryHandler(ICustomerRepository repo)
        {
            _repo = repo;
        }
        public async Task<Customer> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
        {
            return await _repo.GetByIdAsync(request.Id);
        }
    }
}
