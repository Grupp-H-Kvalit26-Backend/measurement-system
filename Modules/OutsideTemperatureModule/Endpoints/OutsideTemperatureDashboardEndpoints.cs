

namespace MeasurementServices.Api.Modules.OutsideTemperatureModule.Endpoints
{
    public static class OutsideTemperatureDashboardEndpoints
    {
        public static void MapOutsideTemperatureDashboardEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapGet("/outside-temperature-dashboard", () =>
                Results.Content(GetDashboardHtml(), "text/html"));
        }

        private static string GetDashboardHtml() => """
            <!DOCTYPE html>
            <html lang="sv">
            <head>
                <meta charset="UTF-8">
                <meta name="viewport" content="width=device-width, initial-scale=1.0">
                <title>Utomhustemperatur Dashboard</title>

                <style>
                    body {
                        font-family: 'Segoe UI', sans-serif;
                        background: #f1f5f9;
                        margin: 0;
                        min-height: 100vh;
                        display: flex;
                        justify-content: center;
                        align-items: center;
                    }

                    .dashboard {
                        background: white;
                        width: 380px;
                        max-width: 90%;
                        padding: 35px;
                        border-radius: 20px;
                        box-shadow: 0 8px 30px rgba(0,0,0,0.08);
                        text-align: center;
                    }

                    h1 {
                        color: #1e293b;
                        font-size: 25px;
                        margin-bottom: 8px;
                    }

                    .subtitle {
                        color: #64748b;
                        font-size: 14px;
                    }

                    .temperature-circle {
                        width: 190px;
                        height: 190px;
                        border-radius: 50%;
                        border: 8px solid #38bdf8;
                        background: #e0f2fe;
                        display: flex;
                        justify-content: center;
                        align-items: center;
                        margin: 30px auto;
                    }

                    .temperature {
                        font-size: 42px;
                        font-weight: bold;
                        color: #0369a1;
                    }

                    .timestamp {
                        color: #64748b;
                        font-size: 13px;
                        margin-top: 20px;
                    }

                    .status {
                        background: #f0fdf4;
                        color: #15803d;
                        padding: 12px;
                        border-radius: 10px;
                        margin-top: 20px;
                        font-size: 14px;
                    }

                    .error {
                        background: #fef2f2;
                        color: #b91c1c;
                    }

                    .footer {
                        color: #94a3b8;
                        font-size: 12px;
                        margin-top: 25px;
                    }
                </style>
            </head>

            <body>
                <div class="dashboard">

                    <h1>Utomhustemperatur</h1>
                    <div class="subtitle">Senaste registrerade mätningen</div>

                    <div class="temperature-circle">
                        <span id="tempValue" class="temperature">--.- °C</span>
                    </div>

                    <div id="status" class="status">
                        Hämtar mätdata...
                    </div>

                    <div id="timestamp" class="timestamp">
                        Väntar på mätning...
                    </div>

                    <div class="footer">
                        Klimatmätning | OutsideTemperature
                    </div>

                </div>

                <script>
                    async function fetchTemperature() {
                        const status = document.getElementById('status');

                        try {
                            const response = await fetch(
                                '/api/measurements/outside/temperature/'
                            );

                            if (response.status === 404) {
                                status.innerText = 'Ingen mätning finns ännu.';
                                status.className = 'status error';
                                return;
                            }

                            if (!response.ok) {
                                throw new Error('API-anropet misslyckades.');
                            }

                            const data = await response.json();

                            document.getElementById('tempValue').innerText =
                                Number(data.value).toFixed(1) + ' ' + data.unit;

                            document.getElementById('timestamp').innerText =
                                'Mättidpunkt: ' +
                                new Date(data.timestamp).toLocaleString('sv-SE');

                            status.innerText = 'Senaste mätningen hämtad';
                            status.className = 'status';

                        } catch (error) {
                            status.innerText =
                                'Kunde inte hämta mätdata från API:et.';
                            status.className = 'status error';

                            console.error(error);
                        }
                    }

                    fetchTemperature();
                    setInterval(fetchTemperature, 3000);
                </script>

            </body>
            </html>
            """;
    }
}
