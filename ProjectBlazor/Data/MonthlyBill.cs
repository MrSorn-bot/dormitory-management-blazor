using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class MonthlyBill
{
    public int Id { get; set; }

    public int RoomRentalId { get; set; }
    public RoomRental RoomRental { get; set; }


    public string BillNumber { get; set; } = string.Empty;

    public DateTime BillDate { get; set; }
    [Required(ErrorMessage = "กรุณากรอกค่าน้ำ")]
    [Range(0, double.MaxValue, ErrorMessage = "ค่าน้ำต้องไม่ติดลบ")]
    public decimal WaterBill { get; set; }
    [Required(ErrorMessage = "กรุณากรอกค่าไฟ")]
    [Range(0, double.MaxValue, ErrorMessage = "ค่าไฟต้องไม่ติดลบ")]
    public decimal ElectricityBill { get; set; }
    public decimal RoomRent { get; set; }

    public decimal Amount { get; set; } // ให้เซ็ตได้จาก service
    public string? SignatureUrl { get; set; }  // เซ็นตอนอนุมัติบิล

    [NotMapped]
    public bool IsSelected { get; set; } = false;

    public bool IsPaid { get; set; }

    public string? StripeSessionId { get; set; } // เพิ่ม
    public string? StripePaymentIntentId { get; set; } // เพิ่ม

    public DateTime CreatedAt { get; set; } = DateTime.Now; // กำหนด default เป็นเวลาปัจจุบัน

}
