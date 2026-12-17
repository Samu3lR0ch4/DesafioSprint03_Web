
using System.Net.Http.Json;
using System.Globalization;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace DesafioSprint03_Web.Services
{
    public class EntregaService
    {
        private readonly HttpClient _httpClient;

        private const string Origem =
            "Atacadão São Caetano, Salvador, Bahia, Brasil";

        private static readonly string[] CidadesPermitidas =
        {
            "Salvador",
            "Lauro de Freitas"
        };

        public EntregaService(HttpClient httpClient)
        {
            _httpClient = httpClient;

            if (!_httpClient.DefaultRequestHeaders.UserAgent.Any())
            {
                _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(
                    "ConeNobre/1.0 (entrega)"
                );
            }
        }

        public async Task<ResultadoEntrega> CalcularEntrega(
            string endereco)
        {
            if (string.IsNullOrWhiteSpace(endereco))
                throw new Exception("Informe o endereço de entrega.");

            // LOCALIZAR ORIGEM
            var origem = await LocalizarEndereco(Origem);

            // LOCALIZAR DESTINO
            var destino = await LocalizarEndereco(endereco);

            // VALIDAR CIDADE
            if (!CidadesPermitidas.Contains(
                    destino.Cidade,
                    StringComparer.OrdinalIgnoreCase))
            {
                throw new Exception(
                    "Entregamos somente em Salvador e Lauro de Freitas. " +
                    $"Cidade identificada: {destino.Cidade}."
                );
            }

            // CALCULAR ROTA DE CARRO
            var cultura = CultureInfo.InvariantCulture;

            var url =
                "https://router.project-osrm.org/route/v1/driving/" +
                $"{origem.Longitude.ToString(cultura)}," +
                $"{origem.Latitude.ToString(cultura)};" +
                $"{destino.Longitude.ToString(cultura)}," +
                $"{destino.Latitude.ToString(cultura)}" +
                "?overview=false";

            OsrmResponse? rota;

            try
            {
                rota = await _httpClient.GetFromJsonAsync<OsrmResponse>(url);
            }
            catch (HttpRequestException)
            {
                throw new Exception(
                    "Não foi possível acessar o serviço de rotas. Tente novamente."
                );
            }

            if (rota == null ||
                rota.Code != "Ok" ||
                rota.Routes == null ||
                !rota.Routes.Any())
            {
                throw new Exception(
                    "Não foi possível calcular a rota de entrega."
                );
            }

            var distanciaKm = rota.Routes[0].Distance / 1000.0;

            // CALCULAR TAXA DE ENTREGA
            var taxa = distanciaKm switch
            {
                <= 5 => 4.00m,
                <= 10 => 7.00m,
                _ => 12.00m
            };

            return new ResultadoEntrega
            {
                Cidade = destino.Cidade,
                DistanciaKm = Math.Round(distanciaKm, 2),
                TaxaEntrega = taxa
            };
        }

        private async Task<EnderecoLocalizado> LocalizarEndereco(
            string endereco)
        {
            var partes = endereco.Split(
                ',',
                StringSplitOptions.TrimEntries |
                StringSplitOptions.RemoveEmptyEntries
            );

            var cep = partes.FirstOrDefault(p =>
                Regex.IsMatch(p, @"^\d{5}-?\d{3}$")
            );

            var cidadeInformada = partes.FirstOrDefault(p =>
                CidadesPermitidas.Contains(
                    p,
                    StringComparer.OrdinalIgnoreCase
                )
            );

            var consultas = new List<string>();

            // 1. ENDEREÇO COMPLETO
            consultas.Add(endereco);

            // 2. RUA + BAIRRO + CIDADE
            if (partes.Length >= 4)
            {
                var logradouro = partes.ElementAtOrDefault(0);
                var bairro = partes.ElementAtOrDefault(2);

                if (!string.IsNullOrWhiteSpace(logradouro) &&
                    !string.IsNullOrWhiteSpace(bairro))
                {
                    consultas.Add(
                        $"{logradouro}, {bairro}, " +
                        $"{cidadeInformada ?? "Salvador"}, Bahia, Brasil"
                    );
                }
            }

            // 3. CEP + CIDADE
            if (!string.IsNullOrWhiteSpace(cep))
            {
                consultas.Add(
                    $"{cep}, {cidadeInformada ?? "Salvador"}, Bahia, Brasil"
                );
            }

            // 4. BAIRRO + CIDADE
            if (!string.IsNullOrWhiteSpace(cidadeInformada) &&
                partes.Length >= 3)
            {
                var bairro = partes.ElementAtOrDefault(2);

                if (!string.IsNullOrWhiteSpace(bairro))
                {
                    consultas.Add(
                        $"{bairro}, {cidadeInformada}, Bahia, Brasil"
                    );
                }
            }

            foreach (var consulta in consultas.Distinct())
            {
                var resultado = await ConsultarNominatim(consulta);

                if (resultado != null)
                    return resultado;
            }

            throw new Exception(
                "Não foi possível localizar o endereço informado. " +
                "Confira o CEP, bairro, rua e número."
            );
        }

        private async Task<EnderecoLocalizado?> ConsultarNominatim(
            string endereco)
        {
            var url =
                "https://nominatim.openstreetmap.org/search" +
                $"?q={Uri.EscapeDataString(endereco)}" +
                "&format=jsonv2&addressdetails=1&limit=1&countrycodes=br";

            List<NominatimResponse>? resultados;

            try
            {
                resultados = await _httpClient
                    .GetFromJsonAsync<List<NominatimResponse>>(url);
            }
            catch (HttpRequestException)
            {
                throw new Exception(
                    "Não foi possível acessar o serviço de localização. " +
                    "Tente novamente em alguns instantes."
                );
            }

            var resultado = resultados?.FirstOrDefault();

            if (resultado == null ||
                !double.TryParse(
                    resultado.Latitude,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out var latitude) ||
                !double.TryParse(
                    resultado.Longitude,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out var longitude))
            {
                return null;
            }

            var dados = resultado.Address;

            var cidade =
                dados.City ??
                dados.Town ??
                dados.Municipality ??
                dados.Village ??
                dados.County ??
                dados.CityDistrict ??
                "";

            // NORMALIZAR MUNICÍPIO
            if (cidade.Contains(
                    "Salvador",
                    StringComparison.OrdinalIgnoreCase))
            {
                cidade = "Salvador";
            }
            else if (cidade.Contains(
                         "Lauro de Freitas",
                         StringComparison.OrdinalIgnoreCase))
            {
                cidade = "Lauro de Freitas";
            }

            // TENTAR IDENTIFICAR MUNICÍPIO PELO ENDEREÇO
            if (string.IsNullOrWhiteSpace(cidade))
            {
                cidade = dados.CityDistrict ?? "";
            }

            return new EnderecoLocalizado
            {
                Latitude = latitude,
                Longitude = longitude,
                Cidade = cidade,
                Estado = dados.State ?? "",
                Pais = dados.Country ?? ""
            };
        }
    }

    public class ResultadoEntrega
    {
        public string Cidade { get; set; } = "";
        public double DistanciaKm { get; set; }
        public decimal TaxaEntrega { get; set; }
    }

    public class EnderecoLocalizado
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string Cidade { get; set; } = "";
        public string Estado { get; set; } = "";
        public string Pais { get; set; } = "";
    }

    public class NominatimResponse
    {
        [JsonPropertyName("lat")]
        public string Latitude { get; set; } = "";

        [JsonPropertyName("lon")]
        public string Longitude { get; set; } = "";

        [JsonPropertyName("address")]
        public NominatimAddress Address { get; set; } = new();
    }

    public class NominatimAddress
    {
        [JsonPropertyName("city")]
        public string? City { get; set; }

        [JsonPropertyName("town")]
        public string? Town { get; set; }

        [JsonPropertyName("municipality")]
        public string? Municipality { get; set; }

        [JsonPropertyName("village")]
        public string? Village { get; set; }

        [JsonPropertyName("county")]
        public string? County { get; set; }

        [JsonPropertyName("city_district")]
        public string? CityDistrict { get; set; }

        [JsonPropertyName("state")]
        public string? State { get; set; }

        [JsonPropertyName("country")]
        public string? Country { get; set; }
    }

    public class OsrmResponse
    {
        [JsonPropertyName("code")]
        public string Code { get; set; } = "";

        [JsonPropertyName("routes")]
        public List<OsrmRoute>? Routes { get; set; }
    }

    public class OsrmRoute
    {
        [JsonPropertyName("distance")]
        public double Distance { get; set; }

        [JsonPropertyName("duration")]
        public double Duration { get; set; }
    }
}
