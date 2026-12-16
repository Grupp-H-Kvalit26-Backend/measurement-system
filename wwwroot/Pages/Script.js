const API_BASE_URL = "https://localhost:7009/api/measurements";

async function fetchMeasurement(endpoint, elementId, unit, fallbackKeys = []) {
    try {
        const response = await fetch(`${API_BASE_URL}/${endpoint}`);

        if (!response.ok) {
            throw new Error(`HTTP-fel (${endpoint})! Status: ${response.status}`);
        }

        const data = await response.json();

        // Letar efter "value" först, annars någon av reservnycklarna (t.ex. temperature/humidity)
        let measurementValue = data.value;
        if (measurementValue === undefined) {
            for (const key of fallbackKeys) {
                if (data[key] !== undefined) {
                    measurementValue = data[key];
                    break;
                }
            }
        }

        document.getElementById(elementId).textContent = `${measurementValue ?? "--"} ${unit}`;
    } catch (error) {
        console.error(`Kunde inte hämta ${endpoint}:`, error);
        document.getElementById(elementId).textContent = "Ingen data";
    }
}

async function updateDashboard() {
    // Hämtar alla tre mätvärden samtidigt (parallellt)
    await Promise.all([
        fetchMeasurement("inside/temperature", "inside-temperature", "°C", ["temperature"]),
        fetchMeasurement("outside/temperature", "outside-temperature", "°C", ["temperature"]),
        fetchMeasurement("inside/humidity", "inside-humidity", "%", ["humidity"])
    ]);

    // Lufttryck (avkommentera när endpointen finns i C#):
    // await fetchMeasurement("inside/pressure", "inside-pressure", "hPa", ["pressure"]);
}

// Kör direkt när sidan laddas och uppdatera var 10:e sekund
updateDashboard();
setInterval(updateDashboard, 10_000);
