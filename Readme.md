# MeasurementServices.Api

Det här är ett REST API byggt med Python (FastAPI) i backend och HTML/JavaScript i frontend som tar emot, hanterar och visualiserar sensordata (utomhustemperatur, inomhustemperatur, luftfuktighet och lufttryck).

### Systemflöde
**Datakälla → MQTT-broker → Relay-applikation → MeasurementServices.Api → Dashboard**

1. **Datakälla & MQTT-broker:** Sensorer publicerar mätvärden till en MQTT-broker.
2. **Relay-applikation:** En brygga läser av MQTT-meddelandena och skickar dem vidare via HTTP `POST` till API:et.
3. **MeasurementServices.Api (Backend):** Tar emot, validerar och lagrar de senaste mätvärdena (utomhus-/inomhustemperatur, luftfuktighet och lufttryck).
4. **Dashboard (Frontend):** En webbsida som hämtar datan från API:et och visar samtliga fyra mätningar i egna cirklar bredvid varandra med automatisk uppdatering var 10:e sekund.


## Vad programmet gör

* **Visar mätvärden på skärmen:** Hämtar och visar data för:
  * **Inomhustemperatur** (`°C`)
  * **Utomhustemperatur** (`°C`)
  * **Luftfuktighet inomhus** (`%`)

* **Uppdateras automatiskt:** Webbsidan hämtar nya värden var 10:e sekund så länge du har sidan öppen.
* **Visar tydliga felmeddelanden:** Om en sensor eller servern inte svarar står det `"Ingen data"` på skärmen i stället för att sidan kraschar.

---

## Så är projektet uppbyggt

Koden är uppdelad i tydliga delar för att vara lätt att förstå och bygga vidare på:

```text
MeasurementServices.Api/
├── Modules/
│   ├── Endpoints/      # Tar emot anrop från webbsidan
│   ├── Models/         # Beskriver hur ett mätvärde ser ut
│   ├── Repository/     # Sparar och hämtar mätvärden i minnet
│   └── Services/       # Kopplar ihop webbsidans anrop med sparad data
├── wwwroot/            # Själva webbsidan (HTML, CSS och JavaScript)
└── Program.cs          # Startar upp hela programmet
```

---

## Adresser för att hämta data (API)

Webbsidan använder dessa adresser för att hämta de senaste värdena från servern:

| Typ | Adress | Vad som hämtas |
| :--- | :--- | :--- |
| `GET` | `/api/measurements/inside/temperature` | Senaste inomhustemperaturen |
| `GET` | `/api/measurements/outside/temperature` | Senaste utomhustemperaturen |
| `GET` | `/api/measurements/inside/humidity` | Senaste luftfuktigheten inomhus |

---

## Så fungerar flödet (Aktivitetsdiagram)

Bilden nedan visar steg för steg vad som händer från att programmet startar tills du stänger webbsidan.


flowchart TD
    Start([Starta programmet]) --> InitBackend["Server (C#): Starta programmet (Program.cs)<br/>Gör redo alla delar för temperatur och luftfuktighet"]
    InitBackend --> RunServer["Server (C#): Starta webbservern"]
    RunServer --> LoadFrontend["Webbsida (JS): Sidan öppnas i webbläsaren<br/>Hämta värden direkt"]

    LoadFrontend --> ForkFetch{{"Hämta alla tre mätvärden samtidigt"}}

    ForkFetch --> GetInTemp["Hämta inomhustemperatur"]
    ForkFetch --> GetOutTemp["Hämta utomhustemperatur"]
    ForkFetch --> GetInHum["Hämta luftfuktighet inomhus"]

    GetInTemp --> SvcInTemp["Hämta senaste inomhustemperatur från minnet"]
    GetOutTemp --> SvcOutTemp["Hämta senaste utomhustemperatur från minnet"]
    GetInHum --> SvcInHum["Hämta senaste luftfuktighet från minnet"]

    SvcInTemp --> JoinFetch{{"Skicka tillbaka svaren till webbsidan"}}
    SvcOutTemp --> JoinFetch
    SvcInHum --> JoinFetch

    JoinFetch --> CheckOk{"Gick det att hämta<br/>alla värden?"}

    CheckOk -- Ja --> UpdateUI["Webbsida (JS): Visa de nya värdena på skärmen:<br/>- Inomhustemperatur (°C)<br/>- Utomhustemperatur (°C)<br/>- Luftfuktighet inomhus (%)"]
    CheckOk -- Nej / Något gick fel --> HandleError["Webbsida (JS): Visa 'Ingen data' på skärmen"]

    UpdateUI --> Wait10["Vänta 10 sekunder"]
    HandleError --> Wait10

    Wait10 --> CheckClosed{"Är webbsidan<br/>fortfarande öppen?"}
    CheckClosed -- Ja --> ForkFetch
    CheckClosed -- Nej (Sidan stängs) --> StopLoop["Stoppa uppdateringen"]
    StopLoop --> End([Slut])
```

---

## Så startar du projektet

### Du behöver
* [.NET SDK](https://dotnet.microsoft.com/download) installerat på datorn.
* Visual Studio eller Visual Studio Code.

### Steg för att köra
1. Öppna projektet i Visual Studio.
2. Starta programmet genom att trycka på **F5** (eller klicka på **Start**).
3. Öppna webbsidan i din webbläsare (t.ex. `https://localhost:7070`).
4. Mätvärdena visas nu på skärmen och uppdateras var 10:e sekund tills du stänger fliken eller webbläsaren.