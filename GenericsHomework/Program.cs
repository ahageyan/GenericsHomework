using System;

namespace GenericsHomework;

class Program
{
    static void Main(string[] args)
    {
        RunEx01();
        RunEx02();
        RunEx03();
        RunEx04();
        RunEx05();
    }

    static void RunEx01()
    {
        Console.WriteLine("=== Ex01 - Generic Pair ===");
        try
        {
            var p = new Pair<int, string>(7, "seven");
            var swapped = p.SwapSides();
            Console.WriteLine($"Original: {p}");
            Console.WriteLine($"Swapped:  {swapped}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"FAILED: {ex.Message}");
        }
        Console.WriteLine();
    }

    static void RunEx02()
    {
        Console.WriteLine("=== Ex02 - Filter and Project ===");
        try
        {
            int[] numbers = { 1, 2, 3, 4, 5 };
            int[] evens = Sequence.Filter(numbers, n => n % 2 == 0);
            string[] labels = Sequence.Project(evens, n => $"N{n}");
            Console.WriteLine($"Source: [{string.Join(", ", numbers)}]");
            Console.WriteLine($"Evens:  [{string.Join(", ", evens)}]");
            Console.WriteLine($"Labels: [{string.Join(", ", labels)}]");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"FAILED: {ex.Message}");
        }
        Console.WriteLine();
    }

    static void RunEx03()
    {
        Console.WriteLine("=== Ex03 - Constraint ===");
        try
        {
            Widget w = Factory.CreateInitialized<Widget>();
            Console.WriteLine($"Widget created. IsInitialized: {w.IsInitialized}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"FAILED: {ex.Message}");
        }
        Console.WriteLine();
    }

    static void RunEx04()
    {
        Console.WriteLine("=== Ex04 - Top-N Buffer ===");
        try
        {
            var buffer = new TopNBuffer<int>(3);
            int[] values = { 5, 1, 9, 3, 7, 2 };
            foreach (int v in values)
                buffer.Add(v);

            int[] top3 = buffer.Snapshot();
            Console.WriteLine($"Values: [{string.Join(", ", values)}]");
            Console.WriteLine($"Top 3:  [{string.Join(", ", top3)}]");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"FAILED: {ex.Message}");
        }
        Console.WriteLine();
    }

    static void RunEx05()
    {
        Console.WriteLine("=== Ex05 - Retry Executor ===");
        try
        {
            int callCount = 0;
            Result<string> result = RetryExecutor.Execute(() =>
            {
                callCount++;
                if (callCount < 3)
                    throw new InvalidOperationException("not yet");
                return "done";
            }, maxAttempts: 5);

            Console.WriteLine($"Success: {result.Success}, Attempts: {result.Attempts}, Value: {result.Value}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"FAILED: {ex.Message}");
        }
        Console.WriteLine();
    }
}