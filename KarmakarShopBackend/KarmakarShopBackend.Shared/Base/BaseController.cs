namespace KarmakarShopBackend.Shared.Base
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    internal class BaseController : ControllerBase
    {
        private IMediator? _mediator;
        protected IMediator Mediator => _mediator ??= HttpContext.RequestServices.GetService<IMediator>()!;
    }
}