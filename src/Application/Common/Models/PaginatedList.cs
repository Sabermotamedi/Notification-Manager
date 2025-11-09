namespace NotificationManager.Application.Common.Models;

public class PaginatedList<T>
{
    public IReadOnlyCollection<T> Items { get; }
    public int PageNumber { get; }
    public int TotalPages { get; }
    public int TotalCount { get; }

    public PaginatedList(IReadOnlyCollection<T> items, int count, int pageNumber, int pageSize)
    {
        PageNumber = pageNumber;
        TotalPages = (int)Math.Ceiling(count / (double)pageSize);
        TotalCount = count;
        Items = items;
    }

    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;

    public static async Task<PaginatedList<T>> CreateAsync(IQueryable<T> source, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var count = await source.CountAsync(cancellationToken);
        var items = await source.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);

        return new PaginatedList<T>(items, count, pageNumber, pageSize);
    }
}

public class DataTablesResponse<T>
{
    public IReadOnlyCollection<T> Data { get; }
    public int? Draw { get; set; }
    public int PageNumber { get; }
    public int RecordsTotal { get; set; }
    public int RecordsFiltered { get; set; }
    public string? OrderColumnName { get; set; }
    public int TotalPages { get; }
    public int TotalCount { get; }

    public DataTablesResponse(IReadOnlyCollection<T> items, int count, int pageNumber, int pageSize)
    {
        PageNumber = pageNumber;
        TotalPages = (int)Math.Ceiling(count / (double)pageSize);
        TotalCount = count;
        RecordsTotal = count;
        Data = items;
    }

    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;

    public static async Task<DataTablesResponse<T>> CreateAsync(IQueryable<T> source, int pageNumber, int pageSize)
    {
        var count = await source.CountAsync();
        var items = await source.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

        return new DataTablesResponse<T>(items, count, pageNumber, pageSize);
    }
}

public class DataTablesResponseOfficial<T>
{
    public IReadOnlyCollection<T> Data { get; }
    public int? Draw { get; set; }
    public int Start { get; }
    public int Length { get; }
    public int RecordsTotal { get; set; }
    public int RecordsFiltered { get; set; }
    public string? OrderColumnName { get; set; }
    public int TotalPages { get; }
    public int TotalCount { get; }

    public DataTablesResponseOfficial(IReadOnlyCollection<T> items, int count, int start, int length)
    {
        Start = start;
        Length = length;
        TotalCount = count;
        RecordsTotal = count;
        RecordsFiltered = items.Count;
        TotalPages = (int)Math.Ceiling(count / (double)length);
        Data = items;
    }

    public bool HasPreviousPage => Start > 0;
    public bool HasNextPage => (Start + Length) < TotalCount;

    public static async Task<DataTablesResponseOfficial<T>> CreateAsync(IQueryable<T> source, int start, int length)
    {
        var count = await source.CountAsync();
        var items = await source.Skip(start).Take(length).ToListAsync();

        return new DataTablesResponseOfficial<T>(items, count, start, length);
    }

    public static DataTablesResponseOfficial<T> CreateAsync(List<T> source, int start, int length)
    {
        var count = source.Count;
        var items = source.Skip(start).Take(length).ToList();

        return new DataTablesResponseOfficial<T>(items, count, start, length);
    }
}
