using System.Threading;
using System.Threading.Tasks;
using MediatR;
using WebApi.Cqrs.Dapper.StructureMap.Data;
using WebApi.Cqrs.Dapper.StructureMap.Models;

namespace WebApi.Cqrs.Dapper.StructureMap.Commands
{
    public class CreateCustomerCommandHandler : IRequestHandler<CreateCustomerCommand, int>
    {
        private readonly ICustomerRepository _repo;
        public CreateCustomerCommandHandler(ICustomerRepository repo)
        {
            _repo = repo;
        }
        public async Task<int> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
        {
            var customer = new Customer
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email
            };
            return await _repo.CreateAsync(customer);
        }
    }
}
