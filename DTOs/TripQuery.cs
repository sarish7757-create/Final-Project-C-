using System.ComponentModel.DataAnnotations;

namespace TripPlanner.DTOs
{
    public class TripQuery
    {
        public const int MaxPageSize = 50;

        public string? Destination { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "MinPrice cannot be negative")]
        public decimal? MinPrice { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "MaxPrice cannot be negative")]
        public decimal? MaxPrice { get; set; }

        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        [RegularExpression("(?i)^(date|price)$", ErrorMessage = "SortBy must be 'date' or 'price'")]
        public string? SortBy { get; set; }

        [RegularExpression("(?i)^(asc|desc)$", ErrorMessage = "SortDir must be 'asc' or 'desc'")]
        public string? SortDir { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Page must be 1 or greater")]
        public int Page { get; set; } = 1;

        [Range(1, MaxPageSize, ErrorMessage = "PageSize must be between 1 and 50")]
        public int PageSize { get; set; } = 10;
    }
}
