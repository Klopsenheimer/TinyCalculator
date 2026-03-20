Console.WriteLine("== Tiny Calculator ==");

Console.ForegroundColor = ConsoleColor.Cyan;
Console.Write("Erster Operand: ");
int a = int.Parse(Console.ReadLine());
Console.Write("Zweiter Operand: ");
int b = int.Parse(Console.ReadLine());
Console.ResetColor();

Console.ForegroundColor= ConsoleColor.DarkYellow;
Console.WriteLine($"{a} + {b} = {a + b}");
Console.ForegroundColor=ConsoleColor.Yellow;
Console.WriteLine($"{a} - {b} = {a - b}");
Console.ForegroundColor = ConsoleColor.DarkGreen;
Console.WriteLine($"{a} * {b} = {a * b}");
Console.ForegroundColor = ConsoleColor.Green;
if (b  == 0)
{
    Console.WriteLine($"{a} / {b} = undefiniert");
}
else
{
    Console.WriteLine($"{a} / {b} = {(double)a / b}");
}
Console.ResetColor(); 
