using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZooApp
{
    public class Animal
    {
        public string Name;
        string Species;
        public string Diet;


        public Animal(string name, string species, string diet)
        {
            Name = name;
            Species = species;
            Diet = diet;
        }

        public void MakeSound()
        {
            Console.WriteLine("***SOUNDS***");
        }

        public void GetSpecies()
        {
            Console.WriteLine($"Species: {Species},");
        }



    }
}
