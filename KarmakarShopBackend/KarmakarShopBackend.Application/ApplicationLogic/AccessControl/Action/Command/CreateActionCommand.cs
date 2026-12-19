using KarmakarShopBackend.Application.ApplicationLogic.AccessControl.Action.Model;
using KarmakarShopBackend.Database.DatabaseContext;
using KarmakarShopBackend.Shared.ErrorMessages;
using MediatR;
using System.Security.Claims;

namespace KarmakarShopBackend.Application.ApplicationLogic.AccessControl.Action.Command
{
    public class CreateActionCommand : ActionCreateModel, IRequest<bool>
    {
        public class Handler : IRequestHandler<CreateActionCommand, bool>
        {
            private readonly IHttpContextAccessor _httpContextAccessor;
            private readonly DatabaseContext _db;
            private readonly IMapper _mapper;

            public Handler(
                IHttpContextAccessor httpContextAccessor,
                DatabaseContext db,
                IMapper mapper)
            {
                _httpContextAccessor = httpContextAccessor;
                _db = db;
                _mapper = mapper;
            }

            public async Task<bool> Handle(CreateActionCommand request, CancellationToken cancellationToken)
            {
                // Retrieve the user's Id from the current HTTP context
                var userId = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Name)?.Value;

                // Check if the user Id is null or not
                if (string.IsNullOrEmpty(userId) || string.IsNullOrWhiteSpace(userId))
                    throw new UnauthorizedAccessException(ProvideErrorMessage.UserNotAuthenticated);

                // Start Transaction
                await _db.BeginTransactionAsync(cancellationToken);

                try
                {
                    // Create action
                    var action = _mapper.Map<KarmakarShopBackend.Model.AccessControl.Action>(request);

                    await _db.Actions.AddAsync(action, cancellationToken);
                    await _db.SaveChangesAsync(cancellationToken);
                    await _db.CommitTransactionAsync(cancellationToken);

                    return true;
                }
                catch
                {
                    await _db.RollbackTransactionAsync(cancellationToken);
                    return false;
                }
            }
        }
    }
}