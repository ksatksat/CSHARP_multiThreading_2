using System;
using System.Collections.Generic;
using System.Threading;

class Program
{
    static void Main()
    {
        int counter = 0;
        var threads = new List<Thread>();

        for (int i = 0; i < 4; i++)
        {
            var t = new Thread(() =>
            {
                for (int j = 0; j < 100_000; j++)
                    counter++;                  // ❌ NOT safe
            });
            threads.Add(t);
            t.Start();
        }

        foreach (var t in threads) t.Join();

        Console.WriteLine($"Expected 400000, got {counter}");   // usually less!
    }
}
/*
The big danger, a race condition
When two threads change the same variable at the same time, results become wrong and unpredictable.
OUTPUT:
Expected 400000, got 269896
*/