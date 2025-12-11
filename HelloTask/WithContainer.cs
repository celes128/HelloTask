using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelloTask.Examples
{
    internal static class WithContainer
    {
        public static async Task RunAsync()
        {
            const int itemCount = 20;

            // Option A — collection concurrente (ordre non garanti)
            var concurrentResults = new ConcurrentBag<int>();
            var tasks = new List<Task>(itemCount);

            for (int i = 0; i < itemCount; i++)
            {
                int value = i; // capture sûre
                tasks.Add(Task.Run(async () =>
                {
                    await Task.Delay(1000);
                    concurrentResults.Add(value);
                }));
            }

            await Task.WhenAll(tasks);
            Console.WriteLine($"ConcurrentBag: count = {concurrentResults.Count}; items = {string.Join(", ", concurrentResults.OrderBy(x => x))}");

            // Option B — List protégée par un lock (ordre d'insertion possible)
            var lockedResults = new List<int>();
            object sync = new();
            tasks.Clear();

            for (int i = 0; i < itemCount; i++)
            {
                int value = i;
                tasks.Add(Task.Run(async () =>
                {
                    await Task.Delay(1000);
                    lock (sync)
                    {
                        lockedResults.Add(value);
                    }
                }));
            }

            await Task.WhenAll(tasks);
            Console.WriteLine($"Locked List: count = {lockedResults.Count}; items = {string.Join(", ", lockedResults)}");
        }
    }
}