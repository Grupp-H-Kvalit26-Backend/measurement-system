
namespace MeasurmentServices.Api.Modules.Endpoints;

public static class DashboardEndpoints
{
    extension(IEndpointRouteBuilder app)
    {
        public void MapDashboardEndpoints()
        {
            app.MapGet("/", () => Results.Content(GetDashboardHtml(), "text/html"));
        }
    }

    private static string GetDashboardHtml() => """
        <!DOCTYPE html>
        <html lang="sv">
        <head>
            <meta charset="UTF-8">
            <meta name="viewport" content="width=device-width, initial-scale=1.0">
            <title>Inomhus Dashboard</title>

            <style>
                body {
                    font-family: 'Segoe UI', sans-serif;
                    display: flex;
                    flex-direction: column;
                    align-items: center;
                    justify-content: center;
                    min-height: 100vh;
                    margin: 0;
                    background-color: #f4f6f9;
                }

                .cards {
                    display: flex;
                    flex-wrap: wrap;
                    justify-content: center;
                    gap: 25px;
                    padding: 20px;
                }

                .card {
                    background: white;
                    padding: 30px;
                    border-radius: 16px;
                    box-shadow: 0 4px 20px rgba(0,0,0,0.08);
                    text-align: center;
                    width: 320px;
                }

                .circle {
                    width: 180px;
                    height: 180px;
                    border-radius: 50%;
                    border: 12px solid #ccc;
                    display: flex;
                    align-items: center;
                    justify-content: center;
                    font-size: 32px;
                    font-weight: bold;
                    margin: 25px auto;
                    transition: all 0.3s ease;
                }

                .blue  { border-color: #007bff; color: #007bff; }
                .green { border-color: #28a745; color: #28a745; }
                .red   { border-color: #dc3545; color: #dc3545; }

                .meta {
                    color: #666;
                    font-size: 14px;
                    margin-top: 10px;
                }
            </style>
        </head>

        <body>
            <div class="cards">

                <div class="card">
                    <h2>Inomhustemperatur</h2>
                    <div id="tempLocation" class="meta">Väntar på sensordata...</div>

                    <div id="tempCircle" class="circle">
                        <span id="tempValue">--.-°</span>
                    </div>

                    <div id="tempStatus">Ingen mätning ännu</div>
                    <div id="tempTimestamp" class="meta"></div>
                </div>

                <div class="card">
                    <h2>Inomhusluftfuktighet</h2>
                    <div id="humidityLocation" class="meta">Väntar på sensordata...</div>

                    <div id="humidityCircle" class="circle">
                        <span id="humidityValue">--.-%</span>
                    </div>

                    <div id="humidityStatus">Ingen mätning ännu</div>
                    <div id="humidityTimestamp" class="meta"></div>
                </div>

            </div>

            <script>
                async function fetchTemperature() {
                    try {
                        const response = await fetch('/api/measurements/inside/temperature');
                        if (!response.ok) return;

                        const data = await response.json();
                        const temp = data.value;

                        document.getElementById('tempValue').innerText =
                            temp.toFixed(1) + '°';

                        document.getElementById('tempLocation').innerText =
                            `${data.location} (${data.deviceId})`;

                        document.getElementById('tempTimestamp').innerText =
                            'Uppdaterad: ' +
                            new Date(data.timestamp).toLocaleTimeString('sv-SE');

                        const circle = document.getElementById('tempCircle');
                        const status = document.getElementById('tempStatus');

                        circle.className = 'circle';

                        if (temp < 20.0) {
                            circle.classList.add('blue');
                            status.innerText = 'Kallt (under 20°C)';
                        } else if (temp <= 23.0) {
                            circle.classList.add('green');
                            status.innerText = 'Behagligt (20–23°C)';
                        } else {
                            circle.classList.add('red');
                            status.innerText = 'Varmt (över 23°C)';
                        }
                    } catch (err) {
                        console.error('Fel vid hämtning av temperatur:', err);
                    }
                }

                async function fetchHumidity() {
                    try {
                        const response = await fetch('/api/measurements/inside/humidity/');

                        if (!response.ok) {
                            document.getElementById('humidityStatus').innerText =
                                'Kunde inte hämta luftfuktighet';
                            return;
                        }

                        const data = await response.json();
                        const humidity = data.value;

                        document.getElementById('humidityValue').innerText =
                            humidity.toFixed(1) + '%';

                        document.getElementById('humidityLocation').innerText =
                            `${data.location} (${data.deviceId})`;

                        document.getElementById('humidityTimestamp').innerText =
                            'Uppdaterad: ' +
                            new Date(data.timestamp).toLocaleTimeString('sv-SE');

                        const circle = document.getElementById('humidityCircle');
                        const status = document.getElementById('humidityStatus');

                        circle.className = 'circle';

                        if (humidity < 30) {
                            circle.classList.add('red');
                            status.innerText = 'Låg luftfuktighet';
                        } else if (humidity <= 60) {
                            circle.classList.add('green');
                            status.innerText = 'Normal luftfuktighet';
                        } else {
                            circle.classList.add('blue');
                            status.innerText = 'Hög luftfuktighet';
                        }

                    } catch (err) {
                        console.error('Fel vid hämtning av luftfuktighet:', err);
                        document.getElementById('humidityStatus').innerText =
                            'Fel vid hämtning av data';
                    }
                }

                fetchTemperature();
                fetchHumidity();

                setInterval(fetchTemperature, 3000);
                setInterval(fetchHumidity, 3000);
            </script>
        </body>
        </html>
        """;
}
