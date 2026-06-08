using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Reflection.Metadata.BlobBuilder;

namespace dz_pruktikum2
{
    internal class Shelf
    {
        private string[] slots;
        private string shelfName;
        public string ShelfName => shelfName;
        public int Size => slots.Length;
        public Shelf(string name, int size)
        {
            shelfName = name;
            slots = new string[size];
        }
        public bool IsSlotEmpty(int slotNumber)
        {
            if (slotNumber < 1 || slotNumber > slots.Length)
                throw new ArgumentOutOfRangeException("Номер слота вне диапазона");
            return string.IsNullOrEmpty(slots[slotNumber - 1]);
        }

        public string GetProduct(int slotNumber)
        {
            if (slotNumber < 1 || slotNumber > slots.Length)
                throw new ArgumentOutOfRangeException("Номер слота вне диапазона");
            return slots[slotNumber - 1];
        }

        public bool PlaceProduct(int slotNumber, string productName)
        {
            if (slotNumber < 1 || slotNumber > slots.Length)
                return false;
            if (!string.IsNullOrEmpty(slots[slotNumber - 1]))
                return false;

            slots[slotNumber - 1] = productName;
            return true;
        }

        public bool TakeProduct(int slotNumber, out string productName)
        {
            productName = null;
            if (slotNumber < 1 || slotNumber > slots.Length)
                return false;
            if (string.IsNullOrEmpty(slots[slotNumber - 1]))
                return false;

            productName = slots[slotNumber - 1];
            slots[slotNumber - 1] = null;
            return true;
        }

        public void Display()
        {
            Console.WriteLine($"\nПолка {shelfName}:");
            for (int i = 0; i < slots.Length; i++)
            {
                string content = string.IsNullOrEmpty(slots[i]) ? "[пусто]" : slots[i];
                Console.WriteLine($"  Слот {i + 1}: {content}");
            }
        }
    }
}
