using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal struct Item : IUsable, ITradable
    {

        public string Name { get; set; }
        public string Type { get; set; }
        public int Value { get; set; }
        public bool IsUsed = false;

        public void Trade()
        {
            Console.WriteLine("This item is trading by its value.");
        }

        
        public Item(string name, string type, int value, bool isUsed=false)
        {
            Name = name;
            Type = type;
            Value = value;
            IsUsed = isUsed;
            GameStats.RegisterItem(this);
        }
        public void Use()
        {
            if(!IsUsed)
            {
                Console.WriteLine($"{Name} item is used!");
            }
            else Console.WriteLine($"{Name} hasnt used yet!");
           
        }
        public override string ToString()
        {
            return $"Item: {Name} {Type} {Value}  IsUsed? {IsUsed}";
        }
    }
}
