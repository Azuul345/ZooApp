using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZooApp
{
    internal class ZooKeeper
    {
        string Name;

        public ZooKeeper(string name)
        {
            Name = name;
        }

        public void FeedAnimal(Animal a)
        {
            Console.WriteLine($"{Name} is feeding {a.Name}");
        }

    }
}
