

using System.ComponentModel.DataAnnotations;

namespace ProjectBlazor.Data
{
    public class Building
    {
        public int Id { get; set; }
        public string BuildingName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Floor count must be 1 or greater.")]
        public int NumberOfFloor { get; set; }
        public string Description { get; set; }

        // Store as semi-colon separated paths
        public string ImageUrls { get; set; }

        // Navigation
        public ICollection<Floor> Floors { get; set; }
    }



}
