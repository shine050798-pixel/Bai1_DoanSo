using System;
using System.Collections.Generic;
using System.Text;

namespace Bai1_DoanSo
{
    internal class Doanso
    {
       public int random()
        {
            Random rd = new Random();
            int a = rd.Next(100, 1000);
             //Console.WriteLine("May tinh da cho 3 so:"+a);
            return a;
        }


        public bool KiemTraSo(int sbm, int sonhap)
        {
            int tram = sbm / 100;
            int chuc = (sbm / 10) % 10;
            int donvi = sbm % 10;

            int tramNhap = sonhap / 100;
            int chucNhap = (sonhap / 10) % 10;
            int donviNhap = sonhap % 10;

            if (sbm == sonhap)
            {
                Console.WriteLine("Chuc mung! Ban da chien thang!");
                return true;
            }

            int[] biMat = { tram, chuc, donvi };
            int[] doan = { tramNhap, chucNhap, donviNhap };

            bool[] daDung = new bool[3];
            char[] ketQua = { ' ', ' ', ' ' };

            // Buoc 1: Kiem tra cac chu so dung vi tri
            for (int i = 0; i < 3; i++)
            {
                if (biMat[i] == doan[i])
                {
                    ketQua[i] = '+';
                    daDung[i] = true;
                }
            }

            // Buoc 2: Kiem tra cac chu so dung nhung sai vi tri
            for (int i = 0; i < 3; i++)
            {
                if (ketQua[i] == '+')
                    continue;

                for (int j = 0; j < 3; j++)
                {
                    if (daDung[j] == false && doan[i] == biMat[j])
                    {
                        ketQua[i] = '?';
                        daDung[j] = true;
                        break;
                    }
                }
            }

            // Buoc 3: Xuat ket qua
            for (int i = 0; i < 3; i++)
            {
                Console.Write(ketQua[i]);
            }

            Console.WriteLine();

            return false;
        }


        public void output(int sbm, int sonhap)
        {
            int solanDoan = 0;

            while (solanDoan < 7)
            {
                int a = solanDoan + 1;
                Console.WriteLine("\nNhap so ban doan " + a + ":");
                sonhap = Convert.ToInt32(Console.ReadLine());

                if (KiemTraSo(sbm, sonhap))
                {
                    return;
                }

                solanDoan++;
            }

            Console.WriteLine("\nBan da thua! Het 7 lan doan.");
        }
        //static void Main(string[] args)
        //{

        //    int sonhap = 0;
        //    Doanso ds = new Doanso();
        //    int sbm = ds.random();
        //    ds.output(sbm,sonhap);
        //    Console.WriteLine("so cua chuong trinh la:" + sbm);

        //}
    }
}
