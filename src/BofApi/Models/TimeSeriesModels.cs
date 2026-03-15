namespace BofApi.Models;

public class BofObservationResponse
{
    public int CurrentPage { get; set; }
    public int TotalPages { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public List<BofObservationSeries> Items { get; set; } = new();
}

public class BofObservationSeries
{
    public string Dataset { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public List<BofObservation> Observations { get; set; } = new();
}

public class BofObservation
{
    public string Period { get; set; } = string.Empty;
    public string PeriodCode { get; set; } = string.Empty;
    public decimal? Value { get; set; }
}

public class ObservationItem
{
    public string SeriesName { get; set; } = string.Empty;
    public string Denomination { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public string Period { get; set; } = string.Empty;
    public decimal? Value { get; set; }
}
