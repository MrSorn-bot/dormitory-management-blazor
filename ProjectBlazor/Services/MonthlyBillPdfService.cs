using DinkToPdf;
using DinkToPdf.Contracts;
using ProjectBlazor.Data;
using System.Globalization;
using System.Text;

namespace ProjectBlazor.Services
{
    public class MonthlyBillPdfService
    {
        private readonly IConverter _converter;
        private readonly CultureInfo _thaiCulture = new CultureInfo("th-TH");

        public MonthlyBillPdfService(IConverter converter)
        {
            _converter = converter;
        }

        public byte[] GenerateMergedPdf(List<MonthlyBill> bills)
        {
            var docs = new List<ObjectSettings>();

            foreach (var bill in bills)
            {
                var html = GenerateHtml(bill);
                docs.Add(new ObjectSettings
                {
                    HtmlContent = html,
                    WebSettings = { DefaultEncoding = "utf-8" }
                });
            }

            var doc = new HtmlToPdfDocument
            {
                GlobalSettings = new GlobalSettings
                {
                    PaperSize = PaperKind.A4,
                    Orientation = Orientation.Portrait,
                    DPI = 300,
                    DocumentTitle = "รวมใบเสร็จ"
                }
            };

            foreach (var obj in docs)
            {
                doc.Objects.Add(obj);
            }

            return _converter.Convert(doc);
        }

        public byte[] GeneratePdf(MonthlyBill bill)
        {
            var htmlContent = GenerateHtml(bill);

            var doc = new HtmlToPdfDocument
            {
                GlobalSettings = new GlobalSettings
                {
                    PaperSize = PaperKind.A4,
                    Orientation = Orientation.Portrait,
                    DPI = 300,
                    DocumentTitle = "ใบเสร็จรับเงิน"
                },
                Objects = {
                    new ObjectSettings
                    {
                        HtmlContent = htmlContent,
                        WebSettings = { DefaultEncoding = "utf-8" }
                    }
                }
            };

            return _converter.Convert(doc);
        }

        private string GenerateHtml(MonthlyBill bill)
        {
            string base64Logo = "data:image/png;base64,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"; // โลโก้จริง
            string base64ReceiptSignature = "data:image/png;base64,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"; // ใส่ Base64 จริง

            string approvalSignatureHtml = GetSignatureBase64OrPlaceholder(bill.SignatureUrl, "ผู้อนุมัติใบแจ้งหนี้");

            string receiptSignatureHtml = bill.IsPaid
                ? $@"
        <div style='text-align:right; margin-top: 20px;'>
            <div>ผู้รับเงิน</div>
            <img src='{base64ReceiptSignature}' style='max-width: 100%; width: 250px; height: auto; border: 1px solid #ccc; padding: 4px;' />
        </div>"
                : GetSignaturePlaceholder("ผู้รับเงิน", alignRight: true);

            string signatureSectionHtml = $@"
    <div class='section-title'>ลายเซ็น</div>
    <table style='width:100%;'>
        <tr>
            <td style='width: 50%; vertical-align: bottom;'>{approvalSignatureHtml}</td>
            <td style='width: 50%; vertical-align: bottom;'>{receiptSignatureHtml}</td>
        </tr>
    </table>";

            var printDate = DateTime.Now.ToString("d MMMM yyyy HH:mm", _thaiCulture);

            return $@"
<html>
<head>
    <meta charset='UTF-8'>
    <style>
        body {{
            font-family: 'TH Sarabun New', Arial, sans-serif;
            margin: 20px;
        }}
        .header {{
            text-align: center;
            margin-bottom: 20px;
        }}
        .logo {{
            max-height: 100px;
        }}
        table {{
            width: 100%;
            border-collapse: collapse;
        }}
        th, td {{
            border: 1px solid #ccc;
            padding: 8px;
            text-align: left;
        }}
        .section-title {{
            margin-top: 20px;
            font-weight: bold;
            font-size: 18px;
        }}
        .signature-box {{
            height: 100px;
            position: relative;
        }}
        .signature-placeholder {{
            position: absolute;
            bottom: 0;
            border-bottom: 1px dashed #000;
            width: 250px;
            height: 80px;
        }}
    </style>
</head>
<body>
    <div class='header'>
        <img src='{base64Logo}' class='logo' />
        <h2>ใบแจ้งหนี้ (Monthly Bill)</h2>
    </div>

    <div class='section-title'>ข้อมูลผู้เช่า</div>
    <table>
        <tr><th>ชื่อ</th><td>{bill.RoomRental?.User?.Prefix} {bill.RoomRental?.User?.FirstName} {bill.RoomRental?.User?.Lastname}</td></tr>
        <tr><th>โทรศัพท์</th><td>{bill.RoomRental?.User?.Phone}</td></tr>
    </table>

    <div class='section-title'>ข้อมูลห้องพัก</div>
    <table>
        <tr><th>อาคาร</th><td>{bill.RoomRental?.Room?.Floor?.Building?.BuildingName}</td></tr>
        <tr><th>ห้อง</th><td>{bill.RoomRental?.Room?.RoomNumber}</td></tr>
        <tr><th>ประเภทห้อง</th><td>{bill.RoomRental?.Room?.RoomType?.TypeName}</td></tr>
    </table>

    <div class='section-title'>ข้อมูลใบแจ้งหนี้</div>
    <table>
        <tr><th>เลขที่ใบแจ้งหนี้</th><td>{bill.BillNumber}</td></tr>
        <tr><th>วันที่ออกใบแจ้งหนี้</th><td>{bill.BillDate.ToString("d MMMM yyyy", _thaiCulture)}</td></tr>
        <tr><th>ค่าเช่าห้อง</th><td>{bill.RoomRent:N2} บาท</td></tr>
        <tr><th>ค่าน้ำ</th><td>{bill.WaterBill:N2} บาท</td></tr>
        <tr><th>ค่าไฟฟ้า</th><td>{bill.ElectricityBill:N2} บาท</td></tr>
        <tr><th>รวมทั้งหมด</th><td>{bill.Amount:N2} บาท</td></tr>
        <tr><th>สถานะ</th><td>{(bill.IsPaid ? "ชำระแล้ว" : "ยังไม่ชำระ")}</td></tr>
    </table>

    {signatureSectionHtml}

    <div style='margin-top: 40px; text-align: right; font-size: 12px;'>
        วันที่พิมพ์: {printDate}
    </div>
</body>
</html>";
        }


        private string GetSignatureBase64OrPlaceholder(string? relativePath, string label, bool alignRight = false)
        {
            var align = alignRight ? "right" : "left";
            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", relativePath ?? "");

            if (!string.IsNullOrEmpty(relativePath) && File.Exists(path))
            {
                var bytes = File.ReadAllBytes(path);
                var base64 = Convert.ToBase64String(bytes);
                return $@"
        <div style='text-align:{align}; margin-top: 20px;'>
            <div>{label}</div>
            <img src='data:image/png;base64,{base64}' style='max-width: 100%; width: 250px; height: auto; border: 1px solid #ccc; padding: 4px;' />
        </div>";
            }
            else
            {
                return GetSignaturePlaceholder(label, alignRight);
            }
        }

        private string GetSignaturePlaceholder(string label, bool alignRight = false)
        {
            var align = alignRight ? "right" : "left";
            return $@"
        <div class='signature-box' style='text-align:{align};'>
            <div>{label}</div>
            <div class='signature-placeholder'></div>
        </div>";
        }
    }
}