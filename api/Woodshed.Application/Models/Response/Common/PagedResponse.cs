using Woodshed.Application.Specifications;

namespace Woodshed.Application.Models.Response.Common;

public class PagedResponse<T> where T : class
{
    public int Count { get; set; }
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
    public int PageCount { get; set; }
    public IReadOnlyList<T> Data { get; set; } = [];

    public static PagedResponse<T> Create(IReadOnlyList<T> data, int totalCount, SpecificationParams specParams) => new()
    {
        Count = totalCount,
        Data = data,
        PageIndex = specParams.PageIndex,
        PageSize = specParams.PageSize,
        PageCount = (int)Math.Ceiling((double)totalCount / specParams.PageSize),
    };
}
