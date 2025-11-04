using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Inventory
    {
        public Item[] items;

        public Inventory(Item[] initialItems)
        {
            items = new Item[initialItems.Length];
            for(int i = 0; i < initialItems.Length; i++)
            {
                items[i] = initialItems[i];
            }
        }
        public Item this[int index]
        {
            get
            {
                if (index < 0 || index >= items.Length)
                    Console.WriteLine(items[index]);
                return items[index];
            }
            set
            {
                if (index < 0 || index >= items.Length)
                items[index] = value;
            }
        }
        public int Count
        {
            get { return items.Length; }
        }
        public void ShowAll()
        {
            
            for (int i = 0; i < items.Length; i++)
            {
                Console.WriteLine($"{i}.item {items[i]}");
            }
            
        }

    }
}
