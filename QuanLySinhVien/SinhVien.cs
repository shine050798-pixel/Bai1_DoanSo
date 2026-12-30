using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLySinhVien
{
    internal class SinhVien
    {
        public SinhVien(string maSV, string hoTen, string khoa, double diemTB, string? soDT)
        {
            this.MaSV = maSV;
            this.HoTen = hoTen;
            this.Khoa = khoa;
            this.DiemTB = diemTB;
            this.SoDT = soDT;
        }

        // Constructor
        public string MaSV { get; set; }
        public string HoTen { get; set; }
        public string Khoa { get; set; }
        public double DiemTB { get; set; }
        public string? SoDT { get; set; }

        public override string ToString()
        {
            return $"Mã SV: {MaSV}, Họ tên: {HoTen}, Khoa: {Khoa}, Điểm TB: {DiemTB}, Số ĐT: {SoDT}";
        }

    }
}
