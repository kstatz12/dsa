internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");

    }

    public string Truncate(string input, int maxLength)
    {
        if(input.Length <= maxLength)
        {
            return input;
        }

        return input.Substring(0, maxLength - 1);
    }
}
