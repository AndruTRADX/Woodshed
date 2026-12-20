using AutoMapper;
using AutoMapper.QueryableExtensions;

namespace Woodshed.Application.Mappings;

public static class MapperExtensions
{
    public static Func<IQueryable<TSource>, IQueryable<TResult>> ProjectionTo<TSource, TResult>(this IMapper mapper, string? currentUserId = null) =>
        query => query.ProjectTo<TResult>(mapper.ConfigurationProvider, MappingProfiles.Parameters(currentUserId));
}
