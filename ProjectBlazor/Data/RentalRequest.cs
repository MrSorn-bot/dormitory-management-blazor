using System.ComponentModel.DataAnnotations;

namespace ProjectBlazor.Data
{
    public class RentalRequest
    {
        public int Id { get; set; }

        public int RoomId { get; set; }
        public Room Room { get; set; }

        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
        [Required]
        [DataType(DataType.Date)]
        public DateTime RequestedStartDate { get; set; }
        [Range(1, 10, ErrorMessage = "ต้องมีผู้เข้าพักอย่างน้อย 1 คน")]
        public int NumberOfTenants { get; set; }

        public decimal CalculatedAmount { get; set; }

        public string Status { get; set; } 
        public DateTime RequestDate { get; set; } = DateTime.Now;

        public string? AdminNote { get; set; } // optional

    }

}
