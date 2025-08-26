using System.Net;
using System.Net.Mail;
using AppointmentBookingSystemService.Interface;
using Microsoft.Extensions.Configuration;

namespace AppointmentBookingSystemService.Implementation;

public class MailService : IMailService
{

    private readonly IConfiguration _config;

    public MailService(IConfiguration config)
    {
        _config = config;
    }
    public async Task<bool> SendEmail(string toemail, string emailBody)
    {

        string smtpEmail = _config.GetValue<string>("SMTPCredentials:Email");
        string smtpappPass = _config.GetValue<string>("SMTPCredentials:AppPass");
        string smtphost = _config.GetValue<string>("SMTPCredentials:Host");

        SmtpClient smtpclient = new SmtpClient(smtphost)
        {
            Port = 587,
            Credentials = new NetworkCredential(smtpEmail, smtpappPass),
            EnableSsl = true,

        };

        MailMessage mail = new MailMessage
        {
            From = new MailAddress(smtpEmail),
            Subject = "Appointment Booking System",
            Body = emailBody,
            IsBodyHtml = true,

        };
        mail.To.Add(toemail);
        await smtpclient.SendMailAsync(mail);
        return true;

    }

    public async Task<string> GetEmailBodyAsync(string templateName)
    {
        string templatePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "MailTemplate", templateName);
        return await File.ReadAllTextAsync(templatePath);
    }


    #region Appointment Mails
    public async Task SendBookingEmail(string customerEmail, string customerName, string providerName, string providerPhoneNo, string service, DateTime startTimeUtc)
    {
        string emailBody = await GetEmailBodyAsync("AppointmentBookingCustomer.html");
        emailBody = emailBody.Replace("{{date}}", startTimeUtc.Date.ToString("dd/MM/yyyy"));
        emailBody = emailBody.Replace("{{startTime}}", TimeOnly.FromDateTime(startTimeUtc).ToString());
        emailBody = emailBody.Replace("{{customerName}}", customerName);
        emailBody = emailBody.Replace("{{providerName}}", providerName);
        emailBody = emailBody.Replace("{{providerPhoneNo}}", providerPhoneNo);
        emailBody = emailBody.Replace("{{service}}", service);
        await SendEmail(customerEmail, emailBody);
    }

    public async Task SendReminderEmail(string customerEmail, string customerName, string providerName, string providerPhoneNo, string service, DateTime startTimeUtc)
    {
        string emailBody = await GetEmailBodyAsync("AppointmentRemainder.html");
        emailBody = emailBody.Replace("{{date}}", startTimeUtc.Date.ToString("dd/MM/yyyy"));
        emailBody = emailBody.Replace("{{startTime}}", TimeOnly.FromDateTime(startTimeUtc).ToString());
        emailBody = emailBody.Replace("{{customerName}}", customerName);
        emailBody = emailBody.Replace("{{providerName}}", providerName);
        emailBody = emailBody.Replace("{{providerPhoneNo}}", providerPhoneNo);
        emailBody = emailBody.Replace("{{service}}", service);
        await SendEmail(customerEmail, emailBody);
    }

    public async Task SendRescheduleEmail(string customerEmail, string customerName, string providerName, string providerPhoneNo, string service, DateTime startTimeUtc)
    {
        string emailBody = await GetEmailBodyAsync("AppointmentRemainder.html");
        emailBody = emailBody.Replace("{{date}}", startTimeUtc.Date.ToString("dd/MM/yyyy"));
        emailBody = emailBody.Replace("{{startTime}}", TimeOnly.FromDateTime(startTimeUtc).ToString());
        emailBody = emailBody.Replace("{{customerName}}", customerName);
        emailBody = emailBody.Replace("{{providerName}}", providerName);
        emailBody = emailBody.Replace("{{providerPhoneNo}}", providerPhoneNo);
        emailBody = emailBody.Replace("{{service}}", service);
        await SendEmail(customerEmail, emailBody);
    }

    public async Task SendCancelEmail(string customerEmail, string customerName, string providerName, string providerPhoneNo, string service, DateTime startTimeUtc)
    {
        string emailBody = await GetEmailBodyAsync("AppointmentCancel.html");
        emailBody = emailBody.Replace("{{date}}", startTimeUtc.Date.ToString("dd/MM/yyyy"));
        emailBody = emailBody.Replace("{{startTime}}", TimeOnly.FromDateTime(startTimeUtc).ToString());
        emailBody = emailBody.Replace("{{customerName}}", customerName);
        emailBody = emailBody.Replace("{{providerName}}", providerName);
        emailBody = emailBody.Replace("{{providerPhoneNo}}", providerPhoneNo);
        emailBody = emailBody.Replace("{{service}}", service);
        await SendEmail(customerEmail, emailBody);
    }

    public async Task SendFeedbackEmail(string customerEmail, string customerName, string providerName, string providerPhoneNo, string service, DateTime startTimeUtc, int appointmentId)
    {
        string emailBody = await GetEmailBodyAsync("Feedback.html");
        string guid = Guid.NewGuid().ToString();
        string url = _config.GetValue<string>("RequestURL:Angular")!;
        string feedbackLink = url + $"Feedback/{appointmentId}/{guid}";
        emailBody = emailBody.Replace("{{resetLink}}", feedbackLink);
        emailBody = emailBody.Replace("{{date}}", startTimeUtc.Date.ToString("dd/MM/yyyy"));
        emailBody = emailBody.Replace("{{startTime}}", TimeOnly.FromDateTime(startTimeUtc).ToString());
        emailBody = emailBody.Replace("{{customerName}}", customerName);
        emailBody = emailBody.Replace("{{providerName}}", providerName);
        emailBody = emailBody.Replace("{{providerPhoneNo}}", providerPhoneNo);
        emailBody = emailBody.Replace("{{service}}", service);
        await SendEmail(customerEmail, emailBody);
    }

    #endregion

}
