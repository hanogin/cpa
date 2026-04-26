using System.ComponentModel.DataAnnotations;

namespace API.Dtos
{
    public class FeedbekCreateReq
    {
        [MaxLength(2000)]
        public string FeedbackText { get; set; }

        [Range(0, 5, ErrorMessage = "The rating must be between 1 and 5.")]
        public int Rating { get; set; }

        public int? ScreenTypeId { get; set; }
        public int? FeedbackTypeId { get; set; }
    }
}
