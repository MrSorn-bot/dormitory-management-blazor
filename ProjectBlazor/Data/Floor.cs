using System.ComponentModel.DataAnnotations;

namespace ProjectBlazor.Data
{
    public class Floor
    {
        public int Id { get; set; }
        public int FloorNumber { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Room count must be 1 or greater.")]
        public int RoomCount { get; set; }

        // Foreign Key
        public int BuildingId { get; set; }
        // Navigation
        public Building Building { get; set; }
        public ICollection<Room> Rooms { get; set; }
    }

}
