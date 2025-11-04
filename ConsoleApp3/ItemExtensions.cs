using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal static class ItemExtensions
    {
        public static bool IsRare(this Item item)
        {
            if (item.Value > 100)
                return true;
            else return false;
        }
    }
}
