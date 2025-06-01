using System.ComponentModel.DataAnnotations;

namespace ProjectBlazor.Data
{
    public class RoomType
    {
        public int Id { get; set; }

        [Required]
        public string TypeName { get; set; }

        public string? Description { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "ราคาต้องมากกว่า 1.")]
        public decimal? PricePerMonth { get; set; }

        public string ImageUrls { get; set; }

        public ICollection<Room> Rooms { get; set; } = new List<Room>();
    }

}
