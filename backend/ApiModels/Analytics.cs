namespace RUG.WebEng.Group30.Backend.ApiModels;

public class AverageAmountResponse
{
    public required string City { get; set; }
    public required int Year { get; set; }
    public required int Month { get; set; }
    public required decimal AverageAmount { get; set; }
    public object ToCSV() => new { City, Year, Month, AverageAmount };
}

public class TotalAmountResponse
{
    public required string State { get; set; }
    public required DateTime Date { get; set; }
    public required decimal TotalAmount { get; set; }
    public object ToCSV() => new { State, Date, TotalAmount };
}
