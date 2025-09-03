class Program
{
    static void Main(string[] args)
    {
        ArraySummer.ArraySum();
    }
}

class ArraySummer
{
    public static void ArraySum()
    {
        Console.WriteLine("Enter the number of elements desired for an array:");
        int totalElements = Convert.ToInt32(Console.ReadLine());
        int[] arrayElement = new int[totalElements];
        for (int i = 0; i < arrayElement.Length; i++)
        {
            Console.WriteLine("Enter an individual element using an integer:");
            arrayElement[i] = Convert.ToInt32(Console.ReadLine());
        }
        int sum = 0;
        foreach (int element in arrayElement)
        {
            sum += element;
        }
        Console.WriteLine($"The sum of the elements is {sum}.");

        Console.WriteLine("Would like to go again?(Y or N)");
        char userInput = Convert.ToChar(Console.ReadLine());
        if (userInput == 'Y' | userInput == 'y')
        {
            ArraySum();
        }
        else
        {
            Console.WriteLine("Goodbye!");
            return;
        }
    }
}
