using System;
using System.Net.Http.Headers;
using System.Reflection.Metadata;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Caching.Memory;
using SIPA.Models;
using SIPA.Services;

namespace SIPA.Services.Conexion
{
	public class ApiImagenesCore
	{
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;
        private readonly IMemoryCache _memoryCache;


        public ApiImagenesCore(IConfiguration configuration, IMemoryCache memoryCache)
        {
            _configuration = configuration;
            _memoryCache = memoryCache;
            _httpClient = new HttpClient();
        }

        public byte[] ObtenerImagen(string pais, string streamId, string area)
        {
            byte[] bytes = new byte[0];
            string baseUrl = _configuration["UrlApiImagenesCore"];
            var url = $"{baseUrl}/api/File?pais={pais}&streamId={streamId}&area={area}";
            try
            {
                HttpResponseMessage response = _httpClient.GetAsync(url).Result;
                if (response.IsSuccessStatusCode)
                {
                    bytes = response.Content.ReadAsByteArrayAsync().Result;
                }
            }
            catch
            {

            }
            return bytes;
        }

        public async Task<bool> EnviarImagenAsync(AddImagen img) {
            bool respuesta = false;

            ApiService token = new ApiService(_configuration, _memoryCache);

            string jwtToken = token.GetToken().token;

            var content = JsonSerializer.Serialize(img);

            var client = new HttpClient();
            var urlAPI = _configuration["UrlApiImagenesCore"];
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Post,
                RequestUri = new Uri(urlAPI + "Execute"),
                Headers =
                        {
                          { "TokenSesion", jwtToken },
                        },
                Content = new StringContent(content)
                {
                    Headers =
                                {
                                    ContentType = new MediaTypeHeaderValue("application/json")
                                }
                }
            };
            using (var response = await client.SendAsync(request))
            {
                response.EnsureSuccessStatusCode();
                var body = await response.Content.ReadAsStringAsync();
            }



            return true;
        }
    }
}

