using NotificationManager.Application.Common.Models;

namespace NotificationManager.Application.Common.Mappings;

public static class MappingExtensions
{
    public static Task<PaginatedList<TDestination>> PaginatedListAsync<TDestination>(this IQueryable<TDestination> queryable, int pageNumber, int pageSize, CancellationToken cancellationToken = default) where TDestination : class
        => PaginatedList<TDestination>.CreateAsync(queryable.AsNoTracking(), pageNumber, pageSize, cancellationToken);

    public static Task<DataTablesResponseOfficial<TDestination>> DataTablesMetronicListAsync<TDestination>(this IQueryable<TDestination> queryable, int startIndex, int length) where TDestination : class
        => DataTablesResponseOfficial<TDestination>.CreateAsync(queryable.AsNoTracking(), startIndex, length);

    public static Task<List<TDestination>> ProjectToListAsync<TDestination>(this IQueryable queryable, IConfigurationProvider configuration, CancellationToken cancellationToken = default) where TDestination : class
        => queryable.ProjectTo<TDestination>(configuration).AsNoTracking().ToListAsync(cancellationToken);
}
