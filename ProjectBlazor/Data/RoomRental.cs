namespace ProjectBlazor.Data
{
    public class RoomRental
    {
        public int Id { get; set; }

        public int RoomId { get; set; }
        public Room Room { get; set; }

        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsActive { get; set; }

        public int NumberOfTenants { get; set; } // ✅ เพิ่มตรงนี้

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public ICollection<MonthlyBill> MonthlyBills { get; set; } = new List<MonthlyBill>();
    }

}
