
public class ThreadSimulator
{
    public void CheckSpot(FishingSpot spot)
    {
        Console.WriteLine($"Checking spot {spot.Name}");
        for (int i = 0; i <= spot.MaxCheckpoints; i++)
        {
            Console.WriteLine($"Checkpoint {spot.Name} {i}");
            Thread.Sleep(spot.DelayMs);   // Kan ikke arbeide i X tid. Kan ikke gjøre annet i mellomtiden.
        }
        Console.WriteLine($"{spot.Name} Check complete!");
    }
}