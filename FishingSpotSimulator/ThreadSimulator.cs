
public class ThreadSimulator
{

    public void CheckSpot(FishingSpot spot)
    {
        if (spot.MaxCheckpoints < 0)  // lager error ved invalid input data - istedenfor false completion
        {
        throw new ArgumentOutOfRangeException();
        }

        if (spot.DelayMs < 0)
        {
        throw new ArgumentOutOfRangeException();
        }

        if (string.IsNullOrWhiteSpace(spot.Name))  // sjekker at navn er valid
        {
        throw new ArgumentException();
        }

        Console.WriteLine($"Checking spot {spot.Name}");
        for (int i = 0; i <= spot.MaxCheckpoints; i++)
        {
            Console.WriteLine($"Checkpoint {spot.Name} {i}");
            Thread.Sleep(spot.DelayMs);   // Kan ikke arbeide i X tid. Kan ikke gjøre annet i mellomtiden.
        }
        Console.WriteLine($"{spot.Name} Check complete!");

    }
}