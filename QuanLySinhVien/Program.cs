using QuanLySinhVien;

namespace Bai1_DoanSo
{
    internal class Program
    {
        static void Main(string[] args)
        {
           Console.OutputEncoding= System.Text.Encoding.UTF8;
           Console.InputEncoding = System.Text.Encoding.UTF8;
            //List<SinhVien> danhSach = new List<SinhVien>();
            DanhSachSinhVien danhSach = new DanhSachSinhVien();
            string luachon;
            
            do
            {
                Console.WriteLine("===== Quản lý sinh viên =====");
                Console.WriteLine("1. Thêm sinh viên");
                Console.WriteLine("2. Hiển thị danh sách sinh viên");
                Console.WriteLine("3. Tìm kiếm sinh viên");
                Console.WriteLine("4. Lọc sinh viên theo khoa");
                Console.WriteLine("5. Sắp xếp sinh viên theo điểm trung bình");
                Console.WriteLine("6. Thống kê sinh viên theo khoa");
                Console.WriteLine("0. Thoát");
                Console.WriteLine("Nhập lựa chọn của bạn: ");
                luachon = Console.ReadLine();

                switch (luachon)
                {
                    case "1":
                        danhSach.ThemSinhVien();
                        Console.WriteLine("\n");
                        break;
                    case "2":
                        danhSach.HienThiDanhSach(danhSach.danhSach);
                        Console.WriteLine("\n");    
                        break;
                    case "3":
                        danhSach.TimKiemSinhVien();
                        Console.WriteLine("\n");
                        break;
                    case "4":
                        danhSach.LocTheoKhoa();
                        Console.WriteLine("\n");
                        break;
                    case "5":
                        danhSach.SapxepTheoDiemTB();
                        Console.WriteLine("\n");
                        break;
                    case "6":
                        danhSach.ThongKeTheoKhoa();
                        Console.WriteLine("\n");
                        break;
                    
                    default:
                        Console.WriteLine("Thoát chương trình");
                        break;
                }
               

            } while (luachon != "0");

        }
    }
}