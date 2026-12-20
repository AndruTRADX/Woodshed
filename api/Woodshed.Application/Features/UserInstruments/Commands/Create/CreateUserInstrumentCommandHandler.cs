using MediatR;
using Woodshed.Application.Constants.Keys;
using Woodshed.Application.Contracts.Caching;
using Woodshed.Application.Contracts.Identity;
using Woodshed.Application.Contracts.Persistence;
using Woodshed.Application.Exceptions;
using Woodshed.Application.Models.Response.Common;
using Woodshed.Domain;

namespace Woodshed.Application.Features.UserInstruments.Commands.Create;

public class CreateUserInstrumentCommandHandler(IUnitOfWork unitOfWork, IUserAccessor userAccessor, ICacheService cache) : IRequestHandler<CreateUserInstrumentCommand, ApiResponse<Unit>>
{
    public async Task<ApiResponse<Unit>> Handle(CreateUserInstrumentCommand request, CancellationToken cancellationToken)
    {
        var userId = userAccessor.GetUserId();

        _ = await unitOfWork.Repository<Instrument>().GetFirstAsync(predicate: x => x.Id == request.Request.InstrumentId, cancellationToken: cancellationToken)
            ?? throw new NotFoundException(nameof(Instrument), request.Request.InstrumentId);
        
        _ = await unitOfWork.Repository<InstrumentProficiency>().GetFirstAsync(predicate: x => x.Code == request.Request.ProficiencyId, cancellationToken: cancellationToken)
            ?? throw new NotFoundException(nameof(InstrumentProficiency), request.Request.ProficiencyId);

        var userInstrument = UserInstrument.Create(
            userId,
            request.Request.InstrumentId,
            request.Request.ProficiencyId,
            request.Request.StartedPlayingAt);

        unitOfWork.Repository<UserInstrument>().AddEntity(userInstrument);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        cache.Remove(CacheKeys.UserInstrument(userId));

        return new ApiResponse<Unit>();
    }
}