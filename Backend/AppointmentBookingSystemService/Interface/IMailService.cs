


namespace AppointmentBookingSystemService.Interface;

public interface IMailService
{
    public Task<bool> SendEmail(string toemail, string emailBody);
    public Task<string> GetEmailBodyAsync(string templateName);
    public Task SendReminderEmail(string customerEmail, string customerName, string providerName, string providerPhoneNo, string service, DateTime startTimeUtc);
    public Task SendBookingEmail(string customerEmail, string customerName, string providerName, string providerPhoneNo, string service, DateTime startTimeUtc);
    public Task SendRescheduleEmail(string customerEmail, string customerName, string providerName, string providerPhoneNo, string service, DateTime startTimeUtc);
    public Task SendCancelEmail(string customerEmail, string customerName, string providerName, string providerPhoneNo, string service, DateTime startTimeUtc);
    public Task SendFeedbackEmail(string customerEmail, string customerName, string providerName, string providerPhoneNo, string service, DateTime startTimeUtc, int appointmentId);
}
