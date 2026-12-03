# FishingSpotSimulator

Et enkelt konsollprogram laget i C# (.NET 10) for å simulere sjekking av fiskeplasser.

Prosjektet er laget for å lære forskjellen mellom `Thread/Join` og `async/await`, og hvordan flere operasjoner kan kjøre samtidig.

## Funksjonalitet

Programmet simulerer sjekking av to fiskeplasser: **Liaskjeret** og **Hordnes**.

Hver fiskeplass har:

- `Name` – Navnet på fiskeplassen.
- `MaxCheckpoints` – Hvor mange checkpoints simuleringen går gjennom.
- `DelayMs` – Hvor lenge simuleringen venter mellom hvert checkpoint, målt i millisekunder.

Programmet har en meny med følgende valg:

- **1 – Thread Simulation (Del A):** Starter to tråder med `Thread.Start()` og bruker `Join()` for å vente til begge er ferdige.
- **2 – Async Simulation (Del B):** Bruker `async/await`, `Task.Delay()` og `Task.WhenAll()` til å kjøre simuleringene samtidig uten å blokkere tråder under ventingen.
- **0 – Exit:** Avslutter programmet.

## Hvordan kjøre programmet

**Krav:** .NET 10 SDK.

1. Klon eller last ned prosjektet fra GitHub.
2. Åpne prosjektmappen i en terminal.
3. Kjør følgende kommando fra repository-roten:

   `dotnet run --project FishingSpotSimulator`

4. Velg `1`, `2` eller `0` fra menyen.

## Feilhåndtering

Programmet kontrollerer at fiskeplassene har gyldige navn, antall checkpoints og forsinkelser.

- Del A kontrollerer verdiene før trådene startes.
- Del B bruker exceptions og `try/catch` for å håndtere ugyldige verdier.

## Oppgavedeler

- **Del A:** Gjennomført og testet.
- **Del B:** Gjennomført og testet.
- **Del C (HTTP):** Ikke gjennomført, da denne delen var valgfri.

Observasjoner og refleksjoner fra testingen finnes i `refleksjon.md`.
