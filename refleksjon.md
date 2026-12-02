Da jeg fjernet Join(), skrev hovedtråden «All fishing spots checked!» før fiskestedene var ferdige. Med Join() ventet hovedtråden til begge trådene var fullført. Jeg observerte også at utskriften fra trådene kom i varierende rekkefølge.

Thread + join = oppgavene kjører samtidig og "ferdig" melding kommer etter begge har fullført.

async/await = Liaskjeret kjører gjennom checkpoints 0-5 og fullfører EN "oppgave".

Såg at Spot1 og Spot2 kjørte samtidig, men ikke annenhver gang (noe jeg forventet) før jeg innså at vi hadde satt delay som gjør at det blir naturlig med litt forskjell, og at samtidig kjøring ikke betyr at oppgavene utførest i en bestemt rekkefølge.

Observasjon – Feilhåndtering i Del B

Jeg testet med negativ DelayMs på Hordnes for å simulere en feil. Hordnes kastet et unntak, men Liaskjeret fortsatte og fullførte.

Task.WhenAll() ventet til begge oppgavene var avsluttet før feilen ble håndtert av catch. Programmet viste en feilmelding uten å krasje.
