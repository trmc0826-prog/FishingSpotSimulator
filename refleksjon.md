**Før/Underveis**

fjernet Join(), skrev hovedtråden «All fishing spots checked!» før fiskestedene var ferdige. Med Join() ventet hovedtråden til begge trådene var fullført. Jeg observerte også at utskriften fra trådene kom i varierende rekkefølge.

Thread + join = oppgavene kjører samtidig og "ferdig" melding kommer etter begge har fullført.

async/await = Liaskjeret kjører gjennom checkpoints 0-5 og fullfører EN "oppgave".

Såg at Spot1 og Spot2 kjørte samtidig, men ikke annenhver gang (noe jeg forventet) før jeg innså at vi hadde satt delay som gjør at det blir naturlig med litt forskjell, og at samtidig kjøring ikke betyr at oppgavene utførest i en bestemt rekkefølge.

Observasjon – Feilhåndtering i Del B

Jeg testet med negativ DelayMs på Hordnes for å simulere en feil. Hordnes kastet et unntak, men Liaskjeret fortsatte og fullførte.

Task.WhenAll() ventet til begge oppgavene var avsluttet før feilen ble håndtert av catch. Programmet viste en feilmelding uten å krasje.

**// etter fullført**

_1_
Som notert underveis, fjernet join da skrev programmet ut "all fishing spots checked" før begge trådene var ferdig med å sjekke fiskeplassene.
Skjer pga threaden ikke lenger ventet på at de andre threadsa. Join sørger for den venter til threadsene er ferdig før programmet fortsetter.

_2_
thread starter vi egne threads og bruker join for å vente til de er ferdige, gir oss mer direkte kontroll, men krever håndtering.

async/await kan kjøre flere operasjoner samtidig uten å blokkere threads mens vi venter. // task.whenall lar oss vente på at begge operasjonene blir ferdig.

Thread.sleep blokkerer tråden, mens await task delay lar tråden gjøre annet arbeid i mellomtiden.
// async kan være med ressurser-effektivt når programmet bruker mye tid på å vente.

Feilhåndtering er også enklere med async, siden vi kan bruke try/catch rundt await task.whenall.
Exceptions i egne tråder må håndteres seperat.

_4_
Del A brukte vi thread. hvis det oppstår en exception inne i en tråd som ikke blir håndtert, kan programmet kræsje. Derfor viktig med validering før trådene starter, slik at ugyldige vedier blir oppdaget på forhånd.

Del B task/async await. Når en task får exception. blir feilen lagret i oppgaven og kan håndteres av try/catch når vi bruker await.

Testet ugyldige verdier på Hordnes (spot2), fortsatte liaskjeret (spot) å kjøre til den var ferdig. Etterpå viste programmet feilemdlingen gjennom catch, og vi kom tilbake til hovedmenyen uten at programmet kræsjet.

_4_
Valgte å ikke gjennomføre del C, hovedsakelig på tid - men og for å legge fokus på å lære/forstå thread/join async/await godt.

_5_

1. om en applikasjon blokker tråder mens de venter på data fra en API, kan det i verre tilfeller fryse brukeruserface hvor brukerinput ikke vil
   reagere.

2. Om en server blokker tråd for hver forespørsel som venter på svar, bruker den opp mer tilgjengelig tråder, bruker må vente lengre på svar, serveren håndterer mindre forespørsler ==== bad things

await på asynkrone operasjoner blir trådene frigjort mens programmet venter på svar.
