using phierma_homes.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace phierma_homes.Models
{
    public class Properties
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string PropertyRef {  get; set; }
        public string Title { get; set; }
        public string Type { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public string Description { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        public int? Bedrooms { get; set; }
        public int? Bathrooms { get; set; }
        public double? AreaSqm { get; set; }
        public int? Gym { get; set; }
        public int? Cinema { get; set; }
        public int? SwimmingPool { get; set; }
        public ListingType ListingType { get; set; }
        public bool IsSweetDeal { get; set; }
        // [NotMapped]
        public ICollection<Files> MediaFiles { get; set; } = new List<Files>();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; }
        public string? videolink { get; set; }

    }
}
