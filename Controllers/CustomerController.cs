using System.Threading.Tasks;
using System.Web.Http;
using MediatR;
using WebApi.Cqrs.Dapper.StructureMap.Commands;
using WebApi.Cqrs.Dapper.StructureMap.Queries;

namespace WebApi.Cqrs.Dapper.StructureMap.Controllers
{
    [RoutePrefix("api/customers")]
    public class CustomerController : ApiController
    {
        private readonly IMediator _mediator;

        public CustomerController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost, Route("")]
        public async Task<IHttpActionResult> Create(CreateCustomerCommand cmd)
        {
            // Model is automatically validated by FluentValidation + Web API pipeline
            var id = await _mediator.Send(cmd);
            return Created($"/api/customers/{id}", new { Id = id });
        }

        [HttpGet, Route("{id:int}")]
        public async Task<IHttpActionResult> Get(int id)
        {
            var customer = await _mediator.Send(new GetCustomerByIdQuery(id));
            if (customer == null) return NotFound();
            return Ok(customer);
        }
    }
}
