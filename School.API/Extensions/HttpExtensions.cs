using System.Text.Json;
using SchoolAPI.Models;

namespace SchoolAPI.Extensions;

public static class HttpExtensions
{
    public static void AddPaginationHeaders(this HttpResponse response, PaginationHeader header)
    {
        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        };
        response.Headers["Pagination"] = JsonSerializer.Serialize(header, jsonOptions);
        response.Headers.Append("Access-Control-Expose-Headers", "Pagination");
    }
}