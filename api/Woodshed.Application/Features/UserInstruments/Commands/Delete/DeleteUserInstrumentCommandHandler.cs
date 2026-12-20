using MediatR;
using Woodshed.Application.Constants.Keys;
using Woodshed.Application.Contracts.Caching;
using Woodshed.Application.Contracts.Identity;
using Woodshed.Application.Contracts.Persistence;
using Woodshed.Application.Exceptions;
using Woodshed.Application.Models.Response.Common;
using Woodshed.Domain;

namespace Woodshed.Application.Features.UserInstruments.Commands.Delete;

public class DeleteUserInstrumentCommandHandler(IUnitOfWork unitOfWork, IUserAccessor userAccessor, ICacheService cache) : IRequestHandler<DeleteUserInstrumentCommand, ApiResponse<Unit>>
{
    public async Task<ApiResponse<Unit>> Handle(DeleteUserInstrumentCommand request, CancellationToken cancellationToken)
    {
        var userId = userAccessor.GetUserId();

        var response = await unitOfWork.Repository<UserInstrument>().GetFirstAsync
            (predicate: x => x.UserId.Equals(userId) && x.InstrumentId.Equals(request.InstrumentId), enableTracking: true, cancellationToken: cancellationToken)
            ?? throw new NotFoundException(nameof(UserInstrument), $"{request.InstrumentId}");

        unitOfWork.Repository<UserInstrument>().DeleteEntity(response);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        cache.Remove(CacheKeys.UserInstrument(userId));

        return new ApiResponse<Unit>();
    }
}
