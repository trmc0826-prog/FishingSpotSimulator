
public class ThreadSimulator
{
    public void CheckSpot(FishingSpot spot)
    {
        Console.WriteLine($"Checking spot {spot.Name}");
        for (int i = 0; i <= spot.MaxCheckpoints; i++)
        {
            Console.WriteLine($"Checkpoint {spot.Name} {i}");
            Thread.Sleep(spot.DelayMs);
        }
        Console.WriteLine($"{spot.Name} Check complete!");
    }
}