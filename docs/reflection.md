**Refleksjonsnotat**

    Har ikkje brukt noko form for kunstig intelligens

Eg begynte planlegginga med å tenke over kva klassar det ville vere nyttig å ta i bruk,
samt korleis ansvar for funksjon kunne verte fordelt mellom klassane. Skissa eg inkluderte
gjer eit røft men konkret overblikk over korleis eg først tenkte eg kunne gå fram.

Eg synest det mest utfordrande generelt var oppsettet og ansvarsfordeling, då programvarearkitektur
er noko eg slit med. Det er også grunnen til at eg valgte denne oppgåva, då eg følte det ville gje meg
best øving. Løysninga var å berre implementere det eg hadde tenkt, og heller gå tilbake for å endre når 
eg gjorde ting vanskeleg for meg sjølv. Analyse-paralyse kunne ha stoppa mykje framgang.

Eg sleit også med lagring og lasting av data, mest på grunn av at eg ikkje tenkte så mykje over
kva data eg måtte lagre. Løysninga eg kom fram til gjorde at eg måtte kjempe med ein del feilmeldingar, men
alle feil eg støtte på var problemer eg klarte å fikse ved nøye lesing, heller enn å søke opp svaret.
På nokre punkter fann eg også ut at eg hadde oversett noko, og prøvde først å lage ein "hack" løysning.
Det endte i nokre tilfeller opp med å skape så mange problemer og edge-cases at eg til slutt fann ut det
var lettare å berre skrive om systemet.

Mykje var endra på underveis. Originalt var dørstatus (låst/open) spora med dictionary(location, bool), der bool
indikerte om døra var låst eller ikkje. Kvar location hadde sin eigen dictionary med oversikt over kva rom dei var
kopla til. Til ettertanke slit eg med å skjønne kvifor eg gjekk for ein slik løysning, men eg endra det til å bruke
ei liste og lot heller location-instances halde styr på sin eigen låst/open status.

I forhold til ting som kunne vorte gjort betre eller endra på vil eg presisere at mangel på tid ikkje er eit problem,
men mangel på erfaring gjer at eg slit med å gjere meir. Eg har nokon konkrete idear om korleis ting kunne blitt betre,
i alle fall i forhold til moglegheit for ekspandering, men eg føler det er unødvendig. Nokon ting (f. eks. implementeringa
av power toggle) var gjort på ein svært lat måte, men eg kom fram til at å skrive om halve systemet for å gjere eit
eingongstilfelle litt betre var ikkje ein god ide. Forsøk på å forbetre ting, for eksempel ved å betre skilje 
mellom ansvar (eg føler controlinterface var litt dårleg brukt, og game klassen gjor litt for mykje) har hatt ein tendens
til å skape så mange nye problemer at eg ofte tenker det hadde vore betre å starte heilt på nytt.

Obs - Refleksjonsnotat vart skrive 10/12, klar til levering. Dersom eg endar opp med å endre på noko mellom levering (10/12) og
leveringsfrist (13/12) vil eg skrive dette her.

11/12 - liten oppdatering, sjå commit for meir info