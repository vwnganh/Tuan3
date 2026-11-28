using System.Net;
using System.Net.Mail;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace _31241025843_VuongThiAnh.Extension;

public class EmailServiceNew
{
    private const string PlaceholderAddress = "your-email@gmail.com";
    private const string PlaceholderPassword = "your-16-char-app-password";

    private readonly IConfiguration _configuration;
    private readonly ILogger<EmailServiceNew> _logger;

    public EmailServiceNew(IConfiguration configuration, ILogger<EmailServiceNew> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<(bool Succeeded, string Message)> SendOrderConfirmationAsync(
        string recipient,
        string subject,
        string htmlBody)
    {
        var sender = _configuration["Email:Address"]?.Trim();
        var appPassword = _configuration["Email:AppPassword"]?.Trim().Replace(" ", string.Empty);

        if (string.IsNullOrWhiteSpace(sender)
            || string.IsNullOrWhiteSpace(appPassword)
            || string.Equals(sender, PlaceholderAddress, StringComparison.OrdinalIgnoreCase)
            || string.Equals(appPassword, PlaceholderPassword, StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogWarning(
                "Order confirmation email was not sent: configure Email:Address and Email:AppPassword with a Gmail address and App Password using User Secrets or environment variables.");
            return (false, "Chưa cấu hình Email:Address hoặc Email:AppPassword. Hãy thiết lập Gmail App Password.");
        }

        try
        {
            using var client = new SmtpClient("smtp.gmail.com", 587)
            {
                Credentials = new NetworkCredential(sender, appPassword),
                EnableSsl = true,
                Timeout = 15000
            };
            using var message = new MailMessage
            {
                From = new MailAddress(sender, "Vương Anh Cinema"),
                Subject = subject,
                Body = htmlBody,
                BodyEncoding = Encoding.UTF8,
                SubjectEncoding = Encoding.UTF8,
                IsBodyHtml = true
            };

            message.To.Add(new MailAddress(recipient));
            message.ReplyToList.Add(new MailAddress(sender));
            await client.SendMailAsync(message);

            _logger.LogInformation("Order confirmation email sent successfully.");
            return (true, "Email xác nhận đã được gửi.");
        }
        catch (SmtpException exception)
        {
            _logger.LogError(
                exception,
                "SMTP order confirmation failed. Check Gmail 2-Step Verification, the 16-character App Password, smtp.gmail.com:587, and outbound network access.");
            return (false, "Gửi email thất bại. Kiểm tra Gmail App Password, cổng SMTP 587 và kết nối mạng.");
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Unexpected error while sending the order confirmation email.");
            return (false, "Có lỗi khi gửi email. Kiểm tra nhật ký ứng dụng để biết chi tiết.");
        }
    }
}
