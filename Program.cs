using _20._08.Models;

namespace _20._08
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Fruit apple = new Apple
            {
                Price = 10,
                Sort = "Qizilehmedi",
                VitaminA = 1,
                VitaminB = 2


            };

            Fruit pineapple = new Pineapple
            {
                Price = 20,
                Sort = "red spanish",
                VitaminD = 3,
                VitaminE = 4

            };

            Fruit orange = new Orange
            {
                Price = 30,
                Sort = "navel",
                VitaminC = 5
            };
            Fruit[] basket = { apple, pineapple, orange };
            foreach (Fruit fruit in basket)
            {
                Console.WriteLine($"\n{fruit.GetType().Name}:");
                Console.WriteLine($"Price: {fruit.Price}, Sort: {fruit.Sort}");

                if (fruit is Apple a)
                {
                    Console.WriteLine($"Vitamin A: {a.VitaminA}, Vitamin B: {a.VitaminB}");
                }
                else if (fruit is Pineapple p)
                {
                    Console.WriteLine($"Vitamin E: {p.VitaminE}, Vitamin D: {p.VitaminD}");
                }
                else if (fruit is Orange o)
                {
                    Console.WriteLine($"Vitamin C: {o.VitaminC}");
                }
                fruit.Taste();
            }

        }
    }
}

