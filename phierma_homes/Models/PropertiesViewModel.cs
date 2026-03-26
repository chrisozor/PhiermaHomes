
namespace phierma_homes.Models
{
    public class PropertiesViewModel
    {
        public Properties property { get; set; } = new Properties();
        public IEnumerable<Properties> Properties { get; set; } = new List<Properties>();
        public IEnumerable<BackgroundImage> backgroundImages { get; set; } = new List<BackgroundImage>();
        public IEnumerable<Properties> SweetDeals { get; set; } = new List<Properties>(); // all sweet deals
        public PropertyEnquiryViewModel enquiry { get; set; } = new PropertyEnquiryViewModel();

        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
    }
}
