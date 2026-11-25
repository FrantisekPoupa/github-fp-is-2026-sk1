string again = "a";
while (again.ToLower() == "a")
{
Console.Clear();
Console.Write("Zadejte počet čísel k vygenerování (kladné číslo): ");
int count;
while (!int.TryParse(Console.ReadLine(), out count) || count <= 0)
{
    Console.Write("Neplatný vstup. Zadejte celé kladné číslo: ");
}

Console.Write("Zadejte dolní mez: ");
int min;
while (!int.TryParse(Console.ReadLine(), out min))
{
    Console.Write("Neplatný vstup. Zadejte celé číslo: ");
}

Console.Write("Zadejte horní mez: ");
int max;
while (!int.TryParse(Console.ReadLine(), out max) || max < min)
{
    Console.Write($"Neplatný vstup. Horní mez musí být větší nebo rovna dolní mezi ({min}). Zadejte znovu: ");
}

// 2. Inicializace pole a generátoru pseudonáhodných čísel
int[] numbers = new int[count];
Random random = new Random();

// Proměnné pro statistiky
int positive = 0, negative = 0, zeros = 0;
int even = 0, odd = 0;

Console.WriteLine("\n--- Vygenerovaná čísla ---");

// 3. Generování čísel, uložení do pole a výpis
for (int i = 0; i < count; i++)
{
    numbers[i] = random.Next(min, max + 1);

    Console.Write(numbers[i] + (i < count - 1 ? ", " : ""));

    if (numbers[i] > 0)
    {
        positive++;
    }
    else if (numbers[i] < 0)
    {
        negative++;
    }
    else
    {
        zeros++;
    }

    if (numbers[i] % 2 == 0)
    {
        even++;
    }
    else
    {
        odd++;
    }
}
Console.WriteLine("\n\n--- Výsledky analýzy ---");
Console.WriteLine($"Kladných čísel: {positive}");
Console.WriteLine($"Záporných čísel: {negative}");
Console.WriteLine($"Nulových čísel:  {zeros}");
Console.WriteLine($"Sudých čísel:   {even}");
Console.WriteLine($"Lichých čísel:  {odd}");
    Console.Write("\nChcete spustit program znovu? (a/n): ");
    again = Console.ReadLine();
}