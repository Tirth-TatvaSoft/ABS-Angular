namespace AppointmentBookingSystemCore.Helper;

public class Pagination
{
    public int PageNo { get; set; }
    public int PageSize { get; set; } 
    public int MaxPage { get; set; }
    public int Count { get; set; }
    public int Start { get; set; }
    public int End { get; set; }
    public string SortColumn { get; set; }
    public string CurrOrder { get; set; }
    public string Search { get; set; }

    public Pagination()
    {
        PageSize = 5;
        SortColumn = "";
        CurrOrder = "asc";
        Search = "";
    }

}
