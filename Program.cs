using System;
using System.Text;

class Program
{
    
    enum DanhSachSo { Khong, Mot, Hai, Ba, Bon, Nam, Sau, Bay, Tam, Chin }

    static void Main(string[] args)
    {
        
        Console.OutputEncoding = Encoding.UTF8;

       
        while (true)
        {
            Console.Clear();
            Console.WriteLine("========== MENU BÀI TẬP ==========");
            Console.WriteLine("1. Bài 1: Hiển thị bài thơ");
            Console.WriteLine("2. Bài 2: Tính hình trụ");
            Console.WriteLine("3. Bài 3: Đọc số (Enum & Switch)");
            Console.WriteLine("4. Bài 4: Vẽ hình bằng dấu *");
            Console.WriteLine("5. Thoát");
            Console.WriteLine("==================================");
            Console.Write("Mời bạn chọn bài (1-5): ");

            
            int chon = int.Parse(Console.ReadLine());

           
            if (chon == 1)
            {
                // --- CODE BÀI 1 ---
                Console.WriteLine("\n--- KẾT QUẢ BÀI 1 ---");
                Console.WriteLine("Rằm Tháng Giêng");
                Console.WriteLine("Rằm xuân lồng lộng trăng soi,");
                Console.WriteLine("Sông xuân nước lẫn màu trời thêm xuân.");
                Console.WriteLine("Giữa dòng bàn bạc việc quân,");
                Console.WriteLine("Khuya về bát ngát trăng ngân đầy thuyền.");
                Console.WriteLine("Hồ Chí Minh.");
            }
            else if (chon == 2)
            {
                // --- CODE BÀI 2 ---
                Console.WriteLine("\n--- KẾT QUẢ BÀI 2 ---");
                Console.Write("Nhập chiều cao h: ");
                double h = double.Parse(Console.ReadLine());
                Console.Write("Nhập bán kính r: ");
                double r = double.Parse(Console.ReadLine());

                double sXungQuanh = 2 * 3.14 * r * h;
                double theTich = 3.14 * r * r * h;

                Console.WriteLine("Diện tích xung quanh là: " + sXungQuanh);
                Console.WriteLine("Thể tích hình trụ là: " + theTich);
            }
            else if (chon == 3)
            {
                // --- CODE BÀI 3 ---
                Console.WriteLine("\n--- KẾT QUẢ BÀI 3 ---");
                Console.Write("Nhập vào số có 2 chữ số (10-99): ");
                int so = int.Parse(Console.ReadLine());

                int hangChuc = so / 10;
                int hangDonVi = so % 10;

                DanhSachSo eChuc = (DanhSachSo)hangChuc;
                DanhSachSo eDonVi = (DanhSachSo)hangDonVi;

                string chuChuc = "";
                string chuDonVi = "";

                
                switch (eChuc)
                {
                    case DanhSachSo.Mot: chuChuc = "Mười"; break;
                    case DanhSachSo.Hai: chuChuc = "Hai mươi"; break;
                    case DanhSachSo.Ba: chuChuc = "Ba mươi"; break;
                    case DanhSachSo.Bon: chuChuc = "Bốn mươi"; break;
                    case DanhSachSo.Nam: chuChuc = "Năm mươi"; break;
                    case DanhSachSo.Sau: chuChuc = "Sáu mươi"; break;
                    case DanhSachSo.Bay: chuChuc = "Bảy mươi"; break;
                    case DanhSachSo.Tam: chuChuc = "Tám mươi"; break;
                    case DanhSachSo.Chin: chuChuc = "Chín mươi"; break;
                }

                
                switch (eDonVi)
                {
                    case DanhSachSo.Mot: chuDonVi = "mốt"; break;
                    case DanhSachSo.Hai: chuDonVi = "hai"; break;
                    case DanhSachSo.Ba: chuDonVi = "ba"; break;
                    case DanhSachSo.Bon: chuDonVi = "bốn"; break;
                    case DanhSachSo.Nam: chuDonVi = "lăm"; break;
                    case DanhSachSo.Sau: chuDonVi = "sáu"; break;
                    case DanhSachSo.Bay: chuDonVi = "bảy"; break;
                    case DanhSachSo.Tam: chuDonVi = "tám"; break;
                    case DanhSachSo.Chin: chuDonVi = "chín"; break;
                    default: chuDonVi = ""; break; 
                }

                // Trường hợp đặc biệt 
                if (hangChuc == 1)
                {
                    if (hangDonVi == 1) chuDonVi = "một";
                    if (hangDonVi == 5) chuDonVi = "lăm";
                }

                Console.WriteLine("Đọc là: " + chuChuc + " " + chuDonVi);
            }
            else if (chon == 4)
            {
                // --- CODE BÀI 4 ---
                Console.WriteLine("\n--- KẾT QUẢ BÀI 4 ---");
                Console.WriteLine("1. Tam giác vuông đặc");
                Console.WriteLine("2. Tam giác vuông rỗng");
                Console.WriteLine("3. Hình vuông rỗng");
                Console.Write("Bạn chọn hình mấy: ");
                int loaiHinh = int.Parse(Console.ReadLine());
                Console.Write("Nhập kích thước n: ");
                int n = int.Parse(Console.ReadLine());

                if (loaiHinh == 1) 
                {
                    for (int i = 1; i <= n; i++)
                    {
                        for (int j = 1; j <= i; j++) Console.Write("* ");
                        Console.WriteLine();
                    }
                }
                else if (loaiHinh == 2) 
                {
                    for (int i = 1; i <= n; i++)
                    {
                        for (int j = 1; j <= i; j++)
                        {
                            if (j == 1 || j == i || i == n) Console.Write("* ");
                            else Console.Write("  ");
                        }
                        Console.WriteLine();
                    }
                }
                else if (loaiHinh == 3) 
                {
                    for (int i = 1; i <= n; i++)
                    {
                        for (int j = 1; j <= n; j++)
                        {
                            if (i == 1 || i == n || j == 1 || j == n) Console.Write("* ");
                            else Console.Write("  ");
                        }
                        Console.WriteLine();
                    }
                }
            }
            else if (chon == 5)
            {
                // Thoát chương trình
                Console.WriteLine("Tạm biệt nhé!");
                break;
            }
            else
            {
                Console.WriteLine("Chọn sai rồi, chọn lại đi bạn ơi!");
            }

            Console.WriteLine("\nNhấn phím bất kỳ để tiếp tục...");
            Console.ReadKey();
        }
    }
}