using phierma_homes.Models;

namespace phierma_homes.Services.Interface
{
    public interface INotificationService
    {
        bool SendEmail(LoginViewModel product);
        bool SendEnquiryEmail(PropertyEnquiryViewModel model);
    }
}
