using System;
using System.Threading;

class Program
{ 
    static void Main()
    {
        Console.WriteLine("Loading... Press ESC to cancel.");
         
        CancellationTokenSource cts = new CancellationTokenSource();
        CancellationToken token = cts.Token;
         
        ThreadPool.QueueUserWorkItem(_ => LoadProcess(token));
         
        while (true)
        {
            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(intercept: true);
                if (key.Key == ConsoleKey.Escape)
                { 
                    cts.Cancel();
                    break;
                }
            }
        }
         
        Thread.Sleep(200);
    }

    static void LoadProcess(CancellationToken token)
    {
        int total = 100;  
        for (int i = 0; i <= total; i++)
        {
            if (token.IsCancellationRequested)
            {
                Console.WriteLine("\nThe download has been cancelled!");
                return;
            }

             
            int barLength = 20;
            int filledLength = i * barLength / total;
            string bar = "[" + new string('#', filledLength) + new string('.', barLength - filledLength) + $"] {i}%";
             
            Console.SetCursorPosition(0, Console.CursorTop);
            Console.Write(bar);

            Thread.Sleep(100);  
        }

        Console.WriteLine("\nDownload complete!");
    }
}
