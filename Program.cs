namespace Challenge2._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("enter a character");
            char baseCharacter = Convert.ToChar(Console.ReadLine());
            Console.WriteLine("enter the size of the base to make your triangle?");
            int baseNum = Convert.ToInt32(Console.ReadLine());
            for (int i = baseNum; i >= 0; i--)
            {
                string output = new string(baseCharacter, i);
                Console.WriteLine(output);
            }
        }
    }
}
