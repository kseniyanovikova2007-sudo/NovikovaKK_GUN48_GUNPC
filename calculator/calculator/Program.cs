Console.Write("Enter the first number: ");
if (!int.TryParse(Console.ReadLine(), out int a))
{
    Console.WriteLine("Error! Invalid first number.");
    return;
}

Console.Write("Enter the second number: ");
if (!int.TryParse(Console.ReadLine(), out int b))
{
    Console.WriteLine("Error! Invalid second number.");
    return;
}

Console.Write("Enter the operator (&, |, or ^): ");
string op = Console.ReadLine();

int result;

switch (op)
{
    case "&":
        result = a & b;
        break;
    case "|":
        result = a | b;
        break;
    case "^":
        result = a ^ b;
        break;
    default:
        Console.WriteLine("Error! Invalid operator.");
        return;
}

Console.WriteLine($"Decimal: {result}");
Console.WriteLine($"Binary: {Convert.ToString(result, 2)}");
Console.WriteLine($"Hexadecimal: {Convert.ToString(result, 16)}");
