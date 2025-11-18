using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using ScottPlot;

class Program
{
    static void Main()
    {
        // Тестирование алгоритмов на небольшом наборе данных
        TestAlgorithms();
        
        // Запуск бенчмарка
        var benchmark = new SortingBenchmark();
        benchmark.Run();
    }

    static void TestAlgorithms()
    {
        Console.WriteLine("Тестирование алгоритмов сортировки:");
        
        string[] testWords = { "banana", "apple", "cherry", "date", "blueberry", "apple", "cherry" };
        string[] expectedSorted = { "apple", "apple", "banana", "blueberry", "cherry", "cherry", "date" };
        
        Console.WriteLine("Исходный массив: " + string.Join(", ", testWords));

        // Тестирование улучшенной пузырьковой сортировки
        var bubbleSorter = new ImprovedBubbleSort();
        string[] bubbleTest = (string[])testWords.Clone();
        bubbleSorter.Sort(bubbleTest);
        Console.WriteLine("Пузырьковая сортировка: " + string.Join(", ", bubbleTest));
        Console.WriteLine("Корректность: " + Enumerable.SequenceEqual(bubbleTest, expectedSorted));

        // Тестирование ABC-сортировки
        var abcSorter = new ABCSort();
        string[] abcTest = (string[])testWords.Clone();
        abcSorter.Sort(abcTest);
        Console.WriteLine("ABC-сортировка: " + string.Join(", ", abcTest));
        Console.WriteLine("Корректность: " + Enumerable.SequenceEqual(abcTest, expectedSorted));

        // Подсчет частот
        var frequencies = WordFrequencyCounter.Count(abcTest);
        Console.WriteLine("\nЧастоты слов:");
        foreach (var pair in frequencies.OrderBy(p => p.Key))
        {
            Console.WriteLine($"{pair.Key}: {pair.Value}");
        }
        Console.WriteLine();
    }
}

// Класс для генерации текста
public class TextGenerator
{
    private readonly string[] _wordDictionary;
    private readonly Random _random;

    public TextGenerator()
    {
        _wordDictionary = new[]
        {
            "the", "be", "to", "of", "and", "a", "in", "that", "have", "I", "it", "for", "not", "on", "with", "he",
            "as", "you", "do", "at", "this", "but", "his", "by", "from", "they", "we", "say", "her", "she", "or", "an",
            "will", "my", "one", "all", "would", "there", "their", "what", "so", "up", "out", "if", "about", "who",
            "get", "which", "go", "me", "when", "make", "can", "like", "time", "no", "just", "him", "know", "take",
            "people", "into", "year", "your", "good", "some", "could", "them", "see", "other", "than", "then", "now",
            "look", "only", "come", "its", "over", "think", "also", "back", "after", "use", "two", "how", "our", "work",
            "first", "well", "way", "even", "new", "want", "because", "any", "these", "give", "day", "most", "us"
        };
        _random = new Random();
    }

    public string[] GenerateWords(int wordCount)
    {
        var words = new string[wordCount];
        for (int i = 0; i < wordCount; i++)
        {
            words[i] = _wordDictionary[_random.Next(_wordDictionary.Length)];
        }
        return words;
    }
}

// Интерфейс для алгоритмов сортировки
public interface ISortAlgorithm
{
    string Name { get; }
    void Sort(string[] array);
}

// Улучшенная пузырьковая сортировка
public class ImprovedBubbleSort : ISortAlgorithm
{
    public string Name => "Улучшенная пузырьковая сортировка";

    public void Sort(string[] arr)
    {
        if (arr == null || arr.Length <= 1) return;

        bool swapped;
        int n = arr.Length;
        
        for (int i = 0; i < n - 1; i++)
        {
            swapped = false;
            for (int j = 0; j < n - i - 1; j++)
            {
                if (string.Compare(arr[j], arr[j + 1], StringComparison.Ordinal) > 0)
                {
                    // Меняем элементы местами
                    (arr[j], arr[j + 1]) = (arr[j + 1], arr[j]);
                    swapped = true;
                }
            }
            
            // Если не было обменов, массив отсортирован
            if (!swapped) break;
        }
    }
}

// ABC-сортировка (поразрядная для строк)
public class ABCSort : ISortAlgorithm
{
    public string Name => "ABC-сортировка";

    public void Sort(string[] arr)
    {
        if (arr == null || arr.Length <= 1) return;
        
        // Находим максимальную длину строки
        int maxLength = 0;
        foreach (string s in arr)
        {
            if (s != null && s.Length > maxLength)
                maxLength = s.Length;
        }

        // Сортируем по каждому символу, начиная с младшего разряда
        for (int digit = maxLength - 1; digit >= 0; digit--)
        {
            CountingSortByDigit(arr, digit);
        }
    }

    private void CountingSortByDigit(string[] arr, int digit)
    {
        const int range = 256; // ASCII characters
        string[] output = new string[arr.Length];
        int[] count = new int[range];

        // Подсчет количества каждого символа в текущем разряде
        foreach (string s in arr)
        {
            int charIndex = GetCharIndex(s, digit);
            count[charIndex]++;
        }

        // Накопительный счет
        for (int i = 1; i < range; i++)
        {
            count[i] += count[i - 1];
        }

        // Построение выходного массива
        for (int i = arr.Length - 1; i >= 0; i--)
        {
            int charIndex = GetCharIndex(arr[i], digit);
            output[--count[charIndex]] = arr[i];
        }

        // Копируем отсортированный массив обратно
        Array.Copy(output, arr, arr.Length);
    }

    private int GetCharIndex(string s, int digit)
    {
        if (s == null || digit >= s.Length)
            return 0; // '\0' для коротких строк или null
        return s[digit];
    }
}

// Класс для подсчета частот слов
public static class WordFrequencyCounter
{
    public static Dictionary<string, int> Count(string[] sortedWords)
    {
        var frequencies = new Dictionary<string, int>();
        
        if (sortedWords.Length == 0) return frequencies;
        
        string currentWord = sortedWords[0];
        int count = 1;
        
        for (int i = 1; i < sortedWords.Length; i++)
        {
            if (sortedWords[i] == currentWord)
            {
                count++;
            }
            else
            {
                frequencies[currentWord] = count;
                currentWord = sortedWords[i];
                count = 1;
            }
        }
        
        // Добавляем последнее слово
        frequencies[currentWord] = count;
        
        return frequencies;
    }
}

// Класс для проведения бенчмарков
public class SortingBenchmark
{
    private readonly TextGenerator _textGenerator = new TextGenerator();

    public void Run()
    {
        Console.WriteLine("Запуск бенчмарков...");
        
        // Тестируем разные размеры массивов
        int[] sizes = { 100, 500, 1000, 5000, 10000, 50000, 100000 };
        
        var bubbleResults = new List<BenchmarkResult>();
        var abcResults = new List<BenchmarkResult>();

        Console.WriteLine("| Размер | Пузырьковая (мс) | ABC-сортировка (мс) |");
        Console.WriteLine("|--------|------------------|---------------------|");

        for (int size = 0; size <= 20000; size+=100)
        {
            Console.WriteLine($"Тестирование для {size} слов...");
            
            // Генерируем слова
            string[] words = _textGenerator.GenerateWords(size);
            
            // Тестируем улучшенную пузырьковую сортировку (только для небольших размеров)
            double bubbleTime = -1;
            if (size <= 20000)
            {
                string[] bubbleWords = (string[])words.Clone();
                bubbleTime = MeasureSortingTime(new ImprovedBubbleSort(), bubbleWords);
                
                // Проверяем корректность сортировки
                if (!IsSorted(bubbleWords))
                {
                    Console.WriteLine($"Ошибка: пузырьковая сортировка для {size} слов выполнена некорректно!");
                }
            }

            // Тестируем ABC-сортировку
            string[] abcWords = (string[])words.Clone();
            double abcTime = MeasureSortingTime(new ABCSort(), abcWords);
            
            // Проверяем корректность сортировки
            if (!IsSorted(abcWords))
            {
                Console.WriteLine($"Ошибка: ABC-сортировка для {size} слов выполнена некорректно!");
            }

            bubbleResults.Add(new BenchmarkResult { Size = size, TimeMs = bubbleTime });
            abcResults.Add(new BenchmarkResult { Size = size, TimeMs = abcTime });

            string bubbleDisplay = bubbleTime >= 0 ? $"{bubbleTime,14:F2}" : "          N/A";
            Console.WriteLine($"| {size,6} | {bubbleDisplay} | {abcTime,19:F2} |");
        }

        // Строим графики
        CreatePlot(bubbleResults, "Улучшенная пузырьковая сортировка", "bubble_sort.png");
        CreatePlot(abcResults, "ABC-сортировка", "abc_sort.png");
        
        Console.WriteLine("Бенчмарк завершен!");
    }

    private double MeasureSortingTime(ISortAlgorithm algorithm, string[] words)
    {
        var stopwatch = Stopwatch.StartNew();
        algorithm.Sort(words);
        stopwatch.Stop();
        return stopwatch.Elapsed.TotalMilliseconds;
    }

    private bool IsSorted(string[] array)
    {
        for (int i = 0; i < array.Length - 1; i++)
        {
            if (string.Compare(array[i], array[i + 1], StringComparison.Ordinal) > 0)
                return false;
        }
        return true;
    }

    private void CreatePlot(List<BenchmarkResult> results, string title, string filename)
    {
        var plot = new Plot();
        
        // Фильтруем результаты, где время измерялось
        var validResults = results.Where(r => r.TimeMs >= 0).ToList();
        
        if (!validResults.Any()) return;
        
        double[] sizes = validResults.Select(r => (double)r.Size).ToArray();
        double[] times = validResults.Select(r => r.TimeMs).ToArray();

        var scatter = plot.Add.Scatter(sizes, times);
        scatter.Color = title.Contains("пузырьковая") ? Colors.Red : Colors.Blue;
        scatter.LineWidth = 3;
        scatter.MarkerSize = 6;

        plot.XLabel("Количество слов");
        plot.YLabel("Время выполнения (мс)");
        plot.Title(title);

        plot.SavePng(filename, 800, 600);
        Console.WriteLine($"График сохранен в {filename}");
    }
}

// Класс для хранения результатов бенчмарка
public class BenchmarkResult
{
    public int Size { get; set; }
    public double TimeMs { get; set; }
}