using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace phierma_homes.Models
{

    public class BackgroundImage
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public string ImagePath { get; set; } // /uploads/backgrounds/xxx.jpg

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
