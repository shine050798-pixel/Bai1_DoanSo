namespace Bai1_DoanSo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int sonhap = 0;
            Doanso ds = new Doanso();
            int sbm = ds.random();
            ds.output(sbm, sonhap);
            Console.WriteLine("so cua chuong trinh la:" + sbm);
        }
    }
}