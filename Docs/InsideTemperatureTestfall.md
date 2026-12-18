IT-01 – Skicka in ett giltigt värde
Test: Kontrollera att API:et tar emot ett giltigt värde för innetemperatur.

Testdata: 23 °C

Genomförande:

Starta backend-applikationen.
Skicka en POST med temperaturvärdet 23.
Gör en GET-förfrågan för att se den senaste mätningen.
Förväntat resultat: Mätningen ska godkännas och 23 visas när man hämtar den senaste mätningen.

Resultat: Status Code200 (OK)

Godkänt/Underkänt: Godkänt

IT-02 – Skicka in ett värde i den nedre delen av intervallet
Test: Kontrollera att ett lågt men giltigt värde godkänns.

Testdata: 16 °C

Genomförande:

Starta backend-applikationen.
Skicka en POST med temperaturvärdet 16.
Gör en GET-förfrågan för att se den senaste mätningen.
Förväntat resultat: Mätningen ska godkännas och 16 visas när man hämtar den senaste mätningen.

Resultat: Status Code 200 (OK)

Godkänt/Underkänt: Godkänt.

IT-03 – Skicka in ett värde mitt i intervallet
Test: Kontrollera att ett värde mellan de två andra godkänns.

Testdata: 20 °C

Genomförande:

Starta backend-applikationen.
Skicka en POST med temperaturvärdet 20.
Gör en GET-förfrågan för att se den senaste mätningen.
Förväntat resultat: Mätningen ska godkännas och 20 visas när man hämtar den senaste mätningen.

Resultat: Status Code 200 (OK).

Godkänt/Underkänt: Godkänt

IT-04 – Ett värde i taget
Test: Kontrollera att en ny mätning ersätter den förra som senaste mätning.

Testdata: 23 °C, sedan 16 °C

Genomförande:

Starta backend-applikationen.
Skicka en POST med värdet 23.
Skicka en POST med värdet 16.
Gör en GET-förfrågan för att se den senaste mätningen.
Förväntat resultat: Den senaste mätningen ska vara 16. Mätningen 23 ska inte längre vara den senaste.

Resultat: Status code 200 (OK)

Godkänt/Underkänt: Godkänt.