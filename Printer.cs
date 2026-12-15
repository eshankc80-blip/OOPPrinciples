namespace OOPPrinciples
{
    public class Printer
    {
        // TODO 1: Print(string message)
        public void Print(string message)
        {
            Console.WriteLine($"{message}");
        }
        // TODO 2: Print(int number)
        public void Print(int number)
        {
            Console.WriteLine($"{number}");
        }
        // TODO 3: Print(string message, int count) — print message count times
        public void Print(string message, int count)
        {
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine(message);
            }
        }
    }
}