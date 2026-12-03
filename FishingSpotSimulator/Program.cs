// Spot 1 ↓

var spot = new FishingSpot();

spot.Name = "Liaskjeret";
spot.MaxCheckpoints = 5;
spot.DelayMs = 500;

// Spot 2 ↓

var spot2 = new FishingSpot();

spot2.Name = "Hordnes";
spot2.MaxCheckpoints = 5;
spot2.DelayMs = 750;
//spot2.DelayMs = -100;  - brukt for å teste error

// meny

while (true)
{
    Console.WriteLine("=== Fishing Spot Simulator ===");
    Console.WriteLine("=== 1. Thread Simulation ===");
    Console.WriteLine("=== 2. Async Simulation ===");
    Console.WriteLine("=== 0. Exit ===");
    Console.WriteLine("Choose: ");

    string choice = Console.ReadLine() ?? "";

    switch (choice)
    {
        case "1":
            Console.WriteLine("Starting Thread Simulation...");


                // sjekker om navn er invalid
                if (string.IsNullOrWhiteSpace(spot.Name)
                ||  string.IsNullOrWhiteSpace(spot2.Name))
                {
                    Console.WriteLine("Error, spot name is invalid");
                    break;
                }

                // sjekker om delay er invalid
                if (spot.DelayMs < 0 || spot2.DelayMs < 0)
                {
                    Console.WriteLine("Spot delay is currenty invalid");
                }
                if (spot.MaxCheckpoints < 0 || spot2.MaxCheckpoints < 0)
                {
                    Console.WriteLine("Invalid checkpoints, returning to menu");
                    break;
                }

                //Threads ↓
                var simulator = new ThreadSimulator();

                var thread1 = new Thread(() => simulator.CheckSpot(spot));

                var thread2 = new Thread(() => simulator.CheckSpot(spot2));

                thread1.Start();
                thread2.Start();

                //join gjør at main.thread venter på begge ↓

                thread1.Join();
                thread2.Join();

                Console.WriteLine("All fishing spots checked!");
            break;

        case "2":
            Console.WriteLine("Starting Async Simulation...");

            //Kobler til async simulator ↓
            var asyncSimulator = new AsyncSimulator();

            // await asyncSimulator.CheckSpotAsync(spot); - Fjernes for å kjøre flere samtidig

            // Hadde først kjørt bare kjørt spot (Liaskjeret/1 objekt), når den var ferdig kjørt spot2 = Sekvensiell kjøring ↓

            // await asyncSimulator.CheckSpotAsync(spot);
            // await asyncSimulator.CheckSpotAsync(spot2);

            try  // prøver å sjekke begge spot / spot1
            {
                await Task.WhenAll // Kjører flere async-operasjoner samtidig og venter til alle er ferdige
                (
                    asyncSimulator.CheckSpotAsync(spot),
                    asyncSimulator.CheckSpotAsync(spot2)
                );
            }
            catch (Exception ex)  // handler unntak/feil
            {
                Console.WriteLine($"Error: {ex.Message}"); // info om feilmelding
            }

            break;

        case "0":
            Console.WriteLine("Exiting...");
            return;   // break - exits switch, return - exits method

        default:
            Console.WriteLine("Invalid choice!");
            break;
    }
}