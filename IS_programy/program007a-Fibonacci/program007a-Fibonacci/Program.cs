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
    int minBound;
    while (!int.TryParse(Console.ReadLine(), out minBound))
    {
        Console.Write("Neplatný vstup. Zadejte celé číslo: ");
    }

    Console.Write("Zadejte horní mez: ");
    int maxBound;
    while (!int.TryParse(Console.ReadLine(), out maxBound) || maxBound < minBound)
    {
        Console.Write($"Neplatný vstup. Horní mez musí být větší nebo rovna dolní mezi ({minBound}). Zadejte znovu: ");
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
        numbers[i] = random.Next(minBound, maxBound + 1);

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

    // 4. Hledání maxima, minima a jejich prvních pozic (počítáno od 1 jako v ukázce)
    int maxVal = numbers[0];
    int firstMaxPos = 1;
    int minVal = numbers[0];
    int firstMinPos = 1;

    for (int i = 1; i < count; i++)
    {
        if (numbers[i] > maxVal)
        {
            maxVal = numbers[i];
            firstMaxPos = i + 1;
        }

        if (numbers[i] < minVal)
        {
            minVal = numbers[i];
            firstMinPos = i + 1;
        }
    }

    Console.WriteLine("\n\n--- Výsledky analýzy ---");
    Console.WriteLine($"Kladných čísel: {positive}");
    Console.WriteLine($"Záporných čísel: {negative}");
    Console.WriteLine($"Nulových čísel:  {zeros}");
    Console.WriteLine($"Sudých čísel:   {even}");
    Console.WriteLine($"Lichých čísel:  {odd}");
    Console.WriteLine($"Maximum: {maxVal}");
    Console.WriteLine($"Pozice prvního maxima: {firstMaxPos}");
    Console.WriteLine($"Minimum: {minVal}");
    Console.WriteLine($"Pozice prvního minima: {firstMinPos}");

    if (maxVal < 0)
    {
        Console.WriteLine("Záporné číslo se tímto postupem nepřevádí.");
    }
    else if (maxVal == 0)
    {
        Console.WriteLine("0");
    }
    else
    {
        int temp = maxVal;
        int[] bits = new int[32];
        int bitCount = 0;

        while (temp > 0)
        {
            bits[bitCount] = temp % 2;
            temp /= 2;
            bitCount++;
        }

        for (int i = bitCount - 1; i >= 0; i--)
        {
            Console.Write(bits[i]);
        }
        Console.WriteLine();
    }

    Console.Write("\nChcete spustit program znovu? (a/n): ");
    again = Console.ReadLine() ?? "n";
}