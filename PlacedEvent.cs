using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz_pruktikum2
{
    internal class PlacedEvent : IJournalEntry
    {
        public string ToLogLine()
        {
            throw new NotImplementedException();
        }

        public string ToScreenLine()
        {
            throw new NotImplementedException();
        }
        public string Shelf { get; }
        public int SlotNumber { get; }
        public string ProductName { get; }
        public DateTime Timestamp { get; }
    }
}
