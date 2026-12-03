
public class AsyncSimulator
{
    // async lar oss bruke await inne i metoden.
    public async Task CheckSpotAsync(FishingSpot spot)
    {
        Console.WriteLine($"Checking Spot {spot.Name}");

        // test for å sjekke hvordan async simulator handler errors:
        // gir beskjed at noe er feil, lager unntak som sier verdi er utenfor "godtat" området.
        if (spot.DelayMs < 0)   // sjekker om configured delay er negativ.
        {
            throw new ArgumentOutOfRangeException();
        }

        if (spot.MaxCheckpoints < 0)  // lager error ved invalid input data -
        {
        throw new ArgumentOutOfRangeException();
        }

        if (string.IsNullOrWhiteSpace(spot.Name))  // sjekker at navn er valid
        {
        throw new ArgumentException();
        }

        for (int i = 0; i <= spot.MaxCheckpoints; i++)
        {
            Console.WriteLine($"Checkpoint {spot.Name} {i}");
            await Task.Delay(spot.DelayMs); // betyr denne threaden må stoppe å arbeide i X tid. Threaden Kan gjøre andre oppgaver.
        }
        Console.WriteLine($"{spot.Name} Complete!");

    }
}