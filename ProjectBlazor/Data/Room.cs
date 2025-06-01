namespace ProjectBlazor.Data
{
    public class Room
    {
        public int Id { get; set; }
        public string RoomNumber { get; set; }
        public int FloorNumber { get; set; }
        public int FloorId { get; set; }
        public Floor Floor { get; set; }
        public int RoomTypeId { get; set; }
        public RoomType RoomType { get; set; }
        public bool IsAvailable { get; set; }

        public ICollection<RoomRental> RoomRentals { get; set; }
    }
}
