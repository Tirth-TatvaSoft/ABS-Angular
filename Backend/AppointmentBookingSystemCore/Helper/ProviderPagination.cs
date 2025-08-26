namespace AppointmentBookingSystemCore.Helper;

public class ProviderPagination : Pagination
{
    public int ServiceId { get; set; }
    public ProviderPagination()
    {
        ServiceId = 0;
    }
}
