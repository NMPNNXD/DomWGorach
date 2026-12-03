const int ArrayLength = 50;
const int MinimumValue = 1;
const int MaximumValue = 100;

int[] numbers = FillArray(ArrayLength, MinimumValue, MaximumValue);

Console.WriteLine("Wyszukiwanie wartości w tablicy metodą wartownika");
Console.WriteLine($"Tablica zawiera {numbers.Length} liczb z zakresu {MinimumValue}-{MaximumValue}.");

int searchedValue = ReadInteger("Podaj szukaną liczbę całkowitą: ");
int foundIndex = SearchWithSentinel(numbers, searchedValue);

Console.WriteLine();
Console.WriteLine("Zawartość tablicy:");
Console.WriteLine(string.Join(", ", numbers));

if (foundIndex >= 0)
{
    Console.WriteLine($"Wartość {searchedValue} odnaleziono po raz pierwszy pod indeksem {foundIndex}.");
}
else
{
    Console.WriteLine($"Wartości {searchedValue} nie znaleziono w tablicy.");
}

static int[] FillArray(int length, int minimumValue, int maximumValue)
{
    int[] numbers = new int[length];

    for (int index = 0; index < numbers.Length; index++)
    {
        numbers[index] = Random.Shared.Next(minimumValue, maximumValue + 1);
    }

    return numbers;
}

/*
nazwa funkcji: SearchWithSentinel
argumenty: numbers - tablica liczb całkowitych przeznaczona do przeszukania
searchedValue - wartość wyszukiwana w tablicy
typ zwracany: int, indeks pierwszego znalezionego elementu lub -1, gdy go nie znaleziono
informacje: Funkcja realizuje algorytm przeszukiwania tablicy z wartownikiem.
autor: Jakub Kryszewski
*/
static int SearchWithSentinel(int[] numbers, int searchedValue)
{
    int[] tableWithSentinel = new int[numbers.Length + 1];
    Array.Copy(numbers, tableWithSentinel, numbers.Length);
    tableWithSentinel[^1] = searchedValue;

    int index = 0;
    while (tableWithSentinel[index] != searchedValue)
    {
        index++;
    }

    return index == numbers.Length ? -1 : index;
}

static int ReadInteger(string prompt)
{
    while (true)
    {
        Console.Write(prompt);

        if (int.TryParse(Console.ReadLine(), out int value))
        {
            return value;
        }

        Console.WriteLine("Nieprawidłowa wartość. Wprowadź liczbę całkowitą.");
    }
}
