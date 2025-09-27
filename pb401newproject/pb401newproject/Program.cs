//namespace pb401newproject
//  1. 1 ile 100 araligindaki cüt ededlerin cemini tapan algorithm 
//{
//    internal class pb401
//    {
//        static void Main(string[] args)
//        {
//            int cemi = 0;
//            for (int i = 1; i <= 100; i++)
//            {
//                if (i % 2 == 0)
//                {
//                    cemi += i;
//                }
//                Console.WriteLine(cemi);
//            }
//        }
//    }
//}
//  2.Verilmish ededin sade ve ya murekkeb oldugunu tapan alqoritm:
//  Misal input 25 output "Murekkebdir"
//
//    internal class pb401
//{
//    static void Main(string[] args)

//    {
//        Console.WriteLine("Bir eded daxil edin");
//        int n = int.Parse(Console.ReadLine());
//        {
//            bool sade = true;

//            for (int i = 2; i < n; i++)
//            {
//                if (n % i == 0)
//                    sade = false;
//                break;
//            }
//                    {
//                        if (sade)
//                            Console.WriteLine("Sadedir");
//                        else
//                            Console.WriteLine("Murekkebdir");
//                    }
//                }
//            }
//        }

// 3.Verilmish ededin mertebelerini ekrana cap eden alqoritm

//using System.Transactions;

//internal class Program
//{
//    static void Main(string[] args)
//    {
//        Console.WriteLine("Enter a number");
//        int n = int.Parse(Console.ReadLine());
//        while (n > 0)
//        {
//            int LastNumber = n % 10;
//            Console.WriteLine(LastNumber);
//            n = n / 10;
//        }
//    }

//   4. Verilmish ededin 2 quvveti olub olmadigini tapan alqoritm misal:
//   input 6, output quvveti deyil.  input 8 output quvvetidir
//using System.Threading.Channels;
//using System;

//class Program
//{
//    static void Main()
//    {
//        Console.Write("Enter a number:");
//        int number = int.Parse(Console.ReadLine());

//        if (IsPowerOfTwo(number))
//            Console.WriteLine("It is a power of two.");
//        else
//            Console.WriteLine("It is not a  power of two.");
//    }
//      static bool IsPowerOfTwo(int n)
//    {
//        if (n < 1)
//            return false;

//        while (n % 2 == 0)
//        {
//            n = n / 2;
//        }

//        return n == 1;
//    }
//}
