namespace _20250916_LINQ_Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] source = new int[] { 1, -2, -3, -1, 2, 3 };


            {     // Extentions methods mode
                var res1 = source
                        .Where(IsMoreThan0)
                        /*.ToList()*/;    // ToList() make copy
                var res2 = source
                        .Where(n => n > 0);

                Console.Write("Res1: ");
                Print(res1);

                Console.Write("Res2: ");
                Print(res2);

                source[1] = 123;

                Console.WriteLine();
                Console.Write("Res1: ");
                Print(res1);

                Console.Write("Res2: ");
                Print(res2);
            }

            Console.ForegroundColor = ConsoleColor.Green;
            {    // Query mode (syntax sugar)
                var res1 = from n in source
                           where IsMoreThan0(n)
                           select n;
                           /*.ToList()*/;    // ToList() make copy
                var res2 = from n in source
                           where n > 0
                           select n;

                Console.Write("Res1: ");
                Print(res1);

                Console.Write("Res2: ");
                Print(res2);

                source[1] = 123;

                Console.WriteLine();
                Console.Write("Res1: ");
                Print(res1);

                Console.Write("Res2: ");
                Print(res2);
            }

            Console.WriteLine();
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Yellow;

            int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            var laterNumbers = numbers.SkipWhile((n, index) => n >= index);

            Console.WriteLine("All elements starting from first element less than its position:");
            foreach (var n in laterNumbers)
            {
                Console.WriteLine(n);
            }

        }

        public static void Print(IEnumerable<int> data)
        {
            foreach (var item in data)
            {
                Console.Write($"{item} ");
            }
            Console.WriteLine();
        }

        public static bool IsMoreThan0(int item)
        {
            bool ok = item > 0;

            return ok;
        }
    }
}
