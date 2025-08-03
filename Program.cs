using System;

namespace Learning
{
    internal class Program
    {
        static bool hoanHao(int x)
        {
            if (x <= 1) return false;
            int sum = 0;
            for (int i = 1; i <= x / 2; i++)
            {
                if (x % i == 0)
                    sum += i;
            }
            return x == sum;
        }

        static void Main(string[] args)
        {
            Console.Write("Nhap so luong phan tu: ");
            int n = int.Parse(Console.ReadLine());
            int[] arr = new int[n];

            Console.WriteLine("Nhap cac so cach nhau boi dau cach:");
            string[] input = Console.ReadLine().Split(' ');
            for (int i = 0; i < n; i++)
            {
                arr[i] = int.Parse(input[i]);
            }

            int choice;
            do
            {
                Console.WriteLine("\n========= MENU =========");
                Console.WriteLine("1. Dem so hoan hao");
                Console.WriteLine("2. Tinh trung binh cong cac so le");
                Console.WriteLine("3. In so chia het cho 5 nhung khong chia het cho 2");
                Console.WriteLine("0. Thoat");
                Console.Write("Chon chuc nang: ");
                choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        int cnt = 0;
                        for (int i = 0; i < n; i++)
                        {
                            if (hoanHao(arr[i]))
                                cnt++;
                        }
                        Console.WriteLine("So luong so hoan hao: " + cnt);
                        break;

                    case 2:
                        int tong = 0, dem = 0;
                        for (int i = 0; i < n; i++)
                        {
                            if (arr[i] % 2 != 0)
                            {
                                tong += arr[i];
                                dem++;
                            }
                        }
                        if (dem > 0)
                            Console.WriteLine("Trung binh cong cac so le: " + (tong * 1.0 / dem));
                        else
                            Console.WriteLine("Khong co so le.");
                        break;

                    case 3:
                        Console.WriteLine("Cac so chia het cho 5 nhung khong chia het cho 2:");
                        for (int i = 0; i < n; i++)
                        {
                            if (arr[i] % 5 == 0 && arr[i] % 2 != 0)
                                Console.Write(arr[i] + " ");
                        }
                        Console.WriteLine();
                        break;

                    case 0:
                        Console.WriteLine("Ket thuc chuong trinh.");
                        break;

                    default:
                        Console.WriteLine("Lua chon khong hop le!");
                        break;
                }

            } while (choice != 0);
        }
    }
}
