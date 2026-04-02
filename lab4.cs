using QuanLySinhVien;

class Program
{
    static void Main(string[] args)
    {

        Console.OutputEncoding = System.Text.Encoding.UTF8;

        SV1 sv1 = new SV1("Nguyễn Văn A", "123456789", "Hà Nội", "Học khá", "SV001");
        sv1.HienThiThongTin();

        Console.WriteLine("--------------------------");

        Nguoi thongTinNgưoi = new Nguoi("Trần Thị B", "987654321", "TP.HCM", "Học giỏi", "Ghi chú B");
        SV2 sv2 = new SV2("SV002", thongTinNgưoi);
        sv2.HienThiThongTin();

        Console.ReadLine();
    }
}