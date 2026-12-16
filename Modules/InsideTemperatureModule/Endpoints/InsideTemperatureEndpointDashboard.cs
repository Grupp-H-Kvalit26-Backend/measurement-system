namespace MeasurementServices.Api.Modules.InsideTemperatureModule.Endpoints;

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
            <title>Temperatur Dashboard</title>
            <style>
                body {
                    font-family: 'Segoe UI', sans-serif;
                    display: flex;
                    flex-direction: column;
                    align-items: center;
                    justify-content: center;
                    height: 100vh;
                    margin: 0;
                    background-color: #f4f6f9;
                }
                .card {
                    background: white;
                    padding: 40px;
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
                    font-size: 38px;
                    font-weight: bold;
                    margin: 25px auto;
                    transition: all 0.3s ease;
                }
                /* Cirkelfärger: Blå (<20), Grön (20-23), Röd (>23) */
                .blue  { border-color: #007bff; color: #007bff; background: rgba(0,123,255,0.08); }
                .green { border-color: #28a745; color: #28a745; background: rgba(40,167,69,0.08); }
                .red   { border-color: #dc3545; color: #dc3545; background: rgba(220,53,69,0.08); }
                .meta  { color: #666; font-size: 14px; margin-top: 10px; }
            </style>
        </head>
        <body>
            <div class="card">
                <h2>Inomhustemperatur</h2>
                <div id="location" class="meta">Väntar på sensordata...</div>
                
                <div id="tempCircle" class="circle">
                    <span id="tempValue">--.-°</span>
                </div>
                
                <div id="statusText">Ingen mätning ännu</div>
                <div id="timestamp" class="meta"></div>
            </div>

            <script>
                async function fetchTemperature() {
                    try {
                        const response = await fetch('/api/measurements/inside/temperature');
                        if (!response.ok) return;

                        const data = await response.json();
                        const temp = data.value;

                        document.getElementById('tempValue').innerText = temp.toFixed(1) + '°';
                        document.getElementById('location').innerText = `${data.location} (${data.deviceId})`;
                        document.getElementById('timestamp').innerText = 'Uppdaterad: ' + new Date(data.timestamp).toLocaleTimeString('sv-SE');

                        const circle = document.getElementById('tempCircle');
                        const status = document.getElementById('statusText');
                        circle.className = 'circle';

                        if (temp < 20.0) {
                            circle.classList.add('blue');
                            status.innerText = 'Kallt (under 19°C)';
                        } else if (temp <= 23.0) {
                            circle.classList.add('green');
                            status.innerText = 'Behagligt (19–22°C)';
                        } else {
                            circle.classList.add('red');
                            status.innerText = 'Varmt (över 22°C)';
                        }
                    } catch (err) {
                        console.error('Fel vid hämtning:', err);
                    }
                }

                fetchTemperature();
                setInterval(fetchTemperature, 10000);
            </script>
        </body>
        </html>
        """;
}
