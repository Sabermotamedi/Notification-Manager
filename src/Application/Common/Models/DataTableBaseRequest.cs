using System.Text.Json.Serialization;
using NotificationManager.Application.Common.Converters;

namespace NotificationManager.Application.Common.Models;

public class DataTableBaseRequest
{
    public int Draw { get; set; }
    public List<Column> Columns { get; set; } = new();
    public List<Order> Order { get; set; } = new();
    public int Start { get; set; }
    public int Length { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public Search Search { get; set; } = new();
    public string? SearchTerm { get; set; }
}

public class Column
{
    [JsonConverter(typeof(StringConverter))]
    public string? Data { get; set; }
    public string? Name { get; set; }
    public bool Searchable { get; set; }
    public bool Orderable { get; set; }
    public Search Search { get; set; } = new();
}

public class Order
{
    public int Column { get; set; }
    public string? Dir { get; set; }
    public string? Name { get; set; }
}

public class Search
{
    public string? Value { get; set; }
    public bool Regex { get; set; }
    public List<string> Fixed { get; set; } = new();
}

