using System.Security.Cryptography.X509Certificates;

namespace Topic_7___Assignment_7._2
{
internal class Program
{
static void Main(string[] args)
{
    task1();
    task2();
    task3();
}
    public static void task1()
    {
        Console.WriteLine("Count down starts now!");

        for (int i = 10; i >= 0; i = i - 1)
        {
            Console.WriteLine(i + ".");
        }
        Console.WriteLine();
        Console.WriteLine("BLAST OFF!!!");
    }

    public static void task2()
    {
        Console.WriteLine();
        Console.WriteLine(" X's and Y's");

        for (int x = -10; x <= 10; x = x + 2)
        {
            int y = x * x;
            Console.WriteLine(x + " \t " + y);
        }
    }

    public static void task3()
    {
       Console.WriteLine();
       Console.WriteLine("Enter your name: ");
       string name = Console.ReadLine();
       name = name.ToLower();

       int times = 10;

            if (name == "aldworth")
            {
                times = 5;
            }

            for (int i = 1; i <= times; i = i + 1)
            {
                Console.WriteLine(name);
            }
            Console.ReadLine();
        }

    }
}


