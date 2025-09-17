namespace ZooApp
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Animal panda = new Animal("Panda", "Mamal", "Herbivore");
            //panda.MakeSound();

            
            Animal giraffe = new Animal("Giraffe", "Mamal", "Herbivore");
            Animal elephante = new Animal("Elephant", "Mamal", "Herbivore");
            Animal tiger = new Animal("Tiger", "Mamal", "Carnivore");

            List<Animal> zoolist = new List<Animal>();
            zoolist.Add(panda);
            zoolist.Add(giraffe);
            zoolist.Add(elephante);
            zoolist.Add(tiger);

            Console.WriteLine("Animals in the Zoo so far: ");
            foreach (Animal a in zoolist)
            {
                Console.WriteLine($"Animal: {a.Name} Diet: {a.Diet} ");
                a.GetSpecies();
            }

            ZooKeeper keeper = new ZooKeeper("Luffy");

            Console.WriteLine("\n\n");

            keeper.FeedAnimal(tiger);
            keeper.FeedAnimal(giraffe);
            keeper.FeedAnimal(panda);
            keeper.FeedAnimal(elephante);


            Console.ReadKey();


        }
    }
}
