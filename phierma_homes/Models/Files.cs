using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace phierma_homes.Models
{
    public class Files
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string Name { get; set; }
        public string MediaType { get; set; }

        // Azure Blob URL
        public string FileUrl { get; set; }

        [ForeignKey(nameof(Property))]
        public int PropertyId { get; set; }
        public Properties Property { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
