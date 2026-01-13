using System;

// Value types store data directly in memory, while reference types store a pointer to the data.
// For currency values, we use decimal because it provides higher precision and avoids issues with floating-point arithmetic.
// float and double are value types that can introduce rounding errors when dealing with financial calculations.

decimal ConvertCurrency(decimal amount, decimal exchangeRate)
{
    if (amount < 0)
    {
        throw new ArgumentException("Amount cannot be negative.");
    }

    return amount * exchangeRate;
}

class Program
{
    static void Main()
    {
        try
        {
            Console.Write("Enter the amount to convert: ");
            decimal amount = decimal.Parse(Console.ReadLine());

            Console.Write("Enter the exchange rate: ");
            decimal exchangeRate = decimal.Parse(Console.ReadLine());

            decimal result = ConvertCurrency(amount, exchangeRate);
            Console.WriteLine($"Converted Amount: {result}");
        }
        catch (FormatException)
        {
            Console.WriteLine("Invalid input. Please enter a valid number.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
