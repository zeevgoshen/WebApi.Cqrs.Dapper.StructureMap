using System.Threading.Tasks;
using WebApi.Cqrs.Dapper.StructureMap.Models;

namespace WebApi.Cqrs.Dapper.StructureMap.Data
{
    public interface ICustomerRepository
    {
        Task<int> CreateAsync(Customer c);
        Task<Customer> GetByIdAsync(int id);
    }
}
