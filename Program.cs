namespace Assignments_5._3._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int val = CountSteps(5);
            Console.WriteLine($"There are {val} ways to climb the top");
        }

        static int CountSteps(int n)
        {
            // Not optimal using fibonancci sequence.
            //    if (n <= 2) return n;

            //    return CountSteps(n - 1) + CountSteps(n - 2);

            // DP bottom up solution
            if (n <= 2) return n;

            int one = 1;
            int two = 2;
            int i = 3;
            int current = 0;

            while (i <= n)
            {
                current = one + two; // Starting at step 3 basically.
                one = two;
                two = current;
                i++;
            }

            return two;
        }
    }
}
