using System;
using System.ComponentModel;

namespace Testing
{
    class Program
    {
        public static void Main(string[] args)
        {
            var a = double.Parse(args[0]);
            var b = double.Parse(args[1]);

            Square square = new Square(a, b);
            Circle circle = new Circle(a, b);
            
            Console.WriteLine(circle.GetScope());
            
            Console.Write("Wie heißt du? ");
            string name = Console.ReadLine();
            Console.WriteLine($"Hallo {name}");
        }

        private static void Pre(string[] x)
        {
            foreach (var i in x)
            {
                Console.WriteLine(i + "hallo");
            }
        }
    }
}