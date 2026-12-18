using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Woodshed.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseApiController : ControllerBase
    {
        private IMediator? _mediator;

        private IMediator Mediator =>
            _mediator ??= HttpContext.RequestServices.GetService<IMediator>()
                ?? throw new InvalidOperationException("IMediator service is unavailable");

        protected Task<TResponse> Send<TResponse>(IRequest<TResponse> request)
        {
            return Mediator.Send(request, HttpContext.RequestAborted);
        }
    }
}