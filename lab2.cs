using System;
using System.Text;

namespace BaiTapLab2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            int chon;

            do
            {
                Console.Clear(); 
                Console.WriteLine("----- BÀI TẬP LAB 2 -----");
                Console.WriteLine("1. Tính tổng các số chẵn s = 2 + 4 + ... + n");
                Console.WriteLine("2. Tính tổng các số s = 1 + 1/2 + ... + 1/n");
                Console.WriteLine("3. Kiểm tra số nguyên tô");
                Console.WriteLine("4. Kiểm tra hình tam giác");
                Console.WriteLine("5. Hiển thị chuỗi fibonaci có n số");
                Console.WriteLine("0. Thoát chương trình");
                Console.WriteLine("---------------------------");
                Console.Write("mời chọn bài (1-5): ");

                
                if (!int.TryParse(Console.ReadLine(), out chon)) chon = -1;

                Console.WriteLine("\n--- KẾT QUẢ ---");

                switch (chon)
                {
                    case 1:
                        GiaiBai1();
                        break;
                    case 2:
                        GiaiBai2();
                        break;
                    case 3:
                        GiaiBai3();
                        break;
                    case 4:
                        GiaiBai4();
                        break;
                    case 5:
                        GiaiBai5();
                        break;
                    case 0:
                        Console.WriteLine("Tam biet nhe!");
                        break;
                    default:
                        Console.WriteLine("Lua chon khong hop le, vui long nhap lai!");
                        break;
                }

                if (chon != 0)
                {
                    Console.WriteLine("\nNhan phim bat ky de quay lai Menu...");
                    Console.ReadKey();
                }

            } while (chon != 0);
        }

      

        static void GiaiBai1()
        {
            Console.Write("Nhập n: ");
            int n = int.Parse(Console.ReadLine());
            int s = 0;
            for (int i = 2; i <= n; i += 2) s += i;
            Console.WriteLine($"Tổng các số chẵn từ 2 đến {n} là: {s}");
        }

        static void GiaiBai2()
        {
            Console.Write("Nhập n: ");
            int n = int.Parse(Console.ReadLine());
            double s = 0;
            for (int i = 1; i <= n; i++) s += 1.0 / i;
            Console.WriteLine($"Tổng các phân số là: {Math.Round(s, 3)}");
        }

        static void GiaiBai3()
        {
            Console.Write("Nhập số nguyên: ");
            int n = int.Parse(Console.ReadLine());
            bool laSNT = n >= 2;
            for (int i = 2; i <= Math.Sqrt(n); i++)
            {
                if (n % i == 0) { laSNT = false; break; }
            }
            Console.WriteLine(laSNT ? $"{n} là số nguyên tố" : $"{n} Ko phải là số nguyên tố");
        }

        static void GiaiBai4()
        {
            Console.Write("Cạnh 1: "); double a = double.Parse(Console.ReadLine());
            Console.Write("Cạnh 2: "); double b = double.Parse(Console.ReadLine());
            Console.Write("Cạnh 3: "); double c = double.Parse(Console.ReadLine());

            if (a + b > c && a + c > b && b + c > a)
            {
                string loai = "Tam giác thường";
                if (a == b && b == c) loai = "Tam giác đều";
                else if (a == b || b == c || a == c) loai = "Tam giác cân";

                
                if (Math.Abs(a * a + b * b - c * c) < 0.1 || Math.Abs(a * a + c * c - b * b) < 0.1 || Math.Abs(b * b + c * c - a * a) < 0.1)
                {
                    loai = (loai == "Tam giác cân") ? "Tam giác vuông cân" : "Tam giác vuông";
                }
                Console.WriteLine($"Day la: {loai}");
            }
            else Console.WriteLine("Không tạo thành tam giác!");
        }

        static void GiaiBai5()
        {
            Console.Write("Nhập n số Fibonacci: ");
            int n = int.Parse(Console.ReadLine());
            int a = 0, b = 1;
            for (int i = 0; i < n; i++)
            {
                Console.Write(a + " ");
                int temp = a + b;
                a = b;
                b = temp;
            }
            Console.WriteLine();
        }
    }
}