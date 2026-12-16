# Testfall – InsideHumidity

## IH-01 – Skicka in ett giltigt värde

**Test:** Kontrollera att API:et tar emot ett giltigt värde för luftfuktighet.

**Testdata:** 45,5 %

**Genomförande:**
1. Starta backend-applikationen.
2. Skicka en POST med luftfuktighetsvärdet 45,5.
3. Gör en GET-förfrågan för att se den senaste mätningen.

**Förväntat resultat:** Mätningen ska godkännas och visas när man hämtar den senaste mätningen.

**Resultat:** Fylls i efter testet.

**Godkänt/Underkänt:** Fylls i efter testet.

---

## IH-02 – Skicka in ett värde över 100 %

**Test:** Kontrollera att API:et inte accepterar ett luftfuktighetsvärde som är högre än 100 %.

**Testdata:** 120 %

**Genomförande:**
1. Starta backend-applikationen.
2. Skicka en POST med värdet 120.
3. Gör en GET-förfrågan för att kontrollera vilken mätning som visas.

**Förväntat resultat:** Mätningen ska avvisas och inte sparas. Den senaste giltiga mätningen ska fortfarande visas.

**Resultat:** Fylls i efter testet.

**Godkänt/Underkänt:** Fylls i efter testet.