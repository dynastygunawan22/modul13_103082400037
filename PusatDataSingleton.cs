using System;
using System.Collections.Generic;

namespace modul13_103082400037
{
    public class PusatDataSingleton
    {
        private static PusatDataSingleton? _instance;

        public List<string> DataTersimpan { get; private set; }

        private PusatDataSingleton()
        {
            DataTersimpan = new List<string>();
        }

        public static PusatDataSingleton GetDataSingleton()
        {
            if (_instance == null)
            {
                _instance = new PusatDataSingleton();
            }

            return _instance;
        }

        public List<string> GetSemuaData()
        {
            return DataTersimpan;
        }

        public void PrintSemuaData()
        {
            if (DataTersimpan.Count == 0)
            {
                Console.WriteLine("(Data masih kosong)");
                return;
            }

            for (int i = 0; i < DataTersimpan.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {DataTersimpan[i]}");
            }
        }

        public void AddSebuahData(string input)
        {
            if (!string.IsNullOrWhiteSpace(input))
            {
                DataTersimpan.Add(input.Trim());
            }
        }

        public void HapusSebuahData(int index)
        {
            if (index >= 0 && index < DataTersimpan.Count)
            {
                DataTersimpan.RemoveAt(index);
            }
            else
            {
                Console.WriteLine("Index data tidak valid.");
            }
        }
    }
}
