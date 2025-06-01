namespace ProjectBlazor.Data
{
    public class IssueReport
    {
        public int Id { get; set; }
        public int RoomRentalId { get; set; } // เชื่อมกับตาราง Users
        public RoomRental RoomRental { get; set; } // การเชื่อมโยงกับ User class
        public string? ImageUrls { get; set; } // pic
        public string Title { get; set; } // หัวข้อปัญหา
        public string Description { get; set; } // รายละเอียดปัญหา
        public bool Status { get; set; } // สถานะการแก้ไข (เช่น ยังไม่แก้ไข, กำลังดำเนินการ, แก้ไขเสร็จแล้ว)
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
