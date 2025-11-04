using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal static class GameStats
    {
        private static Item[] items= new Item[3];
        private static int Count=0;
        public static int TotalItems { get { return Count; } }
        public static void RegisterItem(Item item)
        {
            if (Count >= items.Length)
            {

                Array.Resize(ref items, items.Length + 1);
                items[items.Length] = item;
            }
            items[Count++] = item;

        }
        public static void ShowAllItems()
        {
            for(int i = 0; i < items.Length; i++)
            {
                Console.WriteLine(items[i]);
            }
            if (Count == 0)
            {
                Console.WriteLine("There is no Item");
            }

        }
        public static void AverageValue(Item item)
        {
            double Ortalama = 0;
            for (int i = 0;i < items.Length;i++)
            {
               
                Ortalama=Ortalama+item.Value;
                
            }
            Ortalama /= items.Length;
            Console.WriteLine(Ortalama);
        }
        public static void ShowStats()
        {
            Console.WriteLine($"Total Items: {TotalItems}");
        }

    }
}
