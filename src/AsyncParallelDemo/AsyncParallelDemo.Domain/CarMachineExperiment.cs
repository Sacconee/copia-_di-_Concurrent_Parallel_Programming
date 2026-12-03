
public class CarMachineExperiment
{
    private const int Frames = 36;
    private const int FrameDelayMilliseconds = 120;
    private const int PrimeSearchLimit = 6_000_000;
    private const string Car = "  o_o\\";

    public static void RunSynchronously()
    {
        // per 36 volte voglio spostare la mia macchina
        for(int i = 0; i < Frames; i++)
        {
            RenderCar(i);
            Thread.Sleep(FrameDelayMilliseconds); // il thread corrente rimane fermo per 120 ms ogni volta prima di un nuovo rendering
        }    
        
        RenderStatus($"Calcolo CPU: primi fino a {PrimeSearchLimit} (in corso, thread bloccato)");
        int primeCount = CountPrimes(6_000_000);
    }

    private static int CountPrimes(int limit)
    {
        int count = 0;
        for(int candidate = 2; candidate <= limit; candidate++)
        {
            
        }
    }

    public static void RunAsynchronously()
    {
        
    }

    // Più attività possono scrivere sulla console; il lock rende indivisibile ogni aggiornamento di posizione.
    private static readonly object ConsoleLock = new();

    private static void RenderCar(int frame)
    {
        lock (ConsoleLock)
        {
            const int row = 4;
            int maxOffset = Math.Max(0, Math.Min(50, Console.WindowWidth - Car.Length - 1));
            int offset = (int)((long)frame * maxOffset / (Frames - 1));
            Console.SetCursorPosition(0, row);
            Console.Write(new string(' ', maxOffset + Car.Length + 2)); // Cancella la posizione precedente dell'auto.
            Console.SetCursorPosition(offset, row);
            Console.Write(Car);
        }
    }

    private static void RenderStatus(string message)
    {
        lock (ConsoleLock)
        {
            Console.SetCursorPosition(0, 5);
            Console.Write(message.PadRight(Math.Max(1, Console.WindowWidth - 1)));
        }
    }
}