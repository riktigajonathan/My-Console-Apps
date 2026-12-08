namespace test
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("skriv nåt bra \n\n");

            int number;
            string input = Console.ReadLine();
            bool successful = UnsafeTryParse(input, out number);

            Console.WriteLine($"returned {successful}! {input} was the input, {number} was the int");
            
            Main(args);
        }

        static bool UnsafeTryParse(string input, out int result)
        {
            if (input == "")
            {
                result = 0;
                return false;
            }

            foreach (char c in input)
            {
                int parsed;

                int.TryParse((string)c.ToString(), out parsed);

                if (parsed.ToString()[0] != c)
                {
                    result = 0;
                    return false;
                }
            }

            result = int.Parse(input);
            return true;
        }
    }
}
