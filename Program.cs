using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dz_pruktikum2;

namespace C_Metods
{
    class Program
    {
        private const int z = 5;
        private static Shelf shelfA = new Shelf("A", z);
        private static Shelf shelfB = new Shelf("B", z);

        private static Journal<PlacedEvent> placedJournal = new Journal<PlacedEvent>();
        private static Journal<TakenEvent> takenJournal = new Journal<TakenEvent>();
        private static Journal<MovedEvent> movedJournal = new Journal<MovedEvent>();
        static void Main()
        {
            Console.WriteLine("----Меню-----");
            Console.WriteLine("----------------------------------------------------------------------------------------------");
            int Width = 8;
            string format = $"| {{0,{Width}}} | {{1,{Width}}} | {{2,{Width}}} | {{3,{Width}}} | {{4,{Width}}} |";
            Console.WriteLine(format, "1. Положить товар", "2. Забрать товар", "3. Перенести товар", "4. Показать журналы", "5. Выйти");
            Console.WriteLine("----------------------------------------------------------------------------------------------");
            bool hochu = true;
            int k = 0;
            while (hochu == true)
            {
                Console.Write("строка ввода:  ");
                string h = Console.ReadLine();
                if (int.TryParse(h, out int huch))
                {
                    if (huch > 5)
                    {
                        Console.WriteLine("а теперь давай нормальный ввод");
                        k = k + 1;
                        if (k > 3)
                        {
                            Console.WriteLine("та ты заебал");
                        }
                    }
                    if (huch < 1)
                    {
                        Console.WriteLine("а теперь давай нормальный ввод");
                        k = k + 1;
                        if (k > 3)
                        {
                            Console.WriteLine("та ты заебал");
                        }
                    }
                    if (huch == 5)
                    {
                        Console.WriteLine("ну и пошел ты");
                        break;
                    }
                    if (huch == 1)
                    {
                        Poloszit();
                        break;
                    }
                    if (huch == 2)
                    {
                        Zubrut();
                    }
                    if (huch == 3)
                    {
                        Remove();
                    }
                    if (huch == 4)
                    {
                        ShowJournals();
                        break;
                    }
                }
            }
        }
        static void Remove()
        {
            Console.WriteLine("--- ИСТОЧНИК ---");
            Console.Write("Выберите полку (A/B): ");
            string sourceShelfChoice = Console.ReadLine().ToUpper();
            Shelf sourceShelf = null;

            if (sourceShelfChoice == "A")
                sourceShelf = shelfA;
            else if (sourceShelfChoice == "B")
                sourceShelf = shelfB;
            else
            {
                Console.WriteLine("Ошибка: неверная полка!");
                return;
            }

            Console.Write($"Введите номер слота источника (1-{z}): ");
            if (!int.TryParse(Console.ReadLine(), out int sourceSlot) || sourceSlot < 1 || sourceSlot > z)
            {
                Console.WriteLine("Ошибка: неверный номер слота!");
                return;
            }

            if (sourceShelf.IsSlotEmpty(sourceSlot))
            {
                Console.WriteLine($"Ошибка: слот {sourceSlot} на полке {sourceShelfChoice} пуст!");
                return;
            }

            string productName = sourceShelf.GetProduct(sourceSlot);

            Console.WriteLine("\n--- НАЗНАЧЕНИЕ ---");
            Console.Write("Выберите полку (A/B): ");
            string destShelfChoice = Console.ReadLine().ToUpper();
            Shelf destShelf = null;

            if (destShelfChoice == "A")
                destShelf = shelfA;
            else if (destShelfChoice == "B")
                destShelf = shelfB;
            else
            {
                Console.WriteLine("Ошибка: неверная полка!");
                return;
            }

            Console.Write($"Введите номер слота назначения (1-{z}): ");
            if (!int.TryParse(Console.ReadLine(), out int destSlot) || destSlot < 1 || destSlot > z)
            {
                Console.WriteLine("Ошибка: неверный номер слота!");
                return;
            }

            if (!destShelf.IsSlotEmpty(destSlot))
            {
                Console.WriteLine($"Ошибка: слот {destSlot} на полке {destShelfChoice} уже занят!");
                return;
            }
            if (sourceShelf.TakeProduct(sourceSlot, out _) && destShelf.PlaceProduct(destSlot, productName))
            {
                var movedEvent = new MovedEvent(sourceShelfChoice, sourceSlot, destShelfChoice, destSlot, productName);
                movedJournal.Add(movedEvent);
                Console.WriteLine($"✓ Товар '{productName}' успешно перемещён с {sourceShelfChoice}{sourceSlot} на {destShelfChoice}{destSlot}");
            }
            else
            {
                Console.WriteLine("Ошибка при перемещении!");
            }
        }
        static void Poloszit()
        {
            Console.Write("Выберите полку (A/B): ");
            string shelfChoice = Console.ReadLine().ToUpper();
            Shelf targetShelf = null;

            if (shelfChoice == "A")
                targetShelf = shelfA;
            else if (shelfChoice == "B")
                targetShelf = shelfB;
            else
            {
                Console.WriteLine("Ошибка: неверная полка!");
                return;
            }

            Console.Write($"Введите номер слота (1-{z}): ");
            if (!int.TryParse(Console.ReadLine(), out int slot) || slot < 1 || slot > z)
            {
                Console.WriteLine("Ошибка: неверный номер слота!");
                return;
            }

            if (targetShelf.TakeProduct(slot, out string productName))
            {
                var takenEvent = new TakenEvent(shelfChoice, slot, productName);
                takenJournal.Add(takenEvent);
                Console.WriteLine($"✓ Товар '{productName}' успешно забран с полки {shelfChoice}, слот {slot}");
            }
            else
            {
                Console.WriteLine($"Ошибка: слот {slot} на полке {shelfChoice} пуст!");
            }
        }
        static void Zubrut()
        {
            Console.Write("Выберите полку (A/B): ");
            string shelfChoice = Console.ReadLine().ToUpper();
            Shelf targetShelf = null;

            if (shelfChoice == "A")
                targetShelf = shelfA;
            else if (shelfChoice == "B")
                targetShelf = shelfB;
            else
            {
                Console.WriteLine("Ошибка: неверная полка!");
                return;
            }

            Console.Write($"Введите номер слота (1-{z}): ");
            if (!int.TryParse(Console.ReadLine(), out int slot) || slot < 1 || slot > z)
            {
                Console.WriteLine("Ошибка: неверный номер слота!");
                return;
            }

            if (targetShelf.TakeProduct(slot, out string productName))
            {
                var takenEvent = new TakenEvent(shelfChoice, slot, productName);
                takenJournal.Add(takenEvent);
                Console.WriteLine($"✓ Товар '{productName}' успешно забран с полки {shelfChoice}, слот {slot}");
            }
            else
            {
                Console.WriteLine($"Ошибка: слот {slot} на полке {shelfChoice} пуст!");
            }
        }

        private static void ShowJournals()
        {
            Console.WriteLine("\n=== ЖУРНАЛЫ СОБЫТИЙ ===");

            Console.WriteLine("\n--- Журнал размещений ---");
            var placedEntries = placedJournal.GetAllEntries();
            if (placedEntries.Count == 0)
                Console.WriteLine("  (пусто)");
            else
                foreach (var entry in placedEntries)
                    Console.WriteLine($"  {entry.ToScreenLine()}");

            Console.WriteLine("\n--- Журнал изъятий ---");
            var takenEntries = takenJournal.GetAllEntries();
            if (takenEntries.Count == 0)
                Console.WriteLine("  (пусто)");
            else
                foreach (var entry in takenEntries)
                    Console.WriteLine($"  {entry.ToScreenLine()}");

            Console.WriteLine("\n--- Журнал перемещений ---");
            var movedEntries = movedJournal.GetAllEntries();
            if (movedEntries.Count == 0)
                Console.WriteLine("  (пусто)");
            else
                foreach (var entry in movedEntries)
                    Console.WriteLine($"  {entry.ToScreenLine()}");

            Console.WriteLine("\n--- Текущее состояние склада ---");
            shelfA.Display();
            shelfB.Display();
        }
    }
}
