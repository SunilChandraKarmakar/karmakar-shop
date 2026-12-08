namespace KarmakarShopBackend.Shared.Models
{
    public class FilterPageModel
    {
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public string? SortColumn { get; set; }
        public string? SortOrder { get; set; }
        public string? FilterValue { get; set; }
        public string? DropdownValue { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        // Advanced Filters based on the field name and field value.
        public Dictionary<string, string>? AdvancedFilters { get; set; }
    }
}