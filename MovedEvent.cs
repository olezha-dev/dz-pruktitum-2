using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz_pruktikum2
{
    internal class MovedEvent : IJournalEntry
    {
        public string SourceShelf { get; }
        public int SourceSlot { get; }
        public string DestShelf { get; }
        public int DestSlot { get; }
        public string ProductName { get; }
        public DateTime Timestamp { get; }
        public string ToLogLine()
        {
            throw new NotImplementedException();
        }

        public string ToScreenLine()
        {
            throw new NotImplementedException();
        }
        public MovedEvent(string sourceShelf, int sourceSlot, string destShelf, int destSlot, string productName)
        {
            SourceShelf = sourceShelf;
            SourceSlot = sourceSlot;
            DestShelf = destShelf;
            DestSlot = destSlot;
            ProductName = productName;
            Timestamp = DateTime.Now;
        }
    }
}
