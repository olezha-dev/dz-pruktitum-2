using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz_pruktikum2
{
    internal class Journal<T> where T : IJournalEntry
    {
        private List<T> entries = new List<T>();

        public void Add(T entry)
        {
            entries.Add(entry);
        }

        public IReadOnlyList<T> GetAllEntries()
        {
            return entries.AsReadOnly();
        }

        public void SaveToFile(string filename)
        {
            try
            {
                File.WriteAllLines(filename, entries.Select(e => e.ToLogLine()));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при сохранении журнала {filename}: {ex.Message}");
            }
        }
    }
}
