using AutoMapper;
using MediatR;
using Woodshed.Application.Constants.Keys;
using Woodshed.Application.Contracts.Caching;
using Woodshed.Application.Contracts.Persistence;
using Woodshed.Application.Models.Response.Common;
using Woodshed.Application.Models.Response.InstrumentProficiencies;
using Woodshed.Domain;

namespace Woodshed.Application.Features.InstrumentProficiencies.Queries.GetAll;

public class GetInstrumentProficienciesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, ICacheService cacheService) : IRequestHandler<GetInstrumentProficienciesQuery, ApiResponse<IReadOnlyList<InstrumentProficiencyResponse>>>
{
    public async Task<ApiResponse<IReadOnlyList<InstrumentProficiencyResponse>>> Handle(GetInstrumentProficienciesQuery request, CancellationToken cancellationToken)
    {
        var proficiencies = await cacheService.GetOrCreateAsync<IReadOnlyList<InstrumentProficiencyResponse>>(
            CacheKeys.InstrumentProficiency,
            async ct =>
            {
                var entities = await unitOfWork.Repository<InstrumentProficiency>().GetAsync(orderBy: x => x.OrderBy(x => x.Order), cancellationToken: ct);

                return mapper.Map<List<InstrumentProficiencyResponse>>(entities);
            },
            cancellationToken: cancellationToken
        );

        return new ApiResponse<IReadOnlyList<InstrumentProficiencyResponse>>(proficiencies!);
    }
}
