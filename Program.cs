using System;

// El método se define al final o se usa una función local
decimal amountToConvert = 0;
decimal rate = 0;

try
{
    Console.Write("Enter the amount to convert: ");
    amountToConvert = decimal.Parse(Console.ReadLine());

    Console.Write("Enter the exchange rate: ");
    rate = decimal.Parse(Console.ReadLine());

    decimal result = ConvertCurrency(amountToConvert, rate);
    Console.WriteLine($"Converted Amount: {result}");
}
catch (FormatException)
{
    Console.WriteLine("Invalid input.");
}
catch (ArgumentException ex)
{
    Console.WriteLine(ex.Message);
}

// Función local
decimal ConvertCurrency(decimal amount, decimal exchangeRate)
{
    if (amount < 0) throw new ArgumentException("Amount cannot be negative.");
    return amount * exchangeRate;
}