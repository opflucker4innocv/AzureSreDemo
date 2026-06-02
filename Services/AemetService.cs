namespace AzureSreDemo.Services;

public class AemetService
{
    private readonly HttpClient _httpClient;
    private const string ApiKey = "eyJhbGciOiJIUzI1NiJ9.eyJzdWIiOiJvdHRvLnBmbHVja2VyQGlubm9jdi5jb20iLCJqdGkiOiJhNDlkMmIwMS05MzA3LTRhMzAtOWQzZi1iNWE0NjcyZmRiNzkiLCJpc3MiOiJBRU1FVCIsImlhdCI6MTc3OTk4NTQyNSwidXNlcklkIjoiYTQ5ZDJiMDEtOTMwNy00YTMwLTlkM2YtYjVhNDY3MmZkYjc5Iiwicm9sZSI6IiJ9.NS1jMUhAefoBQLgvNQvhJ69klsrHF872pPZx3ob9cLI";

    public AemetService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<object?> GetCurrentWeatherByPostalCodeAsync(string postalCode)
    {
        var muniUrl = $"https://opendata.aemet.es/opendata/api/maestro/municipios?api_key={ApiKey}";
        var muniResponse = await _httpClient.GetAsync(muniUrl);

        if (!muniResponse.IsSuccessStatusCode)
            return new { error = "Failed to fetch municipalities" };

        var muniJson = await muniResponse.Content.ReadAsStringAsync();
        var municipalities = System.Text.Json.JsonSerializer.Deserialize<List<Municipio>>(muniJson);

        var municipio = municipalities?.FirstOrDefault(m =>
            m.Cp?.Equals(postalCode) == true ||
            m.CodigoPostal?.Equals(postalCode) == true);

        if (municipio == null)
            return new { error = $"Municipality with postal code {postalCode} not found" };

        var idema = municipio.Idema;
        if (string.IsNullOrEmpty(idema))
            return new { error = $"No weather station found for postal code {postalCode}" };

        var weatherUrl = $"https://opendata.aemet.es/opendata/api/observacion/convencional/datos/estacion/{idema}?api_key={ApiKey}";
        var weatherResponse = await _httpClient.GetAsync(weatherUrl);

        if (!weatherResponse.IsSuccessStatusCode)
            return new { error = "Failed to fetch weather data" };

        var weatherJson = await weatherResponse.Content.ReadAsStringAsync();
        return new
        {
            postalCode,
            idema,
            municipio = municipio.Nombre,
            datos = weatherJson
        };
    }

    private class Municipio
    {
        public string? Idema { get; set; }
        public string? Nombre { get; set; }
        public string? Cp { get; set; }
        public string? CodigoPostal { get; set; }
    }
}
