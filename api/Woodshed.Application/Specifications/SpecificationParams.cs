using Woodshed.Application.Constants.Limits;

namespace Woodshed.Application.Specifications;

public abstract class SpecificationParams
{
    public string? Sort { get; set; }
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = PagingLimits.DefaultPageSize;
}