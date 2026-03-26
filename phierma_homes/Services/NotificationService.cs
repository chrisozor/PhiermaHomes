using phierma_homes.Data;
using phierma_homes.Models;
using phierma_homes.Services.Interface;
using System.Net.Mail;
using System.Net;

namespace phierma_homes.Services
{
    public class NotificationService : INotificationService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public NotificationService(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public bool SendEmail(LoginViewModel product)
        {
            throw new NotImplementedException();
        }

        public bool SendEnquiryEmail(PropertyEnquiryViewModel model)
        {
            try
            {
                var smtpServer = _configuration["EmailSettings:SmtpServer"];
                var port = int.Parse(_configuration["EmailSettings:Port"]);
                var Username = _configuration["EmailSettings:Username"];
                var Password = _configuration["EmailSettings:Password"];
                var SenderEmail = _configuration["EmailSettings:SenderEmail"];
                var SenderName = _configuration["EmailSettings:SenderName"];
                var forwardmail = _configuration["EmailSettings:ForwardedEmail"];


                var smtp = new SmtpClient(smtpServer, port)
                {
                    Credentials = new NetworkCredential(Username, Password),
                    EnableSsl = true
                };


                var body = $@"
                            <h3>New Property Enquiry</h3>
                            <p><strong>Property Ref:</strong> {NullIfEmpty(model.PropertyRef) ?? "-"}</p>
                            <p><strong>Name:</strong> {NullIfEmpty(model.Name) ?? "-"}</p>
                            <p><strong>Phone:</strong> {NullIfEmpty(model.PhoneNumber) ?? "-"}</p>
                            <p><strong>Email:</strong> {NullIfEmpty(model.Email) ?? "-"}</p>
                            <p><strong>Enquiry Type:</strong> {NullIfEmpty(model.EnquiryType) ?? "-"}</p>
                            <p><strong>Property Type:</strong> {NullIfEmpty(model.PropertyType) ?? "-"}</p>
                            <p><strong>Location:</strong> {NullIfEmpty(model.PreferredLocation) ?? "-"}</p>
                            <p><strong>Budget:</strong> {NullIfEmpty(model.BudgetRange) ?? "-"}</p>
                            <p><strong>Contact Method:</strong> {NullIfEmpty(model.ContactMethod) ?? "-"}</p>
                            <p><strong>Message:</strong><br/>{NullIfEmpty(model.Message) ?? "-"}</p>
                ";

                var mail = new MailMessage
                {
                    From = new MailAddress(Username, SenderName),
                    Subject = "New Property Enquiry",
                    Body = body,
                    IsBodyHtml = true
                };

                mail.To.Add(forwardmail);

                smtp.Send(mail);

                return true;
            }
            catch
            {
                return false;
            }
        }

        private static string NullIfEmpty(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value;
        }
    }
}
