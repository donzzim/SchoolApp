using System.ComponentModel.DataAnnotations;

namespace SchoolAPI.Models;

public class PaginationParams
{
    [Range(1, int.MaxValue, ErrorMessage = "PageNumber deve ser maior ou igual a 1")]
    public int PageNumber { get; set; } = 1;
    [Range(1, 50, ErrorMessage = "PageSize deve estar entre 1 e 50")]
    public int PageSize { get; set; } = 10;
}