using System.ComponentModel.DataAnnotations;

namespace Domain.Dtos
{
    public class CreateReviewDto
    {
        [Range(1, int.MaxValue)]
        public int PlaceId { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        [StringLength(1000)]
        public string? Comment { get; set; }
    }
}