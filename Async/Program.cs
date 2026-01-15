namespace Async
{
    using System;
    using System.Diagnostics;
    using System.Threading.Tasks;

    class AsyncExamples
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== Завдання 1 ===");
            string data = await LoadDataAsync();
            Console.WriteLine(data + "\n");

            Console.WriteLine("=== Завдання 2 ===");
            await ParallelDownloadsAsync();

            Console.WriteLine("\n=== Завдання 3 ===");
            await FirstToFinishAsync();

            Console.WriteLine("\n=== Завдання 4 ===");
            await CompareExecutionTimes();
        }

        static async Task<string> LoadDataAsync()
        {
            await Task.Delay(2000);
            return "Дані завантажено!";
        }

        static async Task ParallelDownloadsAsync()
        {
            var tasks = new Task<string>[]
            {
            DownloadFileAsync("File1"),
            DownloadFileAsync("File2"),
            DownloadFileAsync("File3")
            };

            string[] results = await Task.WhenAll(tasks);
            Console.WriteLine("Усі файли завантажено:");
            foreach (var result in results) Console.WriteLine(result);
        }

        static async Task<string> DownloadFileAsync(string fileName)
        {
            await Task.Delay(2000);
            return $"{fileName} завантажено";
        }

        static async Task FirstToFinishAsync()
        {
            var tasks = new Task<string>[]
            {
            DownloadFromServerAsync("Server1"),
            DownloadFromServerAsync("Server2"),
            DownloadFromServerAsync("Server3")
            };

            Task<string> firstTask = await Task.WhenAny(tasks);
            string winner = await firstTask;
            Console.WriteLine($"Першим завершив {winner}");

            foreach (var task in tasks)
            {
                if (!task.IsCompleted)
                    task.ContinueWith(t => {});
            }
        }

        static async Task<string> DownloadFromServerAsync(string serverName)
        {
            Random rnd = new();
            int delay = rnd.Next(1000, 4000);
            await Task.Delay(delay);
            return serverName;
        }

        static async Task CompareExecutionTimes()
        {
            var sw = new Stopwatch();

            sw.Start();
            await SimulateWorkAsync("Task1");
            await SimulateWorkAsync("Task2");
            await SimulateWorkAsync("Task3");
            sw.Stop();
            long sequentialTime = sw.ElapsedMilliseconds;

            sw.Restart();
            var task1 = SimulateWorkAsync("Task1");
            var task2 = SimulateWorkAsync("Task2");
            var task3 = SimulateWorkAsync("Task3");
            await Task.WhenAll(task1, task2, task3);
            sw.Stop();
            long parallelTime = sw.ElapsedMilliseconds;

            Console.WriteLine($"Послідовно: {sequentialTime} мс");
            Console.WriteLine($"Паралельно: {parallelTime} мс");
            Console.WriteLine($"Різниця: {sequentialTime - parallelTime} мс");
        }

        static async Task SimulateWorkAsync(string taskName)
        {
            await Task.Delay(1000);
        }
    }
}
