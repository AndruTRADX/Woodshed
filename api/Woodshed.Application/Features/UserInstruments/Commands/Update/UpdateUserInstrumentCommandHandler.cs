using MediatR;
using Woodshed.Application.Constants.Keys;
using Woodshed.Application.Contracts.Caching;
using Woodshed.Application.Contracts.Identity;
using Woodshed.Application.Contracts.Persistence;
using Woodshed.Application.Exceptions;
using Woodshed.Application.Models.Response.Common;
using Woodshed.Domain;

namespace Woodshed.Application.Features.UserInstruments.Commands.Update;

public class UpdateUserInstrumentCommandHandler(IUnitOfWork unitOfWork, IUserAccessor userAccessor, ICacheService cache) : IRequestHandler<UpdateUserInstrumentCommand, ApiResponse<Unit>>
{
    public async Task<ApiResponse<Unit>> Handle(UpdateUserInstrumentCommand request, CancellationToken cancellationToken)
    {
        var userId = userAccessor.GetUserId();

        var userInstrument = await unitOfWork.Repository<UserInstrument>().GetFirstAsync
            (predicate: x => x.UserId.Equals(userId) && x.InstrumentId.Equals(request.InstrumentId), enableTracking: true, cancellationToken: cancellationToken)
            ?? throw new NotFoundException(nameof(UserInstrument), $"{request.InstrumentId}");

        userInstrument.Update(request.Request.ProficiencyId, request.Request.StartedPlayingAt);

        unitOfWork.Repository<UserInstrument>().UpdateEntity(userInstrument);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        cache.Remove(CacheKeys.UserInstrument(userId));

        return new ApiResponse<Unit>();
    }
}
