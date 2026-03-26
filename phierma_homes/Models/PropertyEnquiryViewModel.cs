
using System.ComponentModel.DataAnnotations;

namespace phierma_homes.Models
{

    public class PropertyEnquiryViewModel
    {
        public int Id { get; set; }

        public string PropertyRef { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string PhoneNumber { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string EnquiryType { get; set; }

        public string PropertyType { get; set; }

        public string PreferredLocation { get; set; }

        public string BudgetRange { get; set; }

        public string ContactMethod { get; set; }

        [Required]
        public string Message { get; set; }
    }





}
