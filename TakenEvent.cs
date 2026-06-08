using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz_pruktikum2
{

    internal class TakenEvent : IJournalEntry
    {
        public string Shelf { get; }
        public int SlotNumber { get; }
        public string ProductName { get; }
        public DateTime Timestamp { get; }

        public TakenEvent(string shelf, int slotNumber, string productName)
        {
            Shelf = shelf;
            SlotNumber = slotNumber;
            ProductName = productName;
            Timestamp = DateTime.Now;
        }
        public string ToLogLine()
        {
            throw new NotImplementedException();
        }

        public string ToScreenLine()
        {
            throw new NotImplementedException();
        }
    }
}
