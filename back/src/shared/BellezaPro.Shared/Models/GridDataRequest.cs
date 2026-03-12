namespace BellezaPro.Shared.Models
{
    public class GridDataRequest
    {
        public GridDataRequest() { }

        public GridDataRequest(int pageNumber, int length, int start, string? search)
        {
            PageNumber = pageNumber;
            Length = length;
            Start = start;
            Search = search;
        }

        public int Start { get; set; }
        public int Length { get; set; }
        public string? Search { get; set; }
        public int PageNumber { get; set; }
        public List<GridFilter> Filters { get; set; } = new();

        public void SetFilters(GridFilter filter)
        {
            Filters.Add(filter);
        }
    }
}
