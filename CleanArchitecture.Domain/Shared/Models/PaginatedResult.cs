using Newtonsoft.Json;

namespace CleanArchitecture.Domain.Shared.Models;

public class PaginatedResult<T> : Result<List<T>>
{
    [JsonProperty("pageNumber")]
    public int PageNumber { get; private set; }

    [JsonProperty("pageSize")]
    public int PageSize { get; private set; }

    [JsonProperty("totalCount")]
    public int TotalCount { get; private set; }

    [JsonProperty("totalPages")]
    public int TotalPages { get; private set; }

    private PaginatedResult() { }

    public static PaginatedResult<T> Create(
        List<T> items,
        int pageNumber,
        int pageSize,
        int totalCount,
        string? message = null)
    {
        return new PaginatedResult<T>
        {
            IsSuccess = true,
            StatusCode = 200,
            Message = message,
            Data = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        };
    }
}