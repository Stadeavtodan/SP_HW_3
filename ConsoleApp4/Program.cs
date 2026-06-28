//ManualResetEvent mre = new ManualResetEvent(false);
//void Worker(int id)
//{
//    Console.WriteLine($"Потік {id} очікує");
//    mre.WaitOne(); // Чекаємо, поки не буде встановлено сигнал
//    Console.WriteLine($"Потік {id} запущено");
//    while (true)
//    {
//        // Імітація роботи
//        Thread.Sleep(1000);
//        Console.WriteLine($"Потік {id} працює...");
//        mre.WaitOne();
//    }

//}

//for (int i = 0; i < 10; i++)
//{
//    int threadId = i; // Локальна змінна для замикання
//    new Thread(() => Worker(threadId)).Start();
//}

//Console.WriteLine("Натисніть будь-яку клавішу, щоб запустити потоки...");
//Console.ReadKey(true);
//mre.Set(); // Встановлюємо сигнал, щоб запустити всі потоки

//while (true)
//{
//    var key = Console.ReadKey(true);
//    if (key.Key == ConsoleKey.Spacebar)
//    {
//        Console.WriteLine("Пауза...");
//        mre.Reset(); // Скидаємо сигнал, щоб зупинити всі потоки
//    }
//    else if (key.Key == ConsoleKey.Enter)
//    {
//        Console.WriteLine("Продовження...");
//        mre.Set(); // Встановлюємо сигнал, щоб запустити всі потоки
//    }
//}


ManualResetEvent mre = new ManualResetEvent(true);
void Worker(int id)
{
    while (true)
    {
        mre.WaitOne();
        Thread.Sleep(1000);
        Console.WriteLine($"Thread {id} is working...");
    }
}

for(int i = 0; i < 5; i++)
{
    int threadId = i;
    new Thread(() => Worker(threadId)).Start();
}

while (true)
{
    var key = Console.ReadKey();
    if(key.Key == ConsoleKey.P)
    {
        Console.WriteLine("\tPause....");
        mre.Reset();
    }
    if (key.Key == ConsoleKey.R)
    {
        Console.WriteLine("\tContinue....");
        mre.Set();
    }
    if(key.Key == ConsoleKey.Q)
    {
        Console.WriteLine("\tQuiting...");
        mre.Reset();
        Environment.Exit(0);
    }
}