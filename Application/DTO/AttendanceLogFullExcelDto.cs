namespace Application.DTO
{
    public class AttendanceLogFullExcelDto
    {
        public int STT { get; set; }
        public string MSHT { get; set; } = string.Empty;
        public string MSNV { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
        public string ChucVu { get; set; } = string.Empty;
        public string PhongBan { get; set; } = string.Empty;
        public string KhuVuc { get; set; } = string.Empty;           // HCM, HN, ĐN...
        public string NgayVaoCongTy { get; set; } = string.Empty;    // dd/MM/yyyy
        public string NghiViec { get; set; } = string.Empty;         // ngày nghỉ hoặc "Đc"

        // 31 ngày (index 0 = ngày 1, index 30 = ngày 31)
        public string[] DailyStatus { get; set; } = new string[31];

        public double TongThoiGian { get; set; }

        // Tổng công (tính tự động)
        public double TongCong => CalculateTongCong();

        private double CalculateTongCong()
        {
            double total = 0;
            foreach (var s in DailyStatus)
            {
                if (s == "1") total += 1.0;
                else if (s == "0.5") total += 0.5;
                // F, X, trống = 0
            }
            return total;
        }
    }
}
