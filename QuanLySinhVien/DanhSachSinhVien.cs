using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLySinhVien
{
    internal class DanhSachSinhVien
    {
        public List<SinhVien> danhSach = new List<SinhVien>();

        public void ThemSinhVien() {
            
            Console.Write("Nhập mã sinh viên: ");
            string maSV = Console.ReadLine();
            Console.Write("Nhập tên sinh viên: ");
            string tenSV = Console.ReadLine();
            Console.Write("Nhập khoa: ");
            string khoa = Console.ReadLine();
            double diemTB;
            do { 
                Console.Write("Nhập điểm trung bình: ");
                string diemTBinput = Console.ReadLine();
                if (!double.TryParse(diemTBinput, out diemTB))
                {
                    Console.WriteLine("Điểm trung bình không hợp lệ. Vui lòng nhập lại.");
                    continue;
                }
                if (diemTB < 0 || diemTB > 10)
                {
                    Console.WriteLine("Điểm trung bình phải nằm trong khoảng từ 0 đến 10. Vui lòng nhập lại.");
                    continue;
                }
                break;
            } while (true);
            //Console.Write("Nhập điểm trung bình: ");
            //double diemTB = double.Parse(Console.ReadLine());
            Console.Write("Nhập số điện thoại: ");
            string soDTInput = Console.ReadLine();
            string soDT = string.IsNullOrWhiteSpace(soDTInput) ? null : soDTInput;

            danhSach.Add(new SinhVien(maSV, tenSV, khoa, diemTB, soDT));
            Console.WriteLine("Sinh viên đã được thêm vào danh sách.");
        }

        public void HienThiDanhSach(IEnumerable<SinhVien> danhSach)
        {
            Console.WriteLine("Danh sách sinh viên:");
            foreach (var sv in danhSach)
            {
                Console.WriteLine(sv.ToString());
            }
        }

        public void TimKiemSinhVien()
        {
           Console.Write("Nhập tên sinh viên cần tìm: ");
           string tukhoa = Console.ReadLine();
            var ketQua = danhSach.Where(sv => sv.HoTen.Contains(tukhoa, StringComparison.OrdinalIgnoreCase));
            HienThiDanhSach(ketQua);
        }

        public void LocTheoKhoa()
        {
            Console.Write("Nhập tên khoa cần lọc: ");
            string khoa = Console.ReadLine();
            if(!danhSach.Any(sv => sv.Khoa.Equals(khoa, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("Không tìm thấy sinh viên nào thuộc khoa " + khoa);
                return;
            }
            var ketQua = danhSach.Where(sv => sv.Khoa.Equals(khoa, StringComparison.OrdinalIgnoreCase));
            HienThiDanhSach(ketQua);
        }

        public void SapxepTheoDiemTB()
        {
            var ketqua = danhSach.OrderByDescending(sv => sv.DiemTB);
            HienThiDanhSach(ketqua);
        }
        public void ThongKeTheoKhoa()
        {
            Console.WriteLine("\n--- THONG KE THEO KHOA ---");

            if (!danhSach.Any())
            {
                Console.WriteLine("(Khong co du lieu)");
                return;
            }

            var thongKe = danhSach
                .GroupBy(x => x.Khoa)
                .Select(g => new
                {
                    Khoa = g.Key,
                    SoLuong = g.Count(),
                    DiemTrungBinh = g.Average(x => x.DiemTB)
                })
                .OrderByDescending(x => x.SoLuong);

            foreach (var nhom in thongKe)
            {
                Console.WriteLine("Khoa: {0,-15} | So luong: {1,3} | Diem TB: {2:0.00}",
                    nhom.Khoa, nhom.SoLuong, nhom.DiemTrungBinh);
            }
        }

    }
}
