using System.Text;

Console.WriteLine("== Tiny Calculator ==");
Console.OutputEncoding = Encoding.UTF8;
Console.ForegroundColor = ConsoleColor.Cyan;

int a = ReadOperand("Operand 1");
int b = ReadOperand("Operand 2");

Console.ResetColor();

Console.ForegroundColor = ConsoleColor.DarkYellow;
Console.WriteLine($"{a} + {b} = {a + b}");
Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine($"{a} - {b} = {a - b}");
Console.ForegroundColor = ConsoleColor.DarkGreen;
Console.WriteLine($"{a} * {b} = {a * b}");
Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine($"{a} / {b} = {(double)a / b}");
Console.ForegroundColor = ConsoleColor.Yellow;
int faculty = 1;
for (int i = 1; i <= a; i++)
{
    faculty = faculty * i;
}
Console.WriteLine($"{a}! = {faculty}");
int faculty1 = 1;
for (int i = 1; i <= b; i++)
{
    faculty1 = faculty1 * i;
}
Console.WriteLine($"{b}! = {faculty}");
Console.ResetColor();

static int ReadOperand(string title)
{
    Console.Write($"{title}: ");
    int operand;
    while (!int.TryParse(Console.ReadLine(), out operand))
    {
        Console.WriteLine($"FEHLER: {title} ist keine Zahl");
        Console.Write($"{title}: ");
    }

    return operand;
}