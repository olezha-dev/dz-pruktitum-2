using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz_pruktikum2
{
    internal interface IJournalEntry
    {
        string ToLogLine();
        string ToScreenLine();
    }
}
