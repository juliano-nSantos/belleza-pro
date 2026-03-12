namespace BellezaPro.Shared.Models
{
    public class GridDataResult<T> where T : class
    {
        public string Search { get; set; }
        public List<GridFilter> Filters { get; set; } = new();
        public List<string> Columns { get; set; } = new();
        public List<T> Rows { get; set; } = new();
        public int Length { get; set; }
        public int Page { get; set; }
        public int TotalRecords { get; set; }
        public int TotalPages { get; set; }
    }

    public class GridFilter
    {
        public GridFilter() { }

        public GridFilter(string key, string label)
        {
            Key = key;
            Label = label;
        }

        public string Key { get; set; }
        public string Label { get; set; }
        public string Value { get; set; }
    }
}
