using System;

namespace modul13_103082400037
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PusatDataSingleton data1 = PusatDataSingleton.GetDataSingleton();
            PusatDataSingleton data2 = PusatDataSingleton.GetDataSingleton();

            data1.AddSebuahData("Dynasty Danna Gunawan");
            data1.AddSebuahData("Anggota Kelompok 2");
            data1.AddSebuahData("Asisten Praktikum");

            Console.WriteLine("Isi data dari data2 sebelum penghapusan:");
            data2.PrintSemuaData();

            Console.WriteLine();
            data2.HapusSebuahData(2);

            Console.WriteLine("Isi data dari data1 setelah data asisten dihapus:");
            data1.PrintSemuaData();

            Console.WriteLine();
            Console.WriteLine($"Jumlah data pada data1: {data1.GetSemuaData().Count}");
            Console.WriteLine($"Jumlah data pada data2: {data2.GetSemuaData().Count}");
        }
    }
}
