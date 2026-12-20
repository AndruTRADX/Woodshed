using AutoMapper;
using MediatR;
using Woodshed.Application.Contracts.Persistence;
using Woodshed.Application.Models.Response.Common;
using Woodshed.Application.Models.Response.Photos;
using Woodshed.Application.Specifications.Photos;
using Woodshed.Domain;

namespace Woodshed.Application.Features.Account.Queries.GetPagedPhotos;

public class GetPagedAccountPhotosQueryHandler(IMapper mapper, IUnitOfWork unitOfWork) : IRequestHandler<GetPagedAccountPhotosQuery, ApiResponse<PagedResponse<PhotoResponse>>>
{
    public async Task<ApiResponse<PagedResponse<PhotoResponse>>> Handle(GetPagedAccountPhotosQuery request, CancellationToken cancellationToken)
    {
        var spec = new PhotoSpecification(request);
        var response = await unitOfWork.Repository<Photo>().GetAllWithSpec(spec, cancellationToken);

        var specCount = new PhotoCountSpecification(request);
        var totalCount = await unitOfWork.Repository<Photo>().CountAsync(specCount, cancellationToken);

        var data = mapper.Map<IReadOnlyList<Photo>, IReadOnlyList<PhotoResponse>>(response);

        return new ApiResponse<PagedResponse<PhotoResponse>>(PagedResponse<PhotoResponse>.Create(data, totalCount, request));
    }
}