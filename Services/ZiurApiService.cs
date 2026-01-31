using ZiurDocumentsApp.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace ZiurDocumentsApp.Services
{
    public class ZiurApiService
    {
        private readonly HttpClient _httpClient;
        private const string ApiBaseUrl = "https://mainserver.ziursoftware.com/Ziur.API/basedatos_01/ZiurServiceRest.svc/api/";
        private const string BearerToken = "ae8bad44-7348-11ee-b962-0242ac120002";

        public ZiurApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri(ApiBaseUrl);
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", BearerToken);
        }

        public async Task<List<Documento>?> GetDocumentosFillsCombos()
        {
            try
            {
                var response = await _httpClient.GetAsync("DocumentosFillsCombos");
                response.EnsureSuccessStatusCode(); // Lanza una excepción para códigos de error HTTP

                return await response.Content.ReadFromJsonAsync<List<Documento>>();
            }
            catch (HttpRequestException e)
            {
                Console.WriteLine($"Error al consumir la API: {e.Message}");
                return null;
            }
        }
    }
}