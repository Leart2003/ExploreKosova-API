using System.ComponentModel.DataAnnotations;

namespace Domain.Dtos
{
    public class CreatePlaceDto
    {
        [Required, StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        [Range(-90, 90)]
        public double Latitude { get; set; }

        [Range(-180, 180)]
        public double Longitude { get; set; }

        [Required, StringLength(250)]
        public string Address { get; set; } = string.Empty;

        [StringLength(100)]
        public string? City { get; set; }

        [Range(1, int.MaxValue)]
        public int CategoryId { get; set; }
    }
}